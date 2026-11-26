using Microsoft.AspNetCore.Authorization;
using Microsoft.OpenApi.Models;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace ShopApi.Swagger;

/// <summary>
/// Ставит замок (security requirement) и ответы 401/403 только тем методам, которые реально защищены:
/// есть [Authorize] (на методе или контроллере) и нет [AllowAnonymous].
/// </summary>
public class AuthorizeOperationFilter : IOperationFilter
{
    public void Apply(OpenApiOperation operation, OperationFilterContext context)
    {
        var metadata = context.ApiDescription.ActionDescriptor.EndpointMetadata;

        var requiresAuth = metadata.OfType<IAuthorizeData>().Any();
        var allowsAnonymous = metadata.OfType<IAllowAnonymous>().Any();
        if (!requiresAuth || allowsAnonymous) return;

        operation.Responses.TryAdd("401", new OpenApiResponse { Description = "Нет токена, он недействителен или истёк" });
        operation.Responses.TryAdd("403", new OpenApiResponse { Description = "Токен валиден, но роли или владения ресурсом недостаточно" });

        operation.Security = new List<OpenApiSecurityRequirement>
        {
            new()
            {
                [new OpenApiSecurityScheme
                {
                    Reference = new OpenApiReference { Type = ReferenceType.SecurityScheme, Id = "Bearer" }
                }] = Array.Empty<string>()
            }
        };
    }
}
