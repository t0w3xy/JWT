using System.Text;
using System.Threading.RateLimiting;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using ShopApi.Auth;
using ShopApi.Data;
using ShopApi.Models;
using ShopApi.Options;
using ShopApi.Repositories;
using ShopApi.Services;
using ShopApi.Swagger;

var builder = WebApplication.CreateBuilder(args);
var config = builder.Configuration;

// --- Слои: Controller -> Service -> Repository -> AppDbContext ---
// AppDbContext, репозитории и сервисы — Scoped (один набор на HTTP-запрос): все репозитории запроса
// делят один контекст, а Singleton «захватил» бы короткоживущий DbContext (captive dependency).
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(config.GetConnectionString("DefaultConnection")));

// Репозитории
builder.Services.AddScoped<IRoleRepository, RoleRepository>();
builder.Services.AddScoped<IUserRepository, UserRepository>();
builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<IProductRepository, ProductRepository>();
builder.Services.AddScoped<ICartRepository, CartRepository>();
builder.Services.AddScoped<ICartItemRepository, CartItemRepository>();
builder.Services.AddScoped<IOrderRepository, OrderRepository>();
builder.Services.AddScoped<IOrderItemRepository, OrderItemRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

// Сервисы
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ICategoryService, CategoryService>();
builder.Services.AddScoped<IProductService, ProductService>();
builder.Services.AddScoped<ICartService, CartService>();
builder.Services.AddScoped<ICartItemService, CartItemService>();
builder.Services.AddScoped<IOrderService, OrderService>();
builder.Services.AddScoped<IOrderItemService, OrderItemService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

// --- Аутентификация: хеширование паролей, выдача токенов ---
// PasswordHasher<User> (ASP.NET Core Identity): PBKDF2 + случайная соль, формат хеша версионируется.
builder.Services.AddScoped<IPasswordHasher<User>, PasswordHasher<User>>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ITokenService, JwtTokenService>();

// AutoMapper подхватывает все классы-наследники Profile в сборке, включая MappingProfile.
builder.Services.AddAutoMapper(cfg => cfg.AddMaps(typeof(Program)));

// --- JWT bearer ---
builder.Services.Configure<JwtOptions>(config.GetSection(JwtOptions.SectionName));
var jwt = config.GetSection(JwtOptions.SectionName).Get<JwtOptions>() ?? new JwtOptions();
if (string.IsNullOrWhiteSpace(jwt.Issuer) || string.IsNullOrWhiteSpace(jwt.Audience))
    throw new InvalidOperationException("Jwt:Issuer и Jwt:Audience должны быть заданы в конфигурации.");
if (Encoding.UTF8.GetByteCount(jwt.Key ?? "") < 32)
    throw new InvalidOperationException("Jwt:Key должен быть не короче 32 байт (для HMAC-SHA256).");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        // Не переименовывать claims ("role" не превращать в длинный URI) — имена в токене и в коде совпадают
        options.MapInboundClaims = false;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.Key!)),
            ValidAlgorithms = new[] { SecurityAlgorithms.HmacSha256 },
            ClockSkew = TimeSpan.FromSeconds(30),
            NameClaimType = UserClaims.Name,
            RoleClaimType = UserClaims.Role
        };
    });

// --- Авторизация (policy-based) ---
builder.Services.AddAuthorization(options =>
{
    // role-based: только Admin
    options.AddPolicy(Policies.AdminOnly, policy => policy.RequireRole(AppRoles.Admin));

    // resource-based: требование проверяет OwnerOrAdminHandler (владелец ресурса или Admin)
    options.AddPolicy(Policies.OwnerOrAdmin, policy => policy.AddRequirements(new OwnerOrAdminRequirement()));
});
builder.Services.AddSingleton<IAuthorizationHandler, OwnerOrAdminHandler>();

// --- CORS: только origin(ы) фронтенда из конфигурации ---
var allowedOrigins = config.GetSection("Cors:AllowedOrigins").Get<string[]>()?
    .Where(o => !string.IsNullOrWhiteSpace(o))
    .Select(o => o.Trim().TrimEnd('/'))
    .ToArray() ?? Array.Empty<string>();
if (allowedOrigins.Length == 0)
    throw new InvalidOperationException("Cors:AllowedOrigins пуст: укажите origin фронтенда, например http://localhost:5173.");

const string CorsPolicy = "Frontend";
builder.Services.AddCors(options =>
{
    options.AddPolicy(CorsPolicy, policy => policy
        .WithOrigins(allowedOrigins)                      // не AllowAnyOrigin
        .AllowAnyHeader()                                 // Authorization, Content-Type
        .AllowAnyMethod()
        // Эти заголовки по умолчанию скрыты от JS кросс-доменного кода — открываем явно
        .WithExposedHeaders("X-Total-Count", "Retry-After", "WWW-Authenticate"));
    // AllowCredentials не нужен: токен передаётся заголовком Authorization, а не cookie
});

// --- Rate limiting: ограничение попыток входа ---
var permitLimit = config.GetValue("RateLimiting:Login:PermitLimit", 5);
var windowSeconds = config.GetValue("RateLimiting:Login:WindowSeconds", 60);

builder.Services.AddRateLimiter(options =>
{
    options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;

    // Политика "login": окно фиксированной длины, счётчик отдельно для каждого IP
    options.AddPolicy("login", httpContext => RateLimitPartition.GetFixedWindowLimiter(
        partitionKey: httpContext.Connection.RemoteIpAddress?.ToString() ?? "unknown",
        factory: _ => new FixedWindowRateLimiterOptions
        {
            PermitLimit = permitLimit,
            Window = TimeSpan.FromSeconds(windowSeconds),
            QueueLimit = 0,                 // лишние запросы сразу отклоняем, а не ставим в очередь
            AutoReplenishment = true
        }));

    options.OnRejected = async (context, cancellationToken) =>
    {
        var response = context.HttpContext.Response;
        response.StatusCode = StatusCodes.Status429TooManyRequests;

        int? retryAfter = null;
        if (context.Lease.TryGetMetadata(MetadataName.RetryAfter, out var retry))
        {
            retryAfter = (int)Math.Ceiling(retry.TotalSeconds);
            response.Headers["Retry-After"] = retryAfter.Value.ToString();
        }

        await response.WriteAsJsonAsync(new
        {
            error = "Слишком много попыток входа. Повторите позже.",
            retryAfterSeconds = retryAfter
        }, cancellationToken);
    };
});

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "ShopApi", Version = "v1" });

    // Кнопка Authorize. Только описание схемы: замки на методах ставит AuthorizeOperationFilter,
    // поэтому открытые методы (каталог, login, register) остаются без замка.
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Вставьте access-токен из /api/auth/login (слово Bearer добавится само)."
    });
    options.OperationFilter<AuthorizeOperationFilter>();
});

var app = builder.Build();

if (config.GetValue<bool>("Seed:Enabled"))
    await DbSeeder.SeedAsync(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// ПОРЯДОК ВАЖЕН:
//  1) CORS — первым: preflight (OPTIONS) отвечает он сам, а CORS-заголовки попадают и на ответы 401/403/429.
//     Иначе браузер скрыл бы эти статусы от фронтенда, показав просто «CORS error».
//  2) Rate limiter — до аутентификации: перебор паролей режется ещё до проверки учётных данных.
//  3) Authentication → Authorization.
app.UseCors(CorsPolicy);
app.UseRateLimiter();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();
