# Architectural Decisions - Phase 2

**Date**: January 27, 2026  
**Phase**: 2 - Testing Infrastructure

---

## Decision 1: SQL Server LocalDB for Integration Tests

**Status**: ✅ APPROVED  
**Date**: January 27, 2026

### Context

Initial spec used InMemory database provider, but encountered EF Core provider conflict when both SQL Server (from Program.cs) and InMemory were registered in the same service provider.

### Decision

Use **SQL Server LocalDB** for integration tests instead of InMemory provider.

### Rationale

1. **Production Parity** - Tests against actual SQL Server, same as production
2. **No Provider Conflicts** - Avoids EF Core's internal service provider limitation
3. **Better Integration Testing** - Tests real constraints, indexes, relationships, FK enforcement
4. **Microsoft Recommended** - Official guidance for ASP.NET Core integration tests
5. **InMemory Limitations** - Doesn't enforce FK constraints, unique indexes, SQL-specific behavior

### Implementation

```csharp
// TestBase.cs - Unique database per test run
services.AddDbContext<TaskManagementDbContext>(options =>
{
    options.UseSqlServer($"Server=(localdb)\\mssqllocaldb;Database={_databaseName};Trusted_Connection=true");
});

// Cleanup after test
public void Dispose()
{
    context.Database.EnsureDeleted();
}
```

### Consequences

- ✅ Reliable, no workarounds needed
- ✅ Tests actual database behavior
- ✅ Catches SQL-specific issues
- ⚠️ Slightly slower than InMemory (but still fast)
- ⚠️ Requires SQL Server LocalDB installed

---

## Decision 2: GraphQL Input Types + DTOs (Both Required)

**Status**: ✅ APPROVED  
**Date**: January 27, 2026

### Context

Question arose whether we need both GraphQL Input Types and Application DTOs, or if we could use Input Types directly in services.

### Decision

Maintain **both** GraphQL Input Types (API layer) and DTOs (Application layer).

### Rationale - Separation of Concerns

**Architecture Layers:**

```
GraphQL Input → Maps to → DTO → Service Layer
   (API)                  (App)    (Business Logic)
```

| Aspect         | GraphQL Input Types       | DTOs                     |
| -------------- | ------------------------- | ------------------------ |
| **Location**   | API layer                 | Application layer        |
| **Purpose**    | GraphQL schema definition | Service layer contracts  |
| **Concern**    | HTTP/GraphQL specifics    | Business logic interface |
| **Attributes** | GraphQL annotations       | Validation attributes    |
| **Depends On** | HotChocolate              | Nothing (clean)          |

### Benefits

1. **Clean Architecture** - API layer doesn't dictate Application layer contracts
2. **Reusability** - Services can be called from GraphQL, REST, gRPC without changes
3. **Single Responsibility** - Each type serves its architectural purpose
4. **Testability** - Service tests don't need GraphQL dependencies

### Implementation

```csharp
// API Layer - GraphQL Input Type
public record LoginInput(string Email, string Password);

// Mutation - Mapping layer
public async Task<AuthResponseDto> Login(LoginInput input, ...)
{
    var dto = new LoginDto(input.Email, input.Password);
    return await authService.LoginAsync(dto);
}

// Application Layer - DTO
public record LoginDto(string Email, string Password);
```

### Consequences

- ✅ Clean separation of concerns
- ✅ Services reusable across API types
- ✅ Follows GraphQL best practices
- ⚠️ Small amount of mapping code (acceptable overhead)

---

## Decision 3: Validation in Service Layer (Not API Layer)

**Status**: ✅ APPROVED  
**Date**: January 27, 2026

### Context

Initial implementation had FluentValidation in Mutation (API layer). Question arose whether validation should remain in API or move to Service layer.

### Decision

Move **validation to Service layer** (Application layer).

### Rationale

1. **Business Logic Responsibility** - Validation is a business rule, not API concern
2. **Reusability** - Validation works across all API types (GraphQL, REST, gRPC)
3. **Clean Architecture** - Service owns its contract validation
4. **Single Responsibility** - API layer only handles request/response mapping
5. **Testability** - Service tests include validation scenarios

### Implementation

**Before (Validation in API):**

```csharp
// Mutation.cs - API Layer (WRONG)
public async Task<AuthResponseDto> Login(
    LoginInput input,
    IAuthService authService,
    IValidator<LoginDto> validator)  // ❌ API knows about validators
{
    var dto = new LoginDto(input.Email, input.Password);
    var validationResult = await validator.ValidateAsync(dto);  // ❌ API validates
    if (!validationResult.IsValid) throw...
    var user = await authService.LoginAsync(dto);
}
```

**After (Validation in Service):**

```csharp
// Mutation.cs - API Layer (CORRECT)
public async Task<AuthResponseDto> Login(
    LoginInput input,
    IAuthService authService)  // ✅ Simple API layer
{
    var dto = new LoginDto(input.Email, input.Password);
    var user = await authService.LoginAsync(dto);  // ✅ Service validates
    var token = tokenService.GenerateToken(user);
    return new AuthResponseDto(token, user.ToResponseDto());
}

// AuthService.cs - Application Layer (CORRECT)
public async Task<User> LoginAsync(LoginDto dto)
{
    var validationResult = await _validator.ValidateAsync(dto);  // ✅ Service validates
    if (!validationResult.IsValid)
        throw new ValidationException(validationResult.Errors);
    // business logic...
}
```

### Consequences

- ✅ Cleaner API layer (only mapping)
- ✅ Validation reusable across API types
- ✅ Service tests include validation
- ✅ Follows Clean Architecture principles
- ⚠️ Service must handle invalid input (acceptable - it's the service's responsibility)

### Migration Notes

- Move `IValidator<TDto>` injection from Mutation to Service constructors
- Remove validation logic from all Mutation methods
- Add validation to all Service methods that accept DTOs
- Service tests should verify validation behavior

---

## Summary

### Approved Architectural Patterns

1. **Testing**: Use SQL Server LocalDB for integration tests
2. **API Design**: GraphQL Input Types map to Application DTOs (both required)
3. **Validation**: Perform in Service layer, not API layer
4. **Separation**: Maintain clean boundaries between layers

### Layer Responsibilities

| Layer              | Responsibilities                                               |
| ------------------ | -------------------------------------------------------------- |
| **API (GraphQL)**  | Request mapping, Response formatting, Authorization attributes |
| **Application**    | Business logic, Validation, Service contracts (DTOs)           |
| **Domain**         | Entities, Value Objects, Business rules                        |
| **Infrastructure** | Database, External services, UnitOfWork                        |

### Clean Architecture Principles Maintained

- ✅ Dependency Inversion (layers depend on abstractions)
- ✅ Single Responsibility (each layer has one purpose)
- ✅ Separation of Concerns (API ≠ Business ≠ Data)
- ✅ Testability (each layer independently testable)
- ✅ Reusability (services usable from any API type)
