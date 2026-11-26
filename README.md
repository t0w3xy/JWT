# ShopApi — слоистая архитектура + AutoMapper

ASP.NET Core Web API поверх базы `ShopDB`: **Controller → Service → Repository → AppDbContext**,
маппинг Entity ⇄ DTO — только через AutoMapper (`Mapping/MappingProfile.cs`).

## Запуск
1. SSMS: выполнить по порядку `Database/01_ShopDB.sql`, `02_ProductReservations.sql`, (по желанию) `03_SeedData.sql`.
2. В `appsettings.json` поправить строку подключения `DefaultConnection`.
3. `dotnet restore && dotnet run` → Swagger: `https://localhost:<порт>/swagger`.

Если переносите код в уже существующий проект — замените namespace `ShopApi` на свой и поставьте пакеты:
`dotnet add package Microsoft.EntityFrameworkCore.SqlServer`, `...EntityFrameworkCore.Design`, `AutoMapper --version 14.0.0`.

## Структура
| Папка | Что внутри |
|---|---|
| `Models/` | сущности (Role, User, Category, Product, Cart, CartItem, Order, OrderItem, **ProductReservation**) и `AppDbContext` |
| `Dtos/` | по сущности: DTO чтения (с вложенными связями), `Create…`, `Update…` (PUT), `Patch…` (PATCH, все поля nullable) |
| `Mapping/` | `MappingProfile` |
| `Repositories/` | `IRepository<T>`/`Repository<T>` + по репозиторию на сущность (только они видят `DbContext`) |
| `Services/` | `ICrudService`/`CrudService` (общий CRUD + хуки бизнес-правил), сервисы сущностей, `ReservationService` |
| `Controllers/` | `CrudController` (тонкий базовый) + 8 наследников + `ReservationsController` |

## Связи
Role 1–N User, Category 1–N Product, Category 1–N Category, User 1–1 Cart, Cart 1–N CartItem,
Order 1–N OrderItem, User 1–N Order, Product 1–N ProductReservation, User 1–N ProductReservation.

## Эндпоинты
CRUD для каждой из сущностей `roles, users, categories, products, carts, cartitems, orders, orderitems`:

| Метод | Путь | Ответ |
|---|---|---|
| GET | `/api/{entity}?page=1&pageSize=10` | 200 + заголовок `X-Total-Count` |
| GET | `/api/{entity}/{id}` | 200 / 404 |
| POST | `/api/{entity}` | 201 (Location) / 400 |
| PUT | `/api/{entity}/{id}` | 200 / 404 / 400 |
| PATCH | `/api/{entity}/{id}` | 200 / 404 / 400 |
| DELETE | `/api/{entity}/{id}` | 204 / 404 / 400 (есть зависимые записи) |

### Бизнес-операция: резервирование товара
Новая сущность `ProductReservation` = **кто** (User) / **что** (Product, Quantity) / **когда** (ReservedAt, ReleasedAt).

| Метод | Путь | Что делает |
|---|---|---|
| GET | `/api/reservations`, `/api/reservations/{id}` | чтение записей |
| POST | `/api/reservations` | резерв: `Product.StockQuantity -= Quantity` + новая запись. **201**; **400** если товара/пользователя нет, товар недоступен или не хватает остатка |
| POST | `/api/reservations/{id}/release` | отмена: `Product.StockQuantity += Quantity` + `ReleasedAt = now`. **200**; **404** если активной записи нет (не существует или уже снята) |

```json
POST /api/reservations
{ "productId": 1, "userId": 2, "quantity": 2 }
```
Обе операции меняют две сущности (Product и ProductReservation) и сохраняют их **одним** `SaveChangesAsync`
в одном методе сервиса — без UnitOfWork и явных транзакций: все репозитории запроса делят один Scoped-`DbContext`,
а EF сам оборачивает единый `SaveChanges` в транзакцию.
`Product.StockQuantity` помечен как concurrency token, поэтому два одновременных резерва не спишут один остаток дважды
(второй получит 400 «данные были изменены другим запросом»).

## Почему Scoped
`AppDbContext` — Scoped (один на HTTP-запрос). Репозитории и сервисы зависят от него, поэтому тоже Scoped:
Singleton «захватил» бы DbContext (он не потокобезопасен и копил бы состояние между запросами), а Transient дал бы
разным частям одного запроса разные объекты — тогда общий `SaveChangesAsync` для двух сущностей не работал бы так, как задумано.

## Заметки
- Ошибки БД (FK, UNIQUE, зависимые записи) репозиторий превращает в `InvalidOperationException` → контроллер отвечает 400, а не 500.
- PATCH: `null` в теле = «поле не менять» (обнулить поле через PATCH нельзя — для этого PUT).
- `Order` создаётся сразу с позициями (`items: [{productId, quantity}]`): цены и `TotalAmount` считает сервис; изменения `orderitems` пересчитывают итог заказа.
- Пароль хранится как хеш `PasswordHasher<User>` (ASP.NET Core Identity); в DTO чтения `PasswordHash` не отдаётся.


---

# Практическая №3: JWT, policy-based авторизация, CORS, rate limiting

## Запуск
1. БД и строка подключения — как раньше (`Database/*.sql`, `appsettings.json`).
2. `dotnet restore && dotnet run` (профиль `ShopApi`: **https://localhost:63974**, Swagger — `/swagger`).
   Один раз доверьте dev-сертификат: `dotnet dev-certs https --trust`.
3. В Development при старте срабатывает сидинг (`appsettings.Development.json → Seed:Enabled`):
   роли `Admin`, `Customer` и пользователи `admin / Admin123!`, `ivan / User123!`, `user1 / User123!`.
   Если вы выполняли `03_SeedData.sql`, пользователям `admin` и `ivan` с паролем-заглушкой `seed` сидер сам запишет настоящий хеш.
4. Фронтенд: `cd ../shop-frontend && npm install && npm run dev` → **http://localhost:5173**.

> Пользователи, созданные до этой работы, имеют хеш в старом формате (`соль.хеш`) и войти не смогут:
> смените им пароль через `PATCH /api/users/{id}` от имени `admin`.

## Что где
| Требование | Где |
|---|---|
| Сущность пользователя (Id, логин, хеш, роль, IsActive) | `Models/User.cs`, `Role.cs` (таблицы `Users`, `Roles` в БД) |
| Хеширование через `PasswordHasher<T>` | `IPasswordHasher<User>` в `AuthService`, `UserService`, `DbSeeder` |
| Регистрация и вход, JWT с claims `sub` (Id) и `role` | `Controllers/AuthController.cs`, `Services/AuthService.cs`, `JwtTokenService.cs` |
| JWT bearer: подпись, issuer, audience, срок | `Program.cs` → `AddJwtBearer` (`TokenValidationParameters`) |
| Role-based policy | `Policies.AdminOnly` (`RequireRole("Admin")`) |
| Resource-based policy | `Auth/OwnerOrAdminHandler.cs` — `AuthorizationHandler<OwnerOrAdminRequirement, IOwnedResource>` |
| CORS на конкретный origin из конфигурации | `Program.cs`, `Cors:AllowedOrigins` в `appsettings.json` |
| Rate limiting на входе, 429 | `Program.cs` (`AddRateLimiter`, политика `login`), `[EnableRateLimiting("login")]` на `Login` |
| Swagger: Authorize и замки только на защищённых методах | `Swagger/AuthorizeOperationFilter.cs` |
| Фронтенд на другом origin | `../shop-frontend` (React + Vite, порт 5173) |

## Матрица доступа
| Эндпоинт | Anonymous | Customer | Admin |
|---|---|---|---|
| `POST /api/auth/register`, `/login` | ✔ (login: 5 попыток/мин на IP) | ✔ | ✔ |
| `GET /api/products`, `/api/categories` (+ `{id}`) | ✔ | ✔ | ✔ |
| `POST/PUT/PATCH/DELETE` товаров и категорий | 401 | 403 | ✔ |
| `GET /api/auth/me`, `/api/orders/my` | 401 | ✔ | ✔ |
| `GET /api/users`, `DELETE`, `POST /api/users` | 401 | 403 | ✔ |
| `GET/PUT/PATCH /api/users/{id}` | 401 | только свой (403 на чужой) | любой |
| `GET /api/orders/{id}`, `POST /api/orders` | 401 | только свой | любой |
| `GET /api/orders`, `PUT/PATCH/DELETE /api/orders/{id}` | 401 | 403 | ✔ |
| `GET /api/reservations/{id}`, `POST /api/reservations`, `POST .../{id}/release` | 401 | только свои | любые |
| `GET /api/reservations` | 401 | 403 | ✔ |
| `roles`, `carts`, `cartitems`, `orderitems` (всё) | 401 | 403 | ✔ |

Обычный пользователь может править свой профиль, но **не** `roleId` и `isActive` (иначе 403) — защита от повышения прав.
Регистрация всегда создаёт роль `Customer`: роль выбирает сервер, а не клиент.

## Важные детали
- **Порядок middleware**: `UseCors → UseRateLimiter → UseAuthentication → UseAuthorization`. CORS первым —
  тогда заголовки `Access-Control-*` есть и на ответах 401/403/429, и фронтенд видит настоящий статус, а не «CORS error».
- `Retry-After` и `WWW-Authenticate` добавлены в `WithExposedHeaders`, иначе JS их не прочитает.
- Preflight (`OPTIONS`) обрабатывает CORS-middleware, в лимит входа он не попадает.
- Фронтенд обязан ходить на **https**-адрес API: `http` редиректится на https, а preflight редирект не переживает.
- `Jwt:Key` в `appsettings.json` — заглушка для разработки. В проде: `dotnet user-secrets set "Jwt:Key" "<32+ байт>"`
  или переменная окружения `Jwt__Key`.
- Токен остаётся валидным до истечения, даже если пользователя отключили (`/api/auth/me` при этом вернёт 401).
  Для немедленной блокировки нужна проверка `IsActive` в `OnTokenValidated` либо короткий срок + refresh-токены.
- `carts`, `cartitems`, `orderitems` пока доступны только Admin; владельческие проверки для них делаются так же, как для заказов.

## Как показать защиту на защите работы
1. **Успех**: войти как `ivan` → «Мой профиль», «Мои заказы», «Свой профиль по Id» → 200.
2. **Роль**: «Список пользователей» → 403 у `ivan`, 200 у `admin`.
3. **Владелец**: «Чужой профиль» → 403 у `ivan`, 200 у `admin`.
4. **401**: «Без токена» и «Испорченный токен».
5. **429**: «Перебор пароля ×7» → пять 401, затем 429 и обратный отсчёт на форме входа.
6. **CORS**: `npm run dev -- --port 5174` → страница на http://localhost:5174 не в `Cors:AllowedOrigins`,
   любой запрос показывает «НЕТ ОТВЕТА: CORS или сеть» (причина — в консоли браузера). Добавьте origin в конфиг — заработает.
