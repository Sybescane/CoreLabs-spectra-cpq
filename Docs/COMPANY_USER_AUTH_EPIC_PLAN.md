# Company, Users, Membership and Auth Epic Plan

## Цель

Перестроить бизнес-процесс создания компаний, приглашения пользователей и аутентификации так, чтобы Core CPQ одинаково хорошо поддерживал:

- облачный B2B SaaS с несколькими компаниями в одной инсталляции;
- on-prem развертывания у заказчика;
- отдельный platform admin frontend для сотрудников Core CPQ;
- клиентский frontend для пользователей компаний;
- будущую интеграцию с Keycloak, OIDC/SAML, LDAP/AD, AmoCRM, Bitrix24 и другими внешними провайдерами.

Ключевое изменение: перестать считать `User` одновременно логином, человеком и участником компании. Целевая модель:

- `Account` - глобальная учетная запись человека.
- `Company` - tenant, организация, рабочее пространство, биллинг и лимиты.
- `Membership` - участие `Account` в конкретной `Company` с ролью, подразделением, должностью и статусом.
- `ExternalIdentity` - связь `Account` с локальным паролем или внешним auth provider.
- `PlatformAdmin`/platform role - права сотрудников Core CPQ вне клиентских компаний.
- `SupportSession` - явный временный доступ platform admin к клиентской компании.

## Архитектурные решения

- `Company` остается главным tenant boundary для CPQ-данных.
- `Account` не должен иметь обязательный `CompanyId`.
- `Membership` становится источником клиентских прав в рамках компании.
- Один `Account` может иметь несколько `Membership`, даже если UI на первом этапе показывает только одну компанию.
- Platform admin не должен автоматически становиться пользователем клиентской компании.
- Support access должен быть явным, аудируемым и отключаемым для on-prem.
- Внешний identity provider отвечает за authentication, но бизнес-authorization остается в Core CPQ.
- Клиентские endpoint'ы не должны принимать platform-level признаки вроде `IsSuperAdmin`.
- Custom action filters для прав постепенно заменяются на централизованную authorization-модель: policies/requirements/authorization service.
- Миграция должна сохранять существующие prod-данные и позволять поэтапный rollout.

## Целевые сущности

### Account

- `Id`
- `Email`
- `DisplayName`
- `Phone`
- `Status`
- `CreatedAt`
- `UpdatedAt`
- `LastLoginAt`

### ExternalIdentity

- `Id`
- `AccountId`
- `ProviderType`: `Local`, `Keycloak`, `Oidc`, `Saml`, `Ldap`, `AmoCrm`, `Bitrix24`
- `ProviderUserId`
- `Email`
- `PasswordHash` для `Local`, если локальные пароли остаются в системе
- `CreatedAt`
- `LastUsedAt`

### Company

- текущая сущность компании остается, но становится контейнером tenant-настроек;
- тариф, лимиты, системные фичи и статус остаются на `Company`;
- для on-prem можно иметь одну компанию, но модель остается multi-tenant.

### Membership

- `Id`
- `AccountId`
- `CompanyId`
- `RoleId`
- `DepartmentId`
- `Position`
- `Status`: `Invited`, `Active`, `Suspended`, `Removed`
- `JoinedAt`
- `CreatedAt`
- `UpdatedAt`

### Invitation

- приглашение должно ссылаться на `CompanyId`, `RoleId`, `DepartmentId`, email и опционально `InvitedAccountId`;
- accept invitation создает `Account`, если его нет, и затем создает `Membership`;
- если `Account` уже существует, создается только новый `Membership`.

### SupportSession

- `Id`
- `ActorAccountId`
- `TargetCompanyId`
- `Reason`
- `Mode`: `ReadOnly`, `Write`
- `StartedAt`
- `ExpiresAt`
- `ClosedAt`
- `ApprovedByAccountId`, если потребуется согласование.

## Целевые frontend-проекты

### Customer frontend

Основной продуктовый интерфейс для пользователей компаний:

- вход и выбор компании;
- работа в текущем company context;
- управление пользователями, ролями и оргструктурой только в рамках текущей компании;
- приглашение пользователей через клиентский endpoint.

### Admin frontend

Отдельный frontend для сотрудников Core CPQ:

- список компаний;
- создание и редактирование компаний;
- управление тарифом, лимитами и системными фичами;
- отправка первого invitation администратора компании;
- повторная отправка/отзыв invitations;
- support access в компанию;
- аудит действий platform admins.

## Целевые backend-маршруты

### Platform admin API

Маршруты для отдельного admin frontend:

- `POST /api/v1/companies`
- `GET /api/v1/companies`
- `GET /api/v1/companies/{companyId}`
- `PUT /api/v1/companies/{companyId}`
- `PUT /api/v1/companies/{companyId}/features`
- `POST /api/v1/companies/{companyId}/invitations`
- `POST /api/v1/support-sessions`
- `DELETE /api/v1/support-sessions/{sessionId}`

### Customer API

Маршруты для customer frontend:

- `GET /api/v1/me`
- `GET /api/v1/memberships`
- `POST /api/v1/auth/select-company`
- `POST /api/v1/invitations`
- `GET /api/v1/invitations`
- `DELETE /api/v1/invitations/{id}`
- `GET /api/v1/users` или позднее `GET /api/v1/members`
- остальные CPQ endpoint'ы работают от выбранного `Membership`.

## Целевой auth flow

### Login

1. Пользователь проходит authentication через local password или внешний provider.
2. Backend находит `ExternalIdentity`.
3. Backend определяет `Account`.
4. Backend загружает активные `Membership`.
5. Если membership один, можно сразу выдать рабочий token.
6. Если memberships несколько, frontend показывает выбор компании.
7. После выбора компании backend выдает token с `accountId`, `membershipId`, `companyId`, permissions и признаком контекста.

### Platform admin login

1. Platform admin входит через отдельный admin frontend.
2. Backend выдает token без клиентского `Membership`, но с platform permissions.
3. Для просмотра клиентской компании platform admin открывает `SupportSession`.
4. Все действия в рамках support access пишутся в аудит как действие platform actor в target company.

### On-prem

- Support access должен быть отключаемым.
- Auth provider может быть локальным или провайдером заказчика.
- `Company` и `Membership` остаются в модели даже для single-company инсталляции.

## Этапы работ

### Этап 0. Инвентаризация текущего состояния

- Описать текущие таблицы и связи `Auth`, `Users`, `Company`.
- Найти все места, где используется `UserId`, `CompanyId`, `Identity`, `IsSuperAdmin`, `RequireUserPermission`, `SuperAdmin`.
- Найти endpoint'ы, где `CompanyContext` берется из JWT.
- Найти сервисы, где методы работают с пользователями без `CompanyContext`.
- Зафиксировать текущий registration/invitation/login flow.

Результат:

- документ с текущей схемой;
- список рискованных мест;
- список endpoint'ов для переноса в admin API.

Статус: выполнено 2026-07-31.

### Результаты инвентаризации этапа 0

#### Текущие bounded contexts и БД

В API host подключены отдельные connection strings:

- `CompanyPostgres` - `CompanyDbContext`;
- `OrganizationAccessPostgres` - `OrganizationAccessDbContext`;
- `AuthPostgres` - `AuthDbContext`.

Это уже похоже на модульный монолит с разными persistence contexts. Для будущей миграции важно, что текущие use cases часто вызывают сервисы из разных contexts без общей distributed transaction.

#### Текущая схема Company

Файлы:

- `Core.CPQ.Company.Domain/Entities/Company.cs`
- `Core.CPQ.Company.Infrastructure/Persistence/Configurations/CompanyConfiguration.cs`

Таблица `companies`:

- `Id`
- `Name`, max 300, required
- `Inn`, max 50, required, unique
- `Address`, max 500, required
- `MaxWorkerCount`, required
- `Status`, required
- `TariffPlan`, required
- `SystemFeatures`, PostgreSQL `text[]`
- owned `AuditInfo`

Вывод:

- `Company` уже является tenant-контейнером для тарифа, лимитов и фичей.
- Эту сущность можно сохранять как основу будущей модели без радикального переписывания.
- `MaxWorkerCount` сейчас считается по `users` и pending `invitations`; после миграции должен считаться по активным `memberships` и pending invitations.

#### Текущая схема Users

Файлы:

- `Core.CPQ.OrganizationAccess.Domain/Entities/User.cs`
- `Core.CPQ.OrganizationAccess.Domain/Entities/Role.cs`
- `Core.CPQ.OrganizationAccess.Domain/Entities/OrgUnit.cs`
- `Core.CPQ.OrganizationAccess.Infrastructure/Persistence/Configuration/UserConfiguration.cs`
- `Core.CPQ.OrganizationAccess.Infrastructure/Persistence/Configuration/RoleConfiguration.cs`
- `Core.CPQ.OrganizationAccess.Infrastructure/Persistence/Configuration/OrgUnitConfiguration.cs`

Таблица `users`:

- `Id`
- `CompanyId`
- `Fio`, max 200, required
- `Email`, max 254, required, unique
- `Phone`, max 30
- `Position`, max 100
- `RoleId`
- `DepartmentId`

Индексы:

- unique `Email`
- `CompanyId`
- `(CompanyId, DepartmentId)`
- `(CompanyId, RoleId)`

Таблица `roles`:

- `Id`
- `CompanyId`
- `Name`, max 100, required
- `Description`, max 500
- `Permissions`, PostgreSQL `text[]`

Индексы:

- unique `Name`
- `(CompanyId, Name)`

Таблица `org_units`:

- `Id`
- `CompanyId`
- `Name`, max 200, required
- `ParentId`

Индексы:

- `CompanyId`
- `ParentId`
- `(CompanyId, ParentId)`

Вывод:

- Текущий `User` совмещает профиль человека и участие в компании.
- Глобальный unique index на `users.Email` запрещает один email в нескольких компаниях.
- Глобальный unique index на `roles.Name` мешает одинаковым названиям ролей в разных компаниях. При будущей миграции его нужно заменить на unique `(CompanyId, Name)`.
- `Role` и `OrgUnit` уже являются company-scoped сущностями и хорошо ложатся в будущий `Membership`.

#### Текущая схема Auth

Файлы:

- `Core.CPQ.Auth.Domain/Entities/Identity.cs`
- `Core.CPQ.Auth.Domain/Entities/Invitation.cs`
- `Core.CPQ.Auth.Domain/Entities/Session.cs`
- `Core.CPQ.Auth.Domain/Entities/PasswordResetAttempt.cs`
- `Core.CPQ.Auth.Infrastructure/Persistence/Configurations/IdentityConfiguration.cs`
- `Core.CPQ.Auth.Infrastructure/Persistence/Configurations/InvitationConfiguration.cs`
- `Core.CPQ.Auth.Infrastructure/Persistence/Configurations/SessionConfiguration.cs`

Таблица `auth_identities`:

- `Id`
- `CompanyId`
- `UserId`, required, unique
- `Email`, max 254, required, unique
- `PasswordHash`, required
- `Fio`, max 200, required
- `RoleId`, required
- `IsActive`, required
- `IsSuperAdmin`, required
- `LastLogin`

Таблица `invitations`:

- `Id`
- `CompanyId`
- `Email`, max 200, required
- `Token`, required, unique
- `ExpiresAt`
- `RoleId`
- `RoleName`
- `DepartmentId`
- `DepartmentName`
- `Used`
- `Status`
- owned `AuditInfo`

Индексы:

- unique `Token`
- `(CompanyId, Email)`

Таблица `auth_sessions`:

- `Id`
- `IdentityId`
- `UserId`
- `RefreshToken`, unique
- `DeviceName`
- `UserAgent`
- `IpAddress`
- `CreatedAt`
- `ExpiresAt`
- `RevokedAt`

Вывод:

- `Identity` тоже company-scoped через `CompanyId`.
- `Identity` хранит `RoleId`, хотя роль относится к `Users` context.
- `Session` привязана к `IdentityId` и `UserId`, но не знает будущий `AccountId`/`MembershipId`.
- `PasswordResetAttempt` использует `CompanyId` и `UserId`, поэтому reset flow тоже надо мигрировать на `Account`/`ExternalIdentity`.

#### Текущий login/refresh/logout flow

Файл:

- `Core.CPQ.Auth.Application/Services/AuthService.cs`

Login:

1. `AuthService.LoginAsync` ищет `Identity` по normalized email.
2. Проверяет `IsActive` и password hash.
3. Загружает `Role` по `identity.RoleId` и `identity.CompanyId`.
4. Генерирует access token и refresh token.
5. Claims:
   - `userId`
   - `name`
   - `email`
   - `role`
   - `companyId`
   - `isSuperAdmin`
   - repeated `permission`
6. Создает `Session` с `IdentityId`, `UserId`, refresh token и device metadata.
7. Обновляет `Identity.LastLogin`.

Refresh:

1. Ищет `Session` по refresh token.
2. Валидирует JWT refresh token.
3. Загружает `Identity`.
4. Повторно строит claims из `Identity` и `Role`.
5. Выдает новый access token.

Logout:

1. Берет `UserId` из текущего token.
2. Ищет `Identity` по `UserId`.
3. Отзывает все sessions по `UserId`.

Вывод:

- Текущий token всегда является token конкретной company.
- Нет отдельного platform token.
- Нет `membershipId`.
- Multi-company login невозможен без изменения `Identity`/token flow.

#### Текущий invitation flow

Файлы:

- `Core.CPQ.Auth.Api/Controllers/Auth/InvitationsController.cs`
- `Core.CPQ.Auth.Application/Services/InvitationService.cs`

Customer invite:

1. `POST /api/v1/invitations` требует authenticated request.
2. `CompanyId` берется из JWT через `RequireRequestContext`.
3. Проверяется роль в этой company.
4. Проверяется существование company.
5. Проверяется лимит `MaxWorkerCount`: текущие users + pending invitations.
6. Проверяется department.
7. Проверяется, что user с таким email глобально не существует.
8. Создается pending invitation.
9. Отправляется email.

Admin invite в рамках создания компании:

1. `CompanyServices.CreateCompanyAsync` вызывает overload `CreateInvitationAsync(actor, request, companyId)`.
2. `CompanyId` передается явно, actor берется от platform user.

Accept:

1. `POST /api/v1/invitations/accept` anonymous.
2. По token находится valid pending invitation.
3. Создается `User` в `Users` context.
4. Создается `Identity` в `Auth` context.
5. Invitation помечается `Accepted`.

Validate:

1. `GET /api/v1/invitations/validate` anonymous.
2. Возвращает email, companyId, roleId, departmentId.

Вывод:

- Invitation уже хорошо привязана к company, role и department.
- Главная проблема - accept всегда создает новый `User` и новый `Identity`.
- Глобальная проверка email блокирует сценарий "один account в нескольких companies".
- `orgStructService.GetById` используется без `CompanyContext`, поэтому department ownership сейчас зависит от вызывающего кода.

#### Текущий company onboarding flow

Файлы:

- `Core.CPQ.Company.API.Host/Endpoints/CompanyApiEndpoints.cs`
- `Core.CPQ.Company/Services/CompanyServices.cs`

Flow:

1. `POST /api/v1/companies` защищен `[Authorize]` и `[SuperAdmin]`.
2. Service дополнительно проверяет `actor.IsSuperAdmin`.
3. Проверяется `Name` и уникальность `Inn`.
4. Создается `Company`.
5. Создается дефолтная роль `Administrator` со всеми permissions.
6. Создается root department `Основное подразделение`.
7. Создается invitation первому администратору.

Риск:

- Use case пишет в `CompanyDbContext`, `OrganizationAccessDbContext` и `AuthDbContext`.
- `CompanyUnitOfWork.BeginTransactionAsync` открывает transaction только для `CompanyDbContext`.
- `RoleService.CreateRoleAsync`, `OrgStructService.CreateAsync` и `InvitationService.CreateInvitationAsync` вызывают свои `SaveChangesAsync`.
- При ошибке после части операций возможны частично созданные роль, подразделение или invitation.

#### Текущая инициализация platform admin

Файлы:

- `Core.CPQ.Company/AdminCompanyInitializer.cs`
- `Core.CPQ.OrganizationAccess.Application/Initializers/AdminMembershipInitializer.cs`
- `Core.CPQ.Auth.Application/Initializers/AdminIdentityInitializer.cs`

Flow:

1. Создается или находится default admin company из `AdminCompany` config.
2. Если в users DB нет пользователей, создаются роль с полным набором permissions, root department и admin user.
3. Создается identity для admin user с `IsSuperAdmin = true`.

Вывод:

- Platform admin сейчас является обычным `User` и `Identity` в специальной company.
- Это рабочий bootstrap, но будущая модель должна отделить platform account/role от клиентского membership.

#### Текущая authorization-модель

Файлы:

- `Core.CPQ.Framework.Api/ActionFilters/SuperAdminAttribute.cs`
- `Core.CPQ.Framework.Api/ActionFilters/RequirePermissionUserAttribute.cs`
- `Core.CPQ.Framework.Api/ActionFilters/RequireCompanyFeatureAttribute.cs`
- `Core.CPQ.Framework.Api/Context/HttpRequestContextFactory.cs`
- `Core.CPQ.Framework/Auth/Services/HttpContextUserAccessor.cs`
- `Core.CPQ.Framework.Cqrs/Context/ActorContext.cs`

Текущий механизм:

- ASP.NET Core JWT authentication настроен в `Core.CPQ.API.Host/Program.cs`.
- `ICurrentUserAccessor` читает claims из текущего JWT.
- `HttpRequestContextFactory.RequireCompanyContext` требует `companyId` claim.
- `RequireUserPermissionAttribute` разрешает доступ, если `IsSuperAdmin == true` или есть permission.
- `RequireCompanyFeatureAttribute` пропускает `IsSuperAdmin` без проверки feature.
- `SuperAdminAttribute` проверяет только `IsSuperAdmin`.
- `ActorContext.HasPermission` тоже делает `IsSuperAdmin || Permissions.Contains(...)`.

Вывод:

- `IsSuperAdmin` сейчас является глобальным bypass и для permission checks, и для feature checks.
- Platform и customer authorization смешаны.
- Для support access нужно будет убрать автоматический bypass из customer API и заменить его явным context-aware authorization.

#### Карта текущих маршрутов для переноса/разделения

Platform-oriented сейчас:

- `GET /api/v1/companies`
- `POST /api/v1/companies`
- `PUT /api/v1/companies/{companyId}`
- `DELETE /api/v1/companies/{companyId}`
- `PUT /api/v1/companies/{companyId}/features`
- `GET /api/v1/system-features`

Customer-oriented сейчас:

- `GET /api/v1/users`
- `GET /api/v1/users/me`
- `GET /api/v1/users/{id}`
- `GET /api/v1/users/department/{department}`
- `GET /api/v1/users/role/{roleId}`
- `POST /api/v1/users`
- `PUT /api/v1/users/{id}`
- `GET /api/v1/roles`
- `GET /api/v1/roles/{id}`
- `GET /api/v1/roles/permission/{permission}`
- `GET /api/v1/roles/{id}/users-count`
- `GET /api/v1/roles/available-permissions`
- `POST /api/v1/roles`
- `PUT /api/v1/roles/{id}`
- `DELETE /api/v1/roles/{id}`
- `GET /api/v1/org-struct`
- `POST /api/v1/org-struct`
- `DELETE /api/v1/org-struct`
- `PUT /api/v1/org-struct/move`
- `PUT /api/v1/org-struct/rename`
- `GET /api/v1/user-lookup`
- `GET /api/v1/user-lookup/{id}`
- `POST /api/v1/invitations`
- `GET /api/v1/invitations`
- `DELETE /api/v1/invitations/{id}`

Public auth routes:

- `POST /api/v1/auth/login`
- `POST /api/v1/auth/refresh`
- `DELETE /api/v1/auth/logout`
- `GET /api/v1/invitations/validate`
- `POST /api/v1/invitations/accept`
- `POST /api/v1/password-reset/forgot`
- `POST /api/v1/password-reset/reset`
- `GET /api/v1/password-reset/validate`

Вывод:

- Company routes должны оставаться доменными: `/api/v1/companies`.
- Initial admin invitation лучше сделать platform route в company API host: `/api/v1/companies/{companyId}/invitations`.
- Customer invitations можно оставить на `/api/v1/invitations`.
- `GET /api/v1/users/me` позднее лучше вынести в `/api/v1/me`, а company memberships - в `/api/v1/memberships`.

#### Места, где CompanyContext берется из JWT

`RequireCompanyContext` используется в:

- `Core.CPQ.Auth.Api/Controllers/Auth/InvitationsController.cs`
- `Core.CPQ.ProductConfigurator.Api/Controllers/...`
- `Core.CPQ.OrganizationAccess.Api/Controllers/...`
- `Core.CPQ.WebPrices.Api/Controllers/WebPricesController.cs`

`RequireRequestContext` используется в:

- `Core.CPQ.Auth.Api/Controllers/Auth/InvitationsController.cs`
- `Core.CPQ.ProductConfigurator.Api/Controllers/...`
- `Core.CPQ.Support.Api/Controllers/SupportController.cs`
- `Core.CPQ.OrganizationAccess.Api/Controllers/...`
- `Core.CPQ.WebPrices.Api/Controllers/WebPricesController.cs`

`RequireActorContext` напрямую используется в:

- `Core.CPQ.Company.API.Host/Endpoints/CompanyApiEndpoints.cs`

Вывод:

- Переход на `MembershipContext` нужно делать на уровне `IRequestContextFactory`, чтобы не переписывать все доменные handlers одномоментно.
- На переходный период можно сохранять `CompanyContext`, но строить его из выбранного `Membership`.

#### Методы и места без строгого CompanyContext

Нужно проверить и постепенно ужесточить:

- `MemberReadModelService.GetMemberByIdAsync(...)` должен всегда идти через company-scoped membership;
- `MemberReadModelService.GetMemberByEmailAsync(string email)` остается спорным global lookup и должен уйти в account/auth boundary;
- `UserRepository.ByEmailAsync(string email)`
- `RoleRepository.GetByNameAsync(string roleName)`
- `RoleRepository.GetByIdsAsync(IEnumerable<Guid> ids)`
- `OrgStructService.GetById(Guid id)`
- `IdentityRepository.ByEmailAsync(string email)`
- `IdentityRepository.ByUserIdAsync(Guid userId)`
- `GetCurrentUserInfoQueryHandler` загружает user/role/department по id без company ownership checks.
- `PasswordResetService` работает через global identity email/user id.

Вывод:

- Часть этих методов останется глобальной для `Account`/auth.
- Для customer-domain операций нужны company-scoped аналоги или переход на `MembershipId`.

#### Security gaps, найденные во время этапа 0

- `IsSuperAdmin` раньше принимался в `CreateUserWithIdentityRequest` клиентского `POST /api/v1/users`. Это уже исправлено: customer API больше не экспонирует этот флаг и всегда создает обычную identity.
- `RequireUserPermissionAttribute` и `RequireCompanyFeatureAttribute` дают `IsSuperAdmin` bypass в customer контуре.
- Company management endpoints не должны жить в customer host; route может оставаться доменным `/api/v1/companies`, но должен обслуживаться company API host.
- Global unique `users.Email` и `auth_identities.Email` блокируют будущий multi-company account.
- Global unique `roles.Name` конфликтует с company-scoped ролями.
- Cross-context onboarding компании не атомарен.

#### Выводы для этапа 1 и 2

- Начинать стоит с отделения admin frontend и company API host, не трогая сразу схему `Account/Membership`.
- В backend сначала добавить platform authorization policy и route-level разделение.
- После route split убрать `IsSuperAdmin` bypass из customer permission checks.
- Для миграции `Account/Membership` использовать expand-and-contract, потому что текущая модель глубоко встроена в JWT, sessions, password reset, invitations и users API.

### Этап 1. Отделение admin frontend

- Создать отдельный frontend-проект для platform admin.
- Перенести экраны списка компаний, создания компании, редактирования тарифа/фичей.
- Убрать platform screens из customer frontend или скрыть их за временным feature flag.
- Разделить env/config для customer и admin frontend.
- Разделить base URL, route guard и storage ключи токенов.
- Подготовить отдельные Dockerfile/compose services для admin frontend.
- Обновить CI/CD: build, test, docker image, deploy для admin frontend.

Результат:

- customer frontend не содержит рабочих platform admin сценариев;
- admin frontend запускается отдельно локально и в compose;
- CI/CD умеет собирать и публиковать admin frontend.

Статус: первый инкремент выполнен 2026-07-31.

Что сделано:

- В `cpq-frontend` добавлен отдельный admin entry:
  - `src/admin/index.html`;
  - `src/admin/main.tsx`;
  - `src/admin/AdminApp.tsx`;
  - `src/admin/AdminRoutes.tsx`.
- Admin app запускается отдельной командой `npm run dev:admin` на порту `5174`.
- Admin app собирается отдельной командой `npm run build:admin` в `dist-admin`.
- Customer app продолжает запускаться через `npm run dev`/`npm run dev:customer` и собираться через `npm run build`/`npm run build:customer`.
- Из customer routing удален маршрут `/tenant-administration`.
- Из customer navigation удален пункт администрирования организаций.
- Admin app содержит только platform route `/companies` и временный redirect `/tenant-administration -> /companies`.
- Admin app использует отдельный localStorage namespace через `VITE_AUTH_STORAGE_PREFIX=cpq-admin`.
- Dockerfile frontend-проекта параметризован через `APP_TARGET=customer|admin`.
- `docker-compose.yml` frontend-проекта получил отдельный service `admin-frontend` с локальным портом `8081:80`.
- GitLab CI frontend-проекта получил отдельный image `admin-frontend` и job `admin_frontend_build`.
- Добавлены Kubernetes manifests:
  - `.helm/admin-frontend-deployment.yaml`;
  - `.helm/admin-frontend-service.yaml`.

Проверка:

- `npm run typecheck` - успешно.
- `npm run build:customer` - успешно.
- `npm run build:admin` - успешно.
- `npm run lint` - успешно.

Ограничения текущего инкремента:

- Admin app использует доменные company routes `/api/v1/companies` через отдельный company API host.
- Промежуточный перенос backend routes с authorization segment отменен: `admin` оставлен только как authorization/entrypoint concern.
- Production routing/domain для admin frontend нужно финализировать отдельно: текущий compose дает локальный доступ через `http://localhost:8081`.

### Этап 2. Выделение platform admin API

- Добавить отдельный platform-protected company API surface.
- Перенести company-management endpoint'ы из общих маршрутов в admin API.
- Добавить отдельную authorization policy для platform admins.
- Оставить старые маршруты временно deprecated, если это нужно для плавного перехода frontend.
- Запретить platform-level поля в customer DTO.
- Расширить аудит platform actions.

Результат:

- создание/редактирование компаний доступно только через platform admin API;
- customer API больше не содержит platform-management surface;
- проверка platform прав централизована.

Статус: первый инкремент выполнен 2026-07-31.

Что сделано:

- Добавлена стандартная ASP.NET Core authorization policy `PlatformAdmin`.
- Policy зарегистрирована в `Core.CPQ.API.Host/Program.cs` и пока проверяет существующий claim `isSuperAdmin`.
- Добавлен общий constant `CpqAuthorizationPolicies.PlatformAdmin`.
- Company-management и system-features маршруты защищены policy `PlatformAdmin`.
- Добавлены новые platform-protected company routes:
  - `GET /api/v1/companies`;
  - `POST /api/v1/companies`;
  - `PUT /api/v1/companies/{companyId}`;
  - `DELETE /api/v1/companies/{companyId}`;
  - `PUT /api/v1/companies/{companyId}/features`;
  - `GET /api/v1/system-features`.
- Admin frontend переключен на company API host и доменные routes `/api/v1/companies`, `/api/v1/system-features`.
- Добавлены route/policy contract tests для company API.

Проверка:

- `dotnet test Core.CPQ.Company.UnitTests/Core.CPQ.Company.UnitTests.csproj` - успешно.
- `dotnet test Core.CPQ.OrganizationAccess.Api.UnitTests/Core.CPQ.OrganizationAccess.Api.UnitTests.csproj` - успешно.
- `npm run typecheck` во frontend - успешно.
- `npm run build:customer` во frontend - успешно.
- `npm run build:admin` во frontend - успешно.
- `npm run lint` во frontend - успешно.

Ограничения текущего инкремента:

- Policy `PlatformAdmin` все еще основана на legacy claim `isSuperAdmin`.
- Service-level проверки `actor.IsSuperAdmin` оставлены как defense-in-depth до этапа 3.
- Legacy routes `/api/v1/companies` и `/api/v1/system-features` удалены сразу после переключения admin frontend.
- Аудит platform actions пока не расширен; это лучше делать вместе с `SupportSession`/новым request context.

### Этап 3. Физическое разделение company API и новая authorization-модель

Архитектурное уточнение от 2026-07-31:

- не вводим `AccessContextKind` в `ICurrentUserAccessor`;
- `ICurrentUserAccessor` остается тонкой HTTP-оберткой над customer token;
- platform admin context живет только в company API host;
- customer API не должен знать policy `PlatformAdmin`;
- окончательная защита должна быть через разные JWT audiences/clients, а до этого используется legacy bridge по claim `isSuperAdmin`.
- уточнение от 2026-07-31: `Admin` не является доменом; это authorization/entrypoint. Company management и system features относятся к домену `Company`, поэтому API-слой и host называются по домену.

План работ:

- Создать отдельный `Core.CPQ.Company.API.Host`.
- Не держать отдельный `Core.CPQ.Company.Api`: для полноценного микросервиса HTTP boundary принадлежит самому host.
- Перенести company-management, system-features и platform auth в Minimal API endpoints внутри `Core.CPQ.Company.API.Host`.
- Экспонировать platform admin routes из company API:
  - `GET /api/v1/companies`;
  - `POST /api/v1/companies`;
  - `PUT /api/v1/companies/{companyId}`;
  - `DELETE /api/v1/companies/{companyId}`;
  - `PUT /api/v1/companies/{companyId}/features`;
  - `GET /api/v1/system-features`;
  - `POST /api/v1/auth/login`;
  - `POST /api/v1/auth/refresh`;
  - `DELETE /api/v1/auth/logout`.
- Убрать подключение `Company.Api` из customer host.
- Зарегистрировать `PlatformAdmin` policy только в company API host.
- В customer host зарегистрировать только company authorization:
  - `CompanyAccessRequirement`;
  - `CompanyPermissionRequirement`;
  - `CompanyFeatureRequirement`;
  - dynamic `IAuthorizationPolicyProvider` для policies `CompanyPermission:*` и `CompanyFeature:*`.
- Превратить старые `RequireUserPermission`/`RequireCompanyFeature` в совместимые `[Authorize(Policy = ...)]`-атрибуты.
- Убрать `IsSuperAdmin || permission` из customer permission/feature checks.
- Убрать `IsSuperAdmin` из `ICurrentUserAccessor`.
- Убрать `AsyncLocalUserAccessor` и `ICurrentUserAccessorFactory`.
- `HttpRequestContextFactory` в customer API всегда создает обычный customer `ActorContext` без platform privileges.
- Обновить CI/CD и docker compose для отдельного company API image/service.

Результат:

- platform admin не получает автоматический bypass внутри customer API;
- company-management admin routes физически отсутствуют в customer host;
- policy `PlatformAdmin` находится только в `Core.CPQ.Company.API.Host`;
- customer API отказывает legacy platform token с `isSuperAdmin=true` через `CompanyAccessRequirement`;
- company API продолжает использовать legacy `isSuperAdmin` только как временный bridge до полноценного `Account/Membership/platform token`;
- service-level проверки `actor.IsSuperAdmin` остаются только для platform use cases вроде создания компании и обновления системных фич.

Статус: выполнено 2026-07-31.

Что сделано:

- Добавлен `Core.CPQ.Company.API.Host`.
- Удален проект `Core.CPQ.Company.Api`; distributed controllers больше не используются.
- Company-management, system-features и platform auth routes перенесены в Minimal API endpoints:
  - `Core.CPQ.Company.API.Host/Endpoints/CompanyApiEndpoints.cs`.
- В company API host добавлены platform authorization/context компоненты:
  - `ICurrentPlatformAdminAccessor`;
  - `IPlatformAdminContextFactory`;
  - `PlatformAdminRequirement`;
  - `PlatformAdminAuthorizationHandler`.
- Customer `Core.CPQ.API.Host` больше не подключает `AddCompanyControllers()`.
- Customer `Core.CPQ.API.Host` больше не регистрирует `PlatformAdmin` policy.
- `Core.CPQ.Framework.Api` содержит только customer authorization policies/requirements.
- `ICurrentUserAccessor` больше не содержит `IsSuperAdmin`.
- Удалены `AsyncLocalUserAccessor`, `CurrentUserAccessorFactory`, `ICurrentUserAccessorFactory`, `UserInfo`.
- `RequireUserPermissionAttribute` и `RequireCompanyFeatureAttribute` переведены на ASP.NET Core authorization policies.
- `WebPricesFeatureGuard` больше не пропускает superadmin actor мимо проверки фичи компании.
- `docker-compose.api.yml` получил сервис `core.cpq.company.api`.
- `.gitlab-ci.yml` собирает и пушит `COMPANY_API_IMAGE`.
- `Core.CPQ.slnx` получил project `Core.CPQ.Company.API.Host`.

Проверка:

- `dotnet build Core.CPQ.API.Host/Core.CPQ.API.Host.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.Company.API.Host/Core.CPQ.Company.API.Host.csproj` - успешно.
- `dotnet test Core.CPQ.Company.UnitTests/Core.CPQ.Company.UnitTests.csproj` - успешно.
- `dotnet test Core.CPQ.OrganizationAccess.Api.UnitTests/Core.CPQ.OrganizationAccess.Api.UnitTests.csproj` - успешно.
- `dotnet test Core.CPQ.WebPrices.Application.UnitTests/Core.CPQ.WebPrices.Application.UnitTests.csproj --filter WebPricesFeatureGuardTests` - успешно.
- `dotnet build Core.CPQ.slnx --no-restore` - успешно.

Дополнение от 2026-07-31:

- Admin frontend переключен на company API host:
  - dev proxy для admin app смотрит на `VITE_ADMIN_API_URL` или `http://localhost:8082`;
  - platform auth routes идут через `/api/v1/auth/*` на company API host;
  - platform profile вынесен из auth group в `GET /api/v1/me` на company API host.
- JWT audience/client разведены:
  - customer API валидирует `cpq-customer-api`;
  - company API для platform routes валидирует `cpq-admin-api`;
  - legacy `jwt:Audience` сохранен как fallback для конфигураций, где новые ключи еще не заданы.
- Customer login/refresh выпускает только customer token.
- Platform admin login/refresh выпускает только admin token.
- Superadmin identity больше не может получить customer token через обычный customer login.

Проверка дополнения:

- `dotnet build Core.CPQ.slnx --no-restore` - успешно.
- `dotnet test Core.CPQ.Auth.Application.UnitTests/Core.CPQ.Auth.Application.UnitTests.csproj --no-restore` - успешно после `dotnet restore ... --ignore-failed-sources`, потому что приватный NuGet feed вернул `403`.
- `dotnet test Core.CPQ.Company.UnitTests/Core.CPQ.Company.UnitTests.csproj` - успешно.
- `npm run typecheck` во frontend - успешно.
- `npm run build:customer` во frontend - успешно.
- `npm run build:admin` во frontend - успешно.
- `npm run lint` во frontend - успешно.

Ограничения текущего инкремента:

- `PlatformAdmin` policy пока основана на legacy claim `isSuperAdmin`.
- `CompanyServices` пока принимает `ActorContext` с `IsSuperAdmin`; это оставлено для platform use cases, но такой actor теперь создается только company API platform context factory.
- В production без API Gateway нужен reverse proxy или явный `VITE_API_BASE_URL`/`VITE_AUTH_BASE_URL` для admin frontend.

### Этап 4. Введение Account и Membership параллельно текущему User

- Добавить новые таблицы `accounts`, `external_identities`, `memberships`.
- Добавить EF entities, repositories, services.
- Не удалять старые `users` и `identities` на этом этапе.
- Добавить backfill migration:
  - каждый текущий `Identity/User` превращается в `Account`;
  - текущий `User.CompanyId`, `RoleId`, `DepartmentId`, `Position` превращается в `Membership`;
  - текущий local password hash переносится в `ExternalIdentity`.
- Добавить уникальные ограничения:
  - `accounts.email`;
  - `memberships(account_id, company_id)`;
  - `external_identities(provider_type, provider_user_id)`.

Результат:

- новые таблицы заполнены prod-данными;
- старый код продолжает работать;
- можно сравнивать старые и новые read-модели.

Статус: выполнено 2026-07-31.

Что сделано:

- В Auth domain добавлены:
  - `Account`;
  - `ExternalIdentity`;
  - `ExternalIdentityProviderType`.
- В Users domain добавлены:
  - `Membership`;
  - `MembershipStatus`.
- Добавлены read-only сервисы для dual read/compare:
  - `IAccountService`;
  - `IMembershipService`.
- Добавлены repositories и EF configurations:
  - `IAccountRepository` / `AccountRepository`;
  - `IExternalIdentityRepository` / `ExternalIdentityRepository`;
  - `IMembershipRepository` / `MembershipRepository`.
- Добавлена Auth migration `AddAccountsAndExternalIdentities`:
  - создает `accounts`;
  - создает `external_identities`;
  - backfill: `Account.Id = auth_identities.UserId`;
  - backfill: local `ExternalIdentity.Id = auth_identities.Id`;
  - переносит legacy `PasswordHash` в local external identity.
- Добавлена Users migration `AddMemberships`:
  - создает `memberships`;
  - backfill: `Membership.Id = users.Id`;
  - backfill: `Membership.AccountId = users.Id`;
  - переносит `CompanyId`, `RoleId`, `DepartmentId`, `Position`;
  - сохраняет `LegacyUserId = users.Id`.
- Старые таблицы `users` и `auth_identities` не удалялись и runtime flow не переключался.
- EF model snapshots обновлены вручную, потому EF tooling в текущих startup projects не подключает `Microsoft.EntityFrameworkCore.Design`.

Архитектурная деталь:

- `AuthDbContext` и `OrganizationAccessDbContext` используют разные connection strings, поэтому migration не должна зависеть от cross-db join.
- Для expand-этапа `AccountId` детерминированно равен legacy `User.Id` / `Identity.UserId`.
- Это позволяет заполнить `memberships` из Users DB независимо от Auth DB и сохранить возможность сравнения старой и новой модели.

Проверка:

- `dotnet build Core.CPQ.Auth.Infrastructure/Core.CPQ.Auth.Infrastructure.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.OrganizationAccess.Infrastructure/Core.CPQ.OrganizationAccess.Infrastructure.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.Auth.Application/Core.CPQ.Auth.Application.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.slnx --no-restore` - успешно.

### Этап 5. Перенос invitation flow

- Изменить invitation accept:
  - найти или создать `Account`;
  - создать `Membership`;
  - привязать `ExternalIdentity`, если нужен local password;
  - пометить invitation accepted.
- Изменить validation response, чтобы frontend понимал, нужно ли создать пароль или войти существующим account.
- Добавить обработку кейса: email уже существует и приглашен в новую company.
- Добавить resend/revoke invitations для admin и customer контуров.
- Проверить лимиты `MaxWorkerCount` по активным и pending memberships/invitations.

Результат:

- invitation больше не обязан создавать новый глобальный user;
- один email может быть приглашен в несколько компаний;
- лимиты считаются по memberships.

Статус: выполнено 2026-08-01.

Что сделано:

- `ValidateInvitationResponse` расширен флагами:
  - `AccountExists`;
  - `RequiresPassword`.
- `AcceptInvitationRequest.Password` сделан nullable:
  - новый account все еще требует пароль;
  - существующий account может принять invitation без создания нового local password.
- `Invitation` расширен полем `InvitedAccountId`.
- Добавлена Auth migration `AddInvitationInvitedAccountId`:
  - добавляет `invitations.InvitedAccountId`;
  - backfill по `accounts.NormalizedEmail`;
  - добавляет индекс `IX_invitations_InvitedAccountId`.
- `CreateInvitationAsync` больше не запрещает email глобально:
  - если `Account` уже существует, invitation привязывается к нему;
  - если `Membership` в этой company уже существует, invitation запрещается;
  - повторное pending invitation для того же email/company запрещается.
- `AcceptInvitationAsync` переведен на expand-flow:
  - найти существующий `Account` по `InvitedAccountId`/email или создать новый;
  - создать local `ExternalIdentity`, если создается новый local account;
  - создать `Membership`;
  - пометить invitation accepted.
- Legacy bridge сохранен:
  - для нового account создается legacy `User`;
  - legacy `Identity` создается через `EnsureIdentityAsync`;
  - для существующего account новый legacy `User/Identity` не создается, потому старая схема имеет unique email.
- `IMembershipService` расширен command-операциями:
  - `CreateFromInvitationAsync`;
  - `CountActiveByCompanyAsync`.
- Лимит `MaxWorkerCount` в invitation create теперь считается как:
  - active memberships;
  - живые pending invitations.
- Добавлен resend endpoint:
  - `POST /api/v1/invitations/{id}/resend`;
  - token и `ExpiresAt` пересоздаются;
  - accepted/revoked invitations не отправляются повторно.

Ограничение переходного периода:

- Пользователь, приглашенный в новую company как уже существующий `Account`, получает новый `Membership`, но текущий login/token flow еще не умеет выбирать company по memberships.
- Полноценный вход такого account в несколько компаний переносится на этап 6.

Проверка:

- `dotnet build Core.CPQ.Auth.Application/Core.CPQ.Auth.Application.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.OrganizationAccess.Application/Core.CPQ.OrganizationAccess.Application.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.Auth.Infrastructure/Core.CPQ.Auth.Infrastructure.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.slnx --no-restore` - успешно.

### Этап 6. Перенос login и token flow

- Изменить login так, чтобы он аутентифицировал `Account`, а не `Identity` с одним `CompanyId`.
- Добавить endpoint выбора компании, если у account несколько memberships.
- Добавить `membershipId` в рабочий access token.
- Сохранить `companyId` в token для совместимости на переходный период.
- Добавить platform token для admin frontend.
- Добавить refresh flow с учетом выбранного membership/platform context.
- Добавить logout/session management по account и provider.

Результат:

- customer token всегда связан с конкретным membership;
- platform token не маскируется под клиентскую компанию;
- multi-company account становится возможным.

Статус: выполнено 2026-08-02.

Реализация:

- `AuthService.LoginAsync` переведен с legacy `Identity` на `Account + ExternalIdentity`.
- Customer login больше не выдает токен platform admin'у.
- После успешной проверки пароля backend загружает active memberships account'а:
  - если membership один, сразу выдается рабочая пара `accessToken/refreshToken`;
  - если memberships несколько, выдается короткоживущий `selectionToken` и список доступных memberships;
  - если active memberships нет, login отклоняется.
- Добавлен customer endpoint выбора компании:
  - `POST /api/v1/auth/select-membership`;
  - принимает `selectionToken` и `membershipId`;
  - проверяет, что selection session принадлежит этому account и membership активен;
  - отзывает selection session и выпускает рабочие токены под выбранный membership.
- Рабочий customer access token теперь содержит:
  - `accountId`;
  - `membershipId`;
  - `externalIdentityId`;
  - `legacyUserId`, если membership связан со старым `User`;
  - старый `userId` как legacy subject для совместимости;
  - `companyId` для текущего `CompanyContext` на переходный период;
  - role/permissions из роли выбранного membership.
- Platform admin token теперь выпускается отдельным flow:
  - `LoginPlatformAdminAsync`;
  - audience `Admin`;
  - без `companyId` и без `membershipId`;
  - с platform permission `platform.admin`.
- `Session` расширена transition-полями:
  - `AccountId`;
  - `ExternalIdentityId`;
  - `MembershipId`;
  - `Audience`.
- Добавлена Auth migration `AddAccountMembershipSessionContext`:
  - добавляет новые поля в `auth_sessions`;
  - backfill: `AccountId = UserId`, `ExternalIdentityId = IdentityId`;
  - добавляет индексы по account/external identity/membership/audience.
- Refresh flow разделен по audience:
  - customer refresh требует выбранный active membership;
  - admin refresh требует platform admin account и отсутствие membership context;
  - legacy sessions без `AccountId` оставлены как fallback на переходный период.
- Logout теперь отзывает sessions по `AccountId` и дополнительно по legacy `UserId` для совместимости.
- `ICurrentUserAccessor` и `ActorContext` расширены nullable-полями `AccountId`, `MembershipId`, `LegacyUserId`.
- `HttpRequestContextFactory` продолжает строить `CompanyContext` из `companyId` claim, но actor уже получает account/membership context.
- `GET /api/v1/users/me` получил переходный fallback: если legacy `User` не найден, профиль собирается из текущего `Membership`.

Ограничения переходного периода:

- `CompanyContext` пока остается основан на `companyId` в токене. Полный перенос customer-domain authorization на `MembershipId` относится к следующему этапу.
- Customer user-management еще не является чистым управлением memberships. Это задача этапа 7.
- `TokenPairDto` вынесен в общий contract и теперь используется и customer auth, и company API host для platform admin login.

Проверка:

- `dotnet build Core.CPQ.slnx --no-restore` - успешно.
- `dotnet test Core.CPQ.Auth.Application.UnitTests/Core.CPQ.Auth.Application.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.OrganizationAccess.Api.UnitTests/Core.CPQ.OrganizationAccess.Api.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.Company.UnitTests/Core.CPQ.Company.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.WebPrices.Application.UnitTests/Core.CPQ.WebPrices.Application.UnitTests.csproj --no-restore` - успешно.

### Этап 7. Перенос Users API на Membership

- Переименовать или адаптировать клиентские методы:
  - `users` как временное имя;
  - позднее `members` как более точное имя.
- Все списки пользователей компании читать из `Membership`.
- `RoleId`, `DepartmentId`, `Position`, статус участника менять в `Membership`.
- Профильные данные account менять отдельно.
- Ужесточить методы, которые сейчас ищут пользователя только по `UserId`/email без `CompanyContext`.
- Сохранить совместимые DTO на переходный период, если frontend еще ожидает `UserDto`.

Результат:

- customer user-management становится управлением memberships;
- данные account не смешиваются с ролью в конкретной компании.

Статус: выполнено 2026-08-02.

Реализация:

- Member-management read/write переведен на `Membership` как источник company-scoped данных:
  - `GET /api/v1/users`;
  - поиск пользователей;
  - фильтр по отделу;
  - фильтр по роли;
  - подсчет участников компании больше не является публичным users-сценарием.
- Legacy `User` оставлен как compatibility layer:
  - старый `UserId` продолжает приниматься во входных параметрах там, где еще есть старые бизнес-ссылки;
  - публичный `MemberDto.Id` теперь равен `Membership.Id`;
  - `Email`/`Fio` берутся из `Account`, legacy `User` используется как fallback;
  - `Phone` пока берется только из legacy `User`, потому `Account.Phone` еще не введен.
- `GET /api/v1/users/{id}` теперь проверяет текущий `CompanyContext` и умеет принимать:
  - legacy `UserId`;
  - новый `Membership.Id`.
- `PUT /api/v1/users/{id}` обновляет company-scoped данные в `Membership`:
  - `RoleId`;
  - `DepartmentId`;
  - `Position`.
- Для legacy membership `PUT /api/v1/users/{id}` дополнительно синхронизирует старый `User`:
  - `Fio`;
  - `Phone`;
  - `RoleId`;
  - `DepartmentId`;
  - `Position`.
- `/api/v1/users/me` переведен на membership-first:
  - если в токене есть `membershipId`, роль/отдел/должность читаются из `Membership`;
  - legacy `User` используется только как fallback для старых токенов и телефона.
- `UserLookupService` для назначения исполнителей переведен на membership context:
  - текущий отдел берется из текущего membership;
  - кандидаты берутся из active memberships той же company/department;
  - lookup принимает как legacy `UserId`, так и `Membership.Id`.
- `RoleService` больше не проверяет занятость роли через legacy `users`:
  - удаление роли запрещается по active memberships;
  - счетчик пользователей роли считается по active memberships.
- Старый direct `POST /api/v1/users` удален:
  - customer API больше не создает legacy `User`;
  - целевой пользовательский onboarding идет через invitations;
  - invitation accept создает `Account` и `Membership`, а не `User`/legacy `Identity`.
- Добавлен endpoint:
  - `GET /api/v1/memberships`;
  - возвращает memberships текущего `Account`;
  - нужен для отображения доступных компаний и будущего переключения company context.
- `Users.Application` теперь зависит от `Auth.Contract`, чтобы читать публичный профиль `Account` через `IAccountService`, не связываясь с Auth persistence/domain.
- `IAccountService` расширен batch-методом `GetByIdsAsync`.

- `UserDto` удален, `UsersController` возвращает `MemberDto`. Название route `/users` пока остается compatibility API, хотя данные уже строятся от `Membership`.
- Добавлен основной REST-neutral route `/api/v1/members`; старый `/api/v1/users` пока остается compatibility alias.
- Добавлен customer profile endpoint `GET /api/v1/me`; старый `GET /api/v1/users/me` пока остается compatibility alias.
- Lookup исполнителей получил route `/api/v1/member-lookup` и поле `membershipId`; старые `/api/v1/user-lookup`, `userId`, `lastUserId` пока остаются aliases.
- Для memberships без legacy `User` поле `Phone` будет пустым до введения `Account.Phone` или отдельного account profile API.
- Статус membership (`Active/Suspended/Removed`) пока не вынесен в отдельный публичный endpoint управления участником.

Проверка:

- `dotnet build Core.CPQ.OrganizationAccess.Application/Core.CPQ.OrganizationAccess.Application.csproj --no-restore` - успешно.
- `dotnet build Core.CPQ.slnx --no-restore` - успешно.
- `dotnet test Core.CPQ.OrganizationAccess.Api.UnitTests/Core.CPQ.OrganizationAccess.Api.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.Auth.Application.UnitTests/Core.CPQ.Auth.Application.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.Company.UnitTests/Core.CPQ.Company.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.WebPrices.Application.UnitTests/Core.CPQ.WebPrices.Application.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.ProductConfigurator.Application.UnitTests/Core.CPQ.ProductConfigurator.Application.UnitTests.csproj --no-restore` - проект собран, тесты не обнаружены.

### Что осталось от legacy `User`

На текущий момент `User` больше не должен быть primary domain aggregate для участия человека в компании. Его роль стала переходной:

- `Membership` хранит company-scoped состояние участника:
  - `CompanyId`;
  - `RoleId`;
  - `DepartmentId`;
  - `Position`;
  - `Status`;
  - `LegacyUserId`.
- `Account` хранит глобальную identity/profile часть:
  - email;
  - ФИО;
  - активность account;
  - platform-admin признак на переходный период.
- Legacy `User` еще остается для:
  - хранения `Phone`, пока `Account.Phone` не введен;
  - fallback чтения `Fio/Email`, если account еще не найден;
  - старого `Identity.UserId`;
  - password reset/session fallback;
  - существующих business rows, где actor/assignee/comment author раньше был сохранен как старый `UserId`.

Текущие места, где `User` еще физически живет в коде:

- `Core.CPQ.OrganizationAccess.Domain/Entities/User.cs`;
- `IUserRepository` / `UserRepository`;
- legacy `IUserRepository` / `UserRepository` как временный read/sync мост;
- `GetCurrentUserInfoQueryHandler` fallback;
- `UserLookupService` fallback;
- `Auth.Domain.Identity.UserId`;
- `Auth.Domain.Session.UserId`;
- `PasswordResetAttempt.UserId`;
- `Membership.LegacyUserId`;
- DTO/контракты с именами `UserLookupDto`, `UpdateUserRequest`;
- старые имена колонок product configurator/support/web prices audit/assignee/comment полей, хотя новые writes уже используют `MembershipId`.

### Auth/Profile boundary

Сейчас в backend есть два похожих endpoint'а в разных service boundaries:

- customer/user profile: `GET /api/v1/users/me` в `Core.CPQ.OrganizationAccess.Api`;
- platform admin profile: `GET /api/v1/me` в `Core.CPQ.Company.API.Host`.

Первичный cleanup выполнен: platform profile больше не висит на `/api/v1/auth/me`, customer profile получил `/api/v1/me`.

Целевое разделение:

- Auth service/microservice отвечает за:
  - authentication;
  - sessions;
  - token issuing/refresh/revocation;
  - local/external providers;
  - account identity links;
  - список доступных memberships для выбора контекста.
- Customer API отвечает за текущий рабочий профиль в выбранной компании:
  - текущий `Membership`;
  - role/permissions;
  - department;
  - company features;
  - user-facing profile DTO.
- `GET /api/v1/auth/me` убран из company API auth group. Auth route остался только для login/refresh/logout token operations.
- Переименовать profile endpoints в REST-neutral routes:
  - customer: `GET /api/v1/me` или `GET /api/v1/memberships/current`;
  - platform admin: `GET /api/v1/me` в company API host или admin-domain profile route, но не `/api/v1/auth/me`.
- После появления отдельного Auth microservice спрятать local password, Keycloak/OIDC/SAML/LDAP/AmoCRM/Bitrix providers за auth boundary. Customer/company services должны получать уже нормализованный `AccountId` и выбранный `MembershipId`, а не знать детали provider'ов.

### Этап 8. Cleanup старой модели

Цель этапа: удалить compatibility layer, чтобы runtime-модель была `Account + Membership`, а не `Account + Membership + User`.

Статус: частично выполнено, runtime writes переведены на `Account + Membership`, legacy storage/aliases оставлены как миграционный мост.

#### Выполнено в первом проходе cleanup

- Удалено прямое создание legacy `User` через customer API:
  - удален `POST /api/v1/users`;
  - удалены `CreateUserWithIdentityRequest`, `CreateUserCommand`, `CreateUserRequest`;
  - старый сценарий создания `User` удален вместе с `UserService`.
- Invitation accept больше не создает legacy `User` и legacy `Identity`:
  - для нового email создается `Account` + local `ExternalIdentity`;
  - участие в компании создается как `Membership`;
  - `Membership.LegacyUserId` для новых приглашений заполняется `null`.
- Public users contract переведен с `UserDto` на `MemberDto`:
  - member-management API возвращает `MemberDto`;
  - `MemberDto` явно содержит `MembershipId`, `AccountId`, `CompanyId`, `Status`;
  - `MemberDto.Id` на runtime-контракте равен `Membership.Id`, а не legacy `User.Id`;
  - удалены старые `UserDto` и `UserMapper`.
- `LegacyUserId` убран из публичного `MembershipDto` и из новых customer JWT:
  - новые customer tokens используют `membership.Id` как `NameIdentifier`;
  - старый claim `legacyUserId` поддерживается только на чтение для уже выданных токенов.

#### Выполнено во втором проходе cleanup

- Legacy claims:
  - новые customer tokens продолжают использовать selected `Membership.Id` как subject/runtime actor id;
  - legacy refresh flow больше не добавляет отдельный `legacyUserId` claim в новые access tokens;
  - `HttpContextUserAccessor.LegacyUserId` оставлен как compatibility read: сначала читает старый claim, а для старых токенов без `membershipId` использует `NameIdentifier`.
- Users API compatibility:
  - добавлен основной route `/api/v1/members` поверх тех же member-management действий;
  - добавлен customer profile endpoint `GET /api/v1/me`;
  - customer profile response получил явные `MembershipId` и `AccountId`; `UserId` оставлен как compatibility field;
  - в company API platform profile перенесен с `/api/v1/auth/me` на `GET /api/v1/me`;
  - добавлен route `/api/v1/member-lookup`;
  - `UserLookupDto` теперь отдает `MembershipId`, а `UserId` оставлен как compatibility alias;
  - cursor response теперь отдает `NextLastMembershipId`, а `NextLastUserId` оставлен как compatibility alias.
- CompanyAccess service split:
  - добавлены целевые контракты `IMembershipManagementService`, `ICurrentProfileService`, `IActorLookupService`;
  - `UsersController` зависит от `IMembershipManagementService` и `ICurrentProfileService`;
  - product configurator и web prices зависят от `IActorLookupService`, а не от общего `IUserService`;
  - `IUserService` / `UserService` удалены, вместо них используются узкие контракты `IMembershipManagementService`, `ICurrentProfileService`, `IActorLookupService`.

#### Выполнено в третьем проходе cleanup

- Business modules:
  - `RequestContext` получил явные `MembershipId`, `AccountId`, `ActorId`;
  - application handlers в product configurator, web prices и support больше не используют `RequestContext.UserId` для новых company-scoped записей;
  - новые audit/assignee/comment/executor values пишутся как `MembershipId`;
  - старые имена колонок (`UserId`, `AuthorId`, `ExecutorId`, `CreatedBy`, `UpdatedBy`) пока не переименованы, потому для этого нужны отдельные DB migrations и backfill существующих rows через `memberships.LegacyUserId`.
- Initializers:
  - `AdminMembershipInitializer` больше не создает legacy `User`;
  - bootstrap company/role/department вынесен в `IAdminMembershipBootstrapService`;
  - `AdminIdentityInitializer` создает/обновляет `Account` и local `ExternalIdentity` через `IAccountProvisioningService`;
  - platform admin bootstrap создает `Membership` в системной company без legacy `User`.
- Frontend contracts:
  - customer profile переключен на `GET /api/v1/me`;
  - user management API переключен на `/api/v1/members`;
  - executor lookup переключен на `/api/v1/member-lookup`;
  - frontend DTO теперь явно принимает `membershipId`, `accountId`, `companyId`, старые `userId`/`lastUserId` оставлены только как fallback для переходного backend response.
- API contracts:
  - primary customer routes теперь `/api/v1/me`, `/api/v1/members`, `/api/v1/member-lookup`;
  - compatibility aliases `/api/v1/users`, `/api/v1/users/me`, `/api/v1/user-lookup` остаются только на backend до отдельного contract-removal шага;
  - термин `User` остается допустимым в UI-текстах как "пользователь", но не как доменная сущность для новой модели.

Оставшийся переходный мост:

- `Membership.LegacyUserId`, `IUserRepository` и fallback чтение legacy `User` пока остаются внутри backend, чтобы старые данные, старые токены и существующие business-ссылки не отвалились одномоментно.
- Compatibility aliases `/api/v1/users`, `/api/v1/users/me`, `/api/v1/user-lookup`, `userId`, `lastUserId` пока оставлены для старых клиентов и старых токенов.
- `IUserRepository` остается только для fallback/profile enrichment/password reset legacy path и синхронизации старой таблицы, но не для новых onboarding writes.
- `Identity.UserId`, `Session.UserId`, `PasswordResetAttempt.UserId` еще физически существуют и требуют отдельного auth cleanup/migration.

Что нужно выпилить:

- Legacy `User` aggregate:
  - удалить `Core.CPQ.OrganizationAccess.Domain/Entities/User.cs`;
  - удалить `IUserRepository` / `UserRepository`;
  - убрать `DbSet<User>` и `UserConfiguration`;
  - удалить/законтрактить таблицу `users` после миграции всех внешних ссылок.
- Legacy `Identity`:
  - удалить или перестать использовать `Identity.CompanyId`;
  - удалить или перестать использовать `Identity.RoleId`;
  - удалить или перестать использовать `Identity.IsSuperAdmin`;
  - заменить `Identity.UserId` на `AccountId`/`ExternalIdentityId` в password reset и legacy auth fallback.
- Legacy session поля:
  - удалить runtime-зависимость от `Session.UserId`;
  - удалить runtime-зависимость от `Session.IdentityId`;
  - оставить только `AccountId`, `ExternalIdentityId`, `MembershipId`, `Audience`.
- Legacy claims:
  - убрать `legacyUserId`;
  - перестать использовать `ClaimTypes.NameIdentifier` как старый `UserId`;
  - явно решить, что является `sub`: `AccountId` или provider subject;
  - customer context должен браться из `MembershipId`, а `CompanyId` можно оставить только как denormalized claim/cache после проверки membership.
- Users API compatibility:
  - удалить deprecated alias `/api/v1/users`;
  - удалить deprecated alias `/api/v1/users/me`;
  - удалить deprecated alias `/api/v1/user-lookup`;
  - удалить compatibility поля `UserLookupDto.UserId` и `UserSearchCursorResponse.NextLastUserId`;
  - переименовать `UpdateUserRequest` и оставшиеся frontend/domain нейминги в `Member`.
- CompanyAccess services:
  - `IUserService` / `UserService` уже удалены;
  - primary контракты: `IMembershipManagementService`, `ICurrentProfileService`, `IActorLookupService`, `IMemberLookupService`;
  - `AddCompanyAccessService` / `UseCompanyAccessService` стали основными extension-методами;
  - `AddUserService` / `UseUserService` оставлены только как `[Obsolete]` compatibility aliases;
  - удалить fallback чтение legacy `User`;
  - удалить методы, которые ищут пользователя по email без company/membership context.
- Business modules:
  - переименовать DB columns/model properties, где смысл уже стал membership-scoped;
  - для глобального автора/audit actor использовать `AccountId`;
  - подготовить миграции существующих business rows через `memberships.LegacyUserId`.
- Initializers:
  - удалить оставшиеся legacy bootstrap dependencies после удаления `User`.
- Frontend contracts:
  - убрать fallback на `userId` после удаления backend compatibility fields;
  - переименовать внутренние selection props `userId` в `membershipId`, где речь о выборе участника;
  - заменить оставшиеся формы/хуки `CreateUser*` на invitation/member naming.
- Документация и API contracts:
  - зафиксировать, что `User` больше не термин доменной модели;
  - в user-facing текстах можно писать "пользователь", но в API/domain использовать `Account`, `Membership`, `Member`, `Actor`.

Результат:

- модель становится чистой: `Account + Membership`;
- legacy-поля не используются в runtime;
- миграционный код удален.

Проверка третьего прохода cleanup:

- `dotnet build Core.CPQ.slnx --no-restore` - успешно.
- `dotnet test Core.CPQ.OrganizationAccess.Api.UnitTests/Core.CPQ.OrganizationAccess.Api.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.Auth.Application.UnitTests/Core.CPQ.Auth.Application.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.WebPrices.Application.UnitTests/Core.CPQ.WebPrices.Application.UnitTests.csproj --no-restore` - успешно.
- `dotnet test Core.CPQ.ProductConfigurator.Application.UnitTests/Core.CPQ.ProductConfigurator.Application.UnitTests.csproj --no-restore` - проект собран, тесты не обнаружены.
- `npm run typecheck` во frontend - успешно.

## Миграционная стратегия для prod

### Общий принцип

Миграцию делать expand-and-contract:

1. Expand: добавить новые таблицы и код, который может читать новую модель.
2. Backfill: заполнить новые таблицы из текущих данных.
3. Dual read/compare: сравнить старую и новую модель на read-сценариях.
4. Switch write: переключить запись на новую модель.
5. Switch read: переключить чтение на новую модель.
6. Contract: удалить legacy-поля и fallback.

### Backfill

- Для каждого текущего `User` создать или найти `Account` по normalized email.
- Для каждого текущего `Identity` создать `ExternalIdentity`.
- Для каждого текущего `User` создать `Membership` в `User.CompanyId`.
- Если несколько старых пользователей имеют один email в разных компаниях, они должны стать одним `Account` с несколькими `Membership`.
- Если есть конфликт email с разными ФИО/телефонами, выбрать deterministic rule и записать conflict report.

### Rollback

- На ранних этапах старые таблицы не удаляются.
- До switch write rollback означает выключить feature flag новой auth/membership модели.
- После switch write rollback требует reverse sync или запрета rollback без ручной процедуры.

## CI/CD и Docker

- Добавить отдельный pipeline job для admin frontend.
- Добавить отдельный docker image admin frontend.
- Обновить compose для локального запуска:
  - backend API;
  - customer frontend;
  - admin frontend;
  - postgres services;
  - optional Keycloak.
- Добавить env-переменные:
  - admin frontend API URL;
  - customer frontend API URL;
  - auth issuer/audience/client id;
  - feature flag support access;
  - auth provider mode.
- Для on-prem подготовить profile без внешнего support access и без cloud-only providers.

## Тестирование

- Unit tests:
  - authorization requirements;
  - invitation accept;
  - membership permission resolving;
  - account linking;
  - support session rules.
- Integration tests:
  - create company + invite initial admin;
  - accept invitation new account;
  - accept invitation existing account;
  - login with one membership;
  - login with multiple memberships;
  - platform admin cannot call customer API without membership/support context;
  - support session audit.
- Migration tests:
  - one user -> account + membership;
  - same email in multiple companies -> one account + multiple memberships;
  - duplicate/conflict data report;
  - idempotent backfill.
- E2E tests:
  - admin frontend onboarding company;
  - customer admin invites employee;
  - employee accepts invitation and enters company;
  - platform admin opens support session.

## Основные риски

- Переключение auth flow может сломать все frontend-запросы, если не сохранить совместимый `companyId` на переходный период.
- Старые сервисы без `CompanyContext` могут случайно открыть cross-tenant данные.
- Несколько текущих users с одинаковым email могут создать конфликт профилей.
- Platform admin bypass внутри customer API опасен и должен быть удален до полноценного support access.
- Keycloak может усложнить проект, если подключить его до очистки доменной модели.
- On-prem клиенты могут запретить внешний support access, поэтому эта возможность должна быть явно отключаемой.

## Предлагаемый порядок ближайших задач

1. Закрыть известные security gaps в customer API.
2. Создать admin frontend проект и вынести туда company management.
3. Добавить admin API routes и platform authorization policy.
4. Описать текущую DB-схему `Auth/Users/Company`.
5. Спроектировать migration scripts для `Account`, `ExternalIdentity`, `Membership`.
6. Реализовать новые таблицы и backfill без переключения runtime.
7. Перенести invitation accept на новую модель.
8. Перенести login на account + membership.
9. Перенести user management на memberships.
10. Закрыть cleanup старой модели `User/Identity`.
11. Сформировать отдельный дизайн auth microservice boundary перед подключением внешних providers.

## Backlog

- SupportSession и controlled access.
  - Добавить `SupportSession`.
  - Добавить admin endpoint для открытия/закрытия support access.
  - Добавить middleware/context resolver для support access.
  - Добавить режим `ReadOnly`.
  - Добавить аудит: actor account, target company, support session id, reason, affected entity.
  - Для on-prem добавить настройку отключения support access.
  - Результат: сотрудники Core CPQ смогут контролировать клиента без второго email, прозрачно и аудируемо, без расходования клиентских лимитов пользователей.

- Интеграция внешних auth providers.
  - Ввести `AuthProviderConfig`.
  - Добавить provider abstraction: local, Keycloak/OIDC, позднее SAML/LDAP, позднее AmoCRM/Bitrix24.
  - Реализовать linking external identity к account.
  - Для on-prem поддержать настройку provider на уровне инсталляции или company.
  - Не переносить бизнес-роли в Keycloak на первом этапе.
  - Результат: Keycloak/OIDC становится заменяемым provider, а не ядром бизнес-авторизации.

- Спроектировать отдельный Auth microservice.
  - Auth microservice должен скрывать local password flow и внешних providers за единым contract.
  - Customer/company services не должны знать про Keycloak/OIDC/SAML/LDAP/AmoCRM/Bitrix детали.
  - Auth service должен владеть account identity links, sessions, refresh token revocation и provider callbacks.
  - Customer-facing profile должен оставаться в customer boundary как selected membership/current profile, а не расползаться в `/auth/me`.
  - Для cloud/on-prem нужны разные deployment profiles: embedded/local auth, managed external IdP, customer-owned IdP.

- Добавить API Gateway/BFF перед customer и admin API.
  - Единая точка входа должна маршрутизировать customer и company API по host/service boundary, а не через path segment `/admin`.
  - В gateway нужно вынести CORS, TLS termination, rate limiting, request logging/correlation, health routing и будущие правила edge security.
  - Gateway должен явно поддерживать разные JWT audiences/clients: `cpq-customer-api` и `cpq-admin-api`.
  - Для cloud и on-prem нужны отдельные deployment profiles: managed gateway/reverse proxy в cloud и простой self-hosted reverse proxy для on-prem.

- Провести аудит безопасности, персональных данных и соответствия требованиям РКН.
  - Проверить, какие персональные данные собираются, где хранятся, как долго хранятся и кто имеет доступ.
  - Проверить соответствие 152-ФЗ: правовые основания обработки, согласия, политика обработки персональных данных, порядок удаления/изменения данных, локализация хранения для РФ.
  - Проверить cookies/local storage/session storage: какие данные пишутся, нужны ли cookie consent/banner, какие cookies являются strictly necessary, есть ли аналитика/маркетинговые cookies.
  - Проверить регистрацию и приглашения пользователей: согласие с офертой/политикой, подтверждение email, текст писем, фиксация версии согласия и времени акцепта.
  - Проверить логи и audit trail: не пишем ли пароли, токены, email/телефоны сверх необходимого, есть ли маскирование и сроки хранения.
  - Проверить security baseline: password policy, reset password flow, refresh token revocation, rate limiting, brute-force protection, CORS, CSP, HSTS, secure/httponly/samesite cookies.
  - Проверить договорную часть для B2B: кто оператор/обработчик ПДн, DPA/поручение на обработку, SLA по инцидентам, порядок выгрузки и удаления данных клиента.
  - Составить gap report с рисками штрафов, приоритетами исправлений и списком обязательных документов/экранов/endpoint'ов.
