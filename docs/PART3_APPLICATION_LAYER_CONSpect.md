                                                                                                                                                                                                                                         # Part 3: Application Layer — Complete Conspect

**For absolute beginners.** Every line explained.

---

## Table of Contents

1. [What is Part 3?](#1-what-is-part-3)
2. [The Big Picture](#2-the-big-picture)
3. [DTOs (Data Transfer Objects)](#3-dtos-data-transfer-objects)
4. [JwtSettings](#4-jwtsettings)
5. [ITokenService & TokenService](#5-itokenservice--tokenservice)
6. [IAuthenticationService & AuthenticationService](#6-iauthenticationservice--authenticationservice)
7. [IRefreshTokenRepository & RefreshTokenRepository](#7-irefreshtokenrepository--refreshtokenrepository)
8. [ICurrentUserContext & CurrentUserContext](#8-icurrentusercontext--currentusercontext)
9. [How It All Connects](#9-how-it-all-connects)

---

## 1. What is Part 3?

**Part 3** is the **Application Layer** — the business logic for **login** and **JWT tokens**.

When a user logs in via the API:
1. We check email + password
2. If correct → we create **tokens** (access + refresh)
3. We save the refresh token in the database
4. We return both tokens to the client

The client then sends the **access token** with every request to prove "I am this user."

---

## 2. The Big Picture

```
┌─────────────────────────────────────────────────────────────────┐
│  CLIENT (e.g. Postman, React app)                                │
│  Sends: POST /api/login  { "email": "...", "password": "..." }  │
└───────────────────────────────┬─────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│  API CONTROLLER (we'll add later)                                │
│  Calls: AuthenticationService.LoginAsync(dto)                   │
└───────────────────────────────┬─────────────────────────────────┘
                                │
                                ▼
┌─────────────────────────────────────────────────────────────────┐
│  AuthenticationService                                           │
│  1. Find user by email                                           │
│  2. Check password                                               │
│  3. Call TokenService → get access + refresh tokens              │
│  4. Save refresh token to DB via RefreshTokenRepository           │
│  5. Return tokens to controller                                  │
└─────────────────────────────────────────────────────────────────┘
```

---

## 3. DTOs (Data Transfer Objects)

**What is a DTO?**  
A simple class used to **carry data** between layers. No logic, just properties.

---

### 3.1 LoginRequestDto

**File:** `Discounts.Application/Authentication/DTOs/LoginRequestDto.cs`

```csharp
namespace Discounts.Application.Authentication.DTOs;

public class LoginRequestDto
{
    public string Email { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
```

**What it does:**  
When the client sends a login request, the body looks like:

```json
{
  "email": "user@example.com",
  "password": "MySecret123"
}
```

This DTO is that JSON turned into a C# object. The controller receives it and passes it to `AuthenticationService.LoginAsync(dto)`.

---

### 3.2 TokenResponseDto

**File:** `Discounts.Application/Authentication/DTOs/TokenResponseDto.cs`

```csharp
namespace Discounts.Application.Authentication.DTOs;

public class TokenResponseDto
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
}
```

**What it does:**  
After a successful login, we return this to the client:

```json
{
  "accessToken": "eyJhbGciOiJIUzI1NiIs...",
  "refreshToken": "a1b2c3d4e5f6..."
}
```

- **AccessToken:** Short-lived (e.g. 30 min). Sent with every API request in the header: `Authorization: Bearer <accessToken>`
- **RefreshToken:** Long-lived (e.g. 7 days). Used to get a new access token when it expires.

---

## 4. JwtSettings

**File:** `Discounts.Application/Authentication/JwtSettings.cs`

```csharp
namespace Discounts.Application.Authentication;

public class JwtSettings
{
    public string Secret { get; set; } = string.Empty;
    public string Issuer { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
    public int ExpirationInMinutes { get; set; }
}
```

**What it does:**  
Stores configuration for JWT tokens. These values come from `appsettings.json`:

```json
"JwtSettings": {
  "Secret": "your-super-secret-key-at-least-32-characters",
  "Issuer": "DiscountsIssuer",
  "Audience": "DiscountsAudience",
  "ExpirationInMinutes": 30
}
```

| Property | Meaning |
|----------|---------|
| **Secret** | Used to sign the token. Must be long and secret. |
| **Issuer** | Who created the token (our app). |
| **Audience** | Who the token is for (our app). |
| **ExpirationInMinutes** | How long the access token is valid. |

---

## 5. ITokenService & TokenService

### 5.1 ITokenService (Interface)

**File:** `Discounts.Application/Authentication/ITokenService.cs`

```csharp
public interface ITokenService
{
    Task<TokenResponseDto> GenerateTokenPairAsync(User user, ...);
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
    ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);
}
```

**What is an interface?**  
A contract. It says: "Whoever implements this must have these methods." We use interfaces so we can swap implementations (e.g. for testing) and keep layers loosely coupled.

---

### 5.2 TokenService (Implementation)

**File:** `Discounts.Application/Authentication/TokenService.cs`

#### Constructor

```csharp
private readonly JwtSettings _jwtSettings;
private readonly UserManager<User> _userManager;

public TokenService(IOptions<JwtSettings> jwtSettings, UserManager<User> userManager)
{
    _jwtSettings = jwtSettings.Value;
    _userManager = userManager;
}
```

- `JwtSettings` — config for signing tokens
- `UserManager<User>` — to get the user's roles from the database

---

#### GenerateTokenPairAsync

```csharp
public async Task<TokenResponseDto> GenerateTokenPairAsync(User user, ...)
{
    var accessToken = await GenerateAccessTokenAsync(user, cancellationToken);
    var refreshToken = GenerateRefreshToken();
    return new TokenResponseDto
    {
        AccessToken = accessToken,
        RefreshToken = refreshToken
    };
}
```

**What it does:**  
Creates both tokens and returns them in a DTO.

---

#### GenerateAccessTokenAsync (private helper)

```csharp
private async Task<string> GenerateAccessTokenAsync(User user, ...)
{
    var roles = await _userManager.GetRolesAsync(user);
    var claims = new List<Claim>
    {
        new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
        new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
        new(ClaimTypes.NameIdentifier, user.Id.ToString()),
        new(ClaimTypes.Email, user.Email ?? string.Empty)
    };

    foreach (var role in roles)
    {
        claims.Add(new Claim(ClaimTypes.Role, role));
    }

    var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret));
    var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

    var token = new JwtSecurityToken(
        issuer: _jwtSettings.Issuer,
        audience: _jwtSettings.Audience,
        claims: claims,
        expires: DateTime.UtcNow.AddMinutes(_jwtSettings.ExpirationInMinutes),
        signingCredentials: credentials);

    return new JwtSecurityTokenHandler().WriteToken(token);
}
```

**What are claims?**  
Pieces of information inside the token (user id, email, roles). When the API receives the token, it reads these claims to know who the user is.

| Claim | Meaning |
|-------|---------|
| Sub | Subject = user ID |
| Jti | Unique token ID |
| NameIdentifier | User ID (used by ASP.NET) |
| Email | User's email |
| Role | User's role (Administrator, Merchant, Customer) |

**Flow:**
1. Get roles from DB via `UserManager`
2. Build a list of claims
3. Create a signing key from the secret
4. Create a JWT with issuer, audience, claims, expiry
5. Sign it and return it as a string

---

#### GenerateRefreshToken

```csharp
public string GenerateRefreshToken()
{
    var randomBytes = new byte[32];
    using var rng = RandomNumberGenerator.Create();
    rng.GetBytes(randomBytes);
    return Convert.ToBase64String(randomBytes);
}
```

**What it does:**  
Generates 32 random bytes and converts them to a Base64 string. This is a random, hard-to-guess token we store in the DB. When the access token expires, the client sends this to get a new access token.

---

#### GetPrincipalFromExpiredToken

```csharp
public ClaimsPrincipal? GetPrincipalFromExpiredToken(string token)
{
    var tokenValidationParameters = new TokenValidationParameters
    {
        ValidateAudience = true,
        ValidateIssuer = true,
        ValidateIssuerSigningKey = true,
        ValidIssuer = _jwtSettings.Issuer,
        ValidAudience = _jwtSettings.Audience,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSettings.Secret)),
        ValidateLifetime = false  // ← We allow EXPIRED tokens here!
    };

    var tokenHandler = new JwtSecurityTokenHandler();
    var principal = tokenHandler.ValidateToken(token, tokenValidationParameters, out var securityToken);
    // ... safety checks ...
    return principal;
}
```

**What it does:**  
Validates an **expired** access token (we turn off lifetime validation). Used when the client sends an expired access token + refresh token to get a new pair. We need to read the expired token to know which user it belongs to.

---

## 6. IAuthenticationService & AuthenticationService

### 6.1 IAuthenticationService

**File:** `Discounts.Application/Authentication/IAuthenticationService.cs`

```csharp
public interface IAuthenticationService
{
    Task<TokenResponseDto?> LoginAsync(LoginRequestDto dto, ...);
    Task LogoutAsync(...);
}
```

- `LoginAsync` returns `TokenResponseDto?` — `null` if login fails
- `LogoutAsync` — placeholder for now (could invalidate refresh tokens later)

---

### 6.2 AuthenticationService

**File:** `Discounts.Application/Authentication/AuthenticationService.cs`

#### Constructor

```csharp
private readonly UserManager<User> _userManager;
private readonly ITokenService _tokenService;
private readonly IRefreshTokenRepository _refreshTokenRepository;

public AuthenticationService(
    UserManager<User> userManager,
    ITokenService tokenService,
    IRefreshTokenRepository refreshTokenRepository)
{
    _userManager = userManager;
    _tokenService = tokenService;
    _refreshTokenRepository = refreshTokenRepository;
}
```

We need:
- `UserManager` — to find user and check password
- `TokenService` — to create tokens
- `RefreshTokenRepository` — to save refresh token in DB

---

#### LoginAsync — Step by Step

```csharp
public async Task<TokenResponseDto?> LoginAsync(LoginRequestDto dto, ...)
{
    // Step 1: Find user by email
    var user = await _userManager.FindByEmailAsync(dto.Email);
    if (user == null)
        return null;

    // Step 2: Check if user is blocked
    if (user.IsBlocked)
        return null;

    // Step 3: Check password
    var result = await _userManager.CheckPasswordAsync(user, dto.Password);
    if (!result)
        return null;

    // Step 4: Generate tokens
    var tokens = await _tokenService.GenerateTokenPairAsync(user, cancellationToken);

    // Step 5: Save refresh token to database
    var refreshToken = new RefreshToken
    {
        Id = Guid.NewGuid(),
        Token = tokens.RefreshToken,
        ExpiresOnUtc = DateTime.UtcNow.AddDays(7),
        UserId = user.Id
    };
    await _refreshTokenRepository.AddAsync(refreshToken, cancellationToken);
    await _refreshTokenRepository.SaveAsync(cancellationToken);

    // Step 6: Return tokens to caller
    return tokens;
}
```

**Flow:**
1. Find user by email → if not found, return `null`
2. If user is blocked → return `null`
3. Check password → if wrong, return `null`
4. Generate access + refresh tokens
5. Create a `RefreshToken` entity and save it in the DB
6. Return both tokens

---

#### LogoutAsync

```csharp
public Task LogoutAsync(...)
{
    return Task.CompletedTask;
}
```

Placeholder. Later we could remove/invalidate refresh tokens for the current user.

---

## 7. IRefreshTokenRepository & RefreshTokenRepository

### 7.1 IRefreshTokenRepository (Interface)

**File:** `Discounts.Domain/Contracts/IRefreshTokenRepository.cs`

```csharp
public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetValidTokenAsync(Guid userId, string token, ...);
    Task AddAsync(RefreshToken refreshToken, ...);
    void Remove(RefreshToken refreshToken);
    Task SaveAsync(...);
}
```

| Method | Purpose |
|--------|---------|
| GetValidTokenAsync | Find a refresh token that matches userId + token and is not expired |
| AddAsync | Add a new refresh token to the DB |
| Remove | Mark a refresh token for deletion |
| SaveAsync | Persist changes (SaveChanges) |

---

### 7.2 RefreshTokenRepository (Implementation)

**File:** `Discounts.Infrastructure/Repositories/RefreshTokenRepository.cs`

#### Constructor

```csharp
private readonly DiscountsDbContext _context;

public RefreshTokenRepository(DiscountsDbContext context)
{
    _context = context;
}
```

Uses the DbContext to work with the `RefreshTokens` table.

---

#### GetValidTokenAsync

```csharp
public async Task<RefreshToken?> GetValidTokenAsync(Guid userId, string token, ...)
{
    return await _context.RefreshTokens
        .FirstOrDefaultAsync(rt =>
            rt.UserId == userId &&
            rt.Token == token &&
            rt.ExpiresOnUtc > DateTime.UtcNow,
            cancellationToken);
}
```

Finds a refresh token where:
- UserId matches
- Token string matches
- It has not expired (`ExpiresOnUtc > now`)

---

#### AddAsync

```csharp
public async Task AddAsync(RefreshToken refreshToken, ...)
{
    await _context.RefreshTokens.AddAsync(refreshToken, cancellationToken);
}
```

Adds the entity to the DbSet. Does **not** save to DB yet.

---

#### Remove

```csharp
public void Remove(RefreshToken refreshToken)
{
    _context.RefreshTokens.Remove(refreshToken);
}
```

Marks the entity for deletion. Does **not** save to DB yet.

---

#### SaveAsync

```csharp
public async Task SaveAsync(...)
{
    await _context.SaveChangesAsync(cancellationToken);
}
```

Sends all pending changes (Add, Remove, etc.) to the database.

---

## 8. ICurrentUserContext & CurrentUserContext

### 8.1 ICurrentUserContext (Interface)

**File:** `Discounts.Domain/Contracts/ICurrentUserContext.cs`

```csharp
public interface ICurrentUserContext
{
    Guid? UserId { get; }
    string? UserRole { get; }
    bool IsInRole(string roleName);
}
```

**What it does:**  
Represents "who is making this request right now." Used in services and controllers to:
- Get the current user's ID
- Get their role
- Check if they have a specific role (e.g. `IsInRole("Administrator")`)

---

### 8.2 CurrentUserContext (Implementation)

**File:** `Discounts.Infrastructure/Services/CurrentUserContext.cs`

#### Constructor

```csharp
private readonly IHttpContextAccessor _httpContextAccessor;

public CurrentUserContext(IHttpContextAccessor httpContextAccessor)
{
    _httpContextAccessor = httpContextAccessor;
}
```

`IHttpContextAccessor` gives access to the current HTTP request. From there we can read the authenticated user (set by JWT middleware after validating the token).

---

#### UserId

```csharp
public Guid? UserId
{
    get
    {
        var value = _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(value, out var id) ? id : null;
    }
}
```

- Reads the `NameIdentifier` claim from the token (user ID)
- Parses it to `Guid`
- Returns `null` if not authenticated or parsing fails

---

#### UserRole

```csharp
public string? UserRole =>
    _httpContextAccessor.HttpContext?.User?.FindFirstValue(ClaimTypes.Role);
```

Reads the `Role` claim (e.g. "Administrator", "Merchant", "Customer").

---

#### IsInRole

```csharp
public bool IsInRole(string roleName) =>
    _httpContextAccessor.HttpContext?.User?.IsInRole(roleName) ?? false;
```

Returns `true` if the current user has the given role.

---

## 9. How It All Connects

```
Login Request
     │
     ▼
┌─────────────────────┐
│ AuthenticationService│
│  - FindByEmailAsync  │
│  - CheckPasswordAsync│
│  - TokenService      │
│  - RefreshTokenRepo   │
└──────────┬──────────┘
           │
           ├──────────────────► TokenService
           │                     - GenerateAccessToken
           │                     - GenerateRefreshToken
           │
           └──────────────────► RefreshTokenRepository
                                 - AddAsync
                                 - SaveAsync
```

**Later (when we add API):**
- Controller receives `LoginRequestDto`
- Calls `AuthenticationService.LoginAsync(dto)`
- Returns `TokenResponseDto` to the client

**On every authenticated request:**
- JWT middleware validates the token and fills `HttpContext.User`
- `CurrentUserContext` reads from `HttpContext.User` to expose `UserId`, `UserRole`, `IsInRole`
- Services and controllers use `ICurrentUserContext` to enforce authorization

---

## Quick Reference

| File | Purpose |
|------|---------|
| LoginRequestDto | Input: email + password |
| TokenResponseDto | Output: access + refresh tokens |
| JwtSettings | JWT config from appsettings |
| ITokenService / TokenService | Create and validate JWT tokens |
| IAuthenticationService / AuthenticationService | Login logic (check credentials, create tokens, save refresh token) |
| IRefreshTokenRepository / RefreshTokenRepository | Store and retrieve refresh tokens in DB |
| ICurrentUserContext / CurrentUserContext | Expose current user ID and role from the request |

---

*End of Part 3 conspect.*
