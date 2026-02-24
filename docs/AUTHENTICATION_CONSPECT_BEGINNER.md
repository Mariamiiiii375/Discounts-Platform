# Authentication Conspect — For Complete Beginners

This document explains **how authentication works** in the Discounts project. It assumes you have never seen code before. We will go step by step, with questions for you to think about before reading the answers.

---

## Part 0: The Very Basics

### What is code?

**Code** is a set of instructions we write for a computer. We write it in a **programming language** (here: C#). The computer reads these instructions and does what we tell it.

### What is a function?

A **function** is a named block of instructions that does one specific job.

Think of it like a recipe:
- **Name:** "MakeTea"
- **What it does:** Boils water, adds tea, returns a cup of tea

In code, a function has:
- A **name** (so we can call it)
- **Input** (what we give it, like email and password)
- **Output** (what it gives back, like tokens)

**Example (simplified):**
```
Function: Login
Input: email, password
Output: tokens (if correct) or nothing (if wrong)
```

### What is an API?

An **API** (Application Programming Interface) is like a waiter in a restaurant:
- The **client** (e.g. a website or app) is the customer
- The **API** is the waiter who takes orders and brings food
- The **server** (our Discounts.API) is the kitchen

The client sends a **request** (e.g. "I want to log in with this email and password").
The API sends back a **response** (e.g. "Here are your tokens" or "Wrong password").

---

## Part 1: What is Authentication?

### Question 1.1
**What does "authentication" mean?**

<details>
<summary>💡 Answer</summary>

**Authentication** means proving who you are. Like showing your ID at the airport.

In our app:
- **Login** = you prove you are you (with email + password)
- **After login** = the app knows who you are and lets you do things (e.g. see your discounts)

</details>

---

### Question 1.2
**Why can't we just ask for email and password every time?**

<details>
<summary>💡 Answer</summary>

Because that would be annoying and unsafe:
- Annoying: you'd type password 100 times a day
- Unsafe: password would travel over the network many times (more chances to be stolen)

So we use **tokens** instead:
- You log in **once** with email + password
- You get a **token** (like a temporary pass)
- For the next requests, you send the **token**, not the password
- The server checks the token and knows it's you

</details>

---

## Part 2: The Big Picture — What Happens When Someone Logs In?

Here is the flow in simple words:

```
1. User sends: email + password
2. Server checks: Is this correct?
3. If YES → Server creates tokens and sends them back
4. If NO  → Server says "Unauthorized" (401)
5. User stores tokens
6. For every new request, user sends the access token
7. Server reads the token and knows who the user is
```

---

### Question 2.1
**What are "access token" and "refresh token"?**

<details>
<summary>💡 Answer</summary>

- **Access token:** Short-lived (e.g. 30 minutes). You send it with every request. The server uses it to know who you are.
- **Refresh token:** Long-lived (e.g. 7 days). When the access token expires, you use the refresh token to get a **new** access token without logging in again.

Think of it like:
- **Access token** = day pass to a gym
- **Refresh token** = membership card to get a new day pass when the old one expires

*(Note: We have refresh tokens in our code, but we haven't built the "refresh" endpoint yet — that would let the client exchange an old refresh token for new tokens.)*

</details>

---

## Part 3: Step-by-Step — What We Built

We built authentication in **layers**. Each layer has a job.

---

### Step 1: The Database — Where Do Users Live?

**Question 3.1:** *Where do we store users (email, password, etc.)?*

<details>
<summary>💡 Answer</summary>

In a **database**. We use:
- **ASP.NET Core Identity** — a built-in system that stores users, passwords (hashed!), and roles
- **RefreshTokens table** — we store refresh tokens so we can check if they're valid

The database is like an Excel file: rows and columns. Each user is a row.

</details>

---

### Step 2: The Seeder — Creating the First Admin User

**Question 3.2:** *How does the admin user (admin@discounts.ge) get into the database?*

<details>
<summary>💡 Answer</summary>

We have a **Seeder** (`DiscountsSeeder.cs`). When the app starts, it runs and:
1. Creates 3 roles: Administrator, Merchant, Customer
2. If the admin user doesn't exist, creates it with email `admin@discounts.ge` and password `Admin123!`
3. Assigns the Administrator role to that user

So we don't have to add the admin manually — the app does it on first run.

</details>

--- 

### Step 3: The DTOs — What Data Do We Send and Receive?

**Question 3.3:** *What is a DTO?*

<details>
<summary>💡 Answer</summary>

**DTO** = Data Transfer Object. It's a simple "box" that holds data we send or receive.

- **LoginRequestDto:** What the client sends when logging in
  - `Email` (string)
  - `Password` (string)

- **TokenResponseDto:** What we send back after successful login
  - `AccessToken` (string)
  - `RefreshToken` (string)

We use DTOs so both sides agree on the shape of the data. Like a form: "Fill in email and password here."

</details>

---

### Step 4: The TokenService — Creating Tokens

**Question 3.4:** *Who creates the access token and refresh token?*

<details>
<summary>💡 Answer</summary>

The **TokenService** (`TokenService.cs`). It has functions like:

1. **GenerateTokenPairAsync** — creates both access and refresh tokens
2. **GenerateAccessTokenAsync** — creates the JWT (JSON Web Token)
3. **GenerateRefreshToken** — creates a random string for the refresh token

**What is a JWT?**  
A JWT is a string that contains information (user id, email, role) in a coded form. The server signs it with a secret key. When the client sends it back, the server can verify: "Yes, I created this, it's valid."

</details>

---

### Question 3.5
**What information is inside the access token?**

<details>
<summary>💡 Answer</summary>

The token contains **claims** (pieces of information):
- User ID (who is this?)
- Email
- Role (Administrator, Merchant, or Customer)
- Expiration time (when does it stop working?)

The server puts these inside the token when creating it. Later, when the client sends the token, the server reads it and knows who the user is — without looking up the database again.

</details>

---

### Step 5: The AuthenticationService — The Login Logic

**Question 3.6:** *What does the AuthenticationService do when someone tries to log in?*

<details>
<summary>💡 Answer</summary>

The **AuthenticationService** (`AuthenticationService.cs`) has a function `LoginAsync`. It does this, step by step:

1. **Find user by email** — `_userManager.FindByEmailAsync(dto.Email)`
   - If no user → return `null` (login fails)

2. **Check if user is blocked** — `if (user.IsBlocked) return null`

3. **Check password** — `_userManager.CheckPasswordAsync(user, dto.Password)`
   - If wrong → return `null`

4. **Create tokens** — `_tokenService.GenerateTokenPairAsync(user)`

5. **Save refresh token to database** — so we can validate it later

6. **Return tokens** to the caller

So: AuthenticationService = the "brain" that decides if login is OK and coordinates TokenService and the database.

</details>

---

### Step 6: The Controller — The API Endpoint

**Question 3.7:** *What is a Controller?*

<details>
<summary>💡 Answer</summary>

A **Controller** is the part that receives HTTP requests and sends responses. It's like the reception desk.

**AuthenticationController** has these endpoints:

| Method | URL | What it does |
|--------|-----|--------------|
| POST | `/api/Authentication/login` | Receives email+password, calls AuthenticationService, returns tokens or 401 |
| POST | `/api/Authentication/logout` | Logout (we'll improve this later) |
| GET | `/api/Authentication/me` | Returns current user's ID and role (needs token!) |

When someone sends `POST /api/Authentication/login` with `{ "email": "...", "password": "..." }`, the controller:
1. Receives the data
2. Calls `_authenticationService.LoginAsync(dto)`
3. If tokens → returns 200 OK with tokens
4. If null → returns 401 Unauthorized

</details>

---

### Step 7: CurrentUserContext — Who Is Logged In Right Now?

**Question 3.8:** *When we call GET /me, how does the server know who is making the request?*

<details>
<summary>💡 Answer</summary>

The client sends the **access token** in the `Authorization` header (e.g. `Authorization: Bearer eyJ...`).

The **CurrentUserContext** (`CurrentUserContext.cs`) reads the token from the current HTTP request and extracts:
- `UserId` — from the token's claims
- `UserRole` — from the token's claims

So when we call `/me`, the controller uses `_currentUserContext.UserId` and `_currentUserContext.UserRole` — it doesn't need to look up the database; the token already has that info.

</details>

---

### Step 8: Program.cs — Wiring Everything Together

**Question 3.9:** *How does the app know which class does what?*

<details>
<summary>💡 Answer</summary>

In **Program.cs** we **register** services. This is called **Dependency Injection (DI)**.

When the controller needs `IAuthenticationService`, the framework looks up: "Who implements that?" → `AuthenticationService`. It creates one and passes it to the controller.

We register:
- `ICurrentUserContext` → `CurrentUserContext`
- `IRefreshTokenRepository` → `RefreshTokenRepository`
- `ITokenService` → `TokenService`
- `IAuthenticationService` → `AuthenticationService`

We also configure:
- Database connection
- JWT settings (secret, issuer, audience)
- Authentication (JWT Bearer)
- Swagger (so we can test in the browser)

</details>

---

## Part 4: The Request Flow — From Click to Response

Let's trace one login request from start to finish.

**Question 4.1:** *When I click "Execute" on Swagger for login, what happens inside the server?*

<details>
<summary>💡 Answer</summary>

1. **HTTP request arrives**  
   `POST /api/Authentication/login` with body `{ "email": "admin@discounts.ge", "password": "Admin123!" }`

2. **Routing**  
   ASP.NET Core sees the URL and sends it to `AuthenticationController`.

3. **Controller**  
   The `Login` action runs. It receives the body as `LoginRequestDto`.

4. **AuthenticationService.LoginAsync**  
   - Finds user by email  
   - Checks password  
   - If OK: calls TokenService, saves refresh token, returns tokens  
   - If not OK: returns null  

5. **Controller**  
   - If tokens: `return Ok(tokens)` → 200, JSON with accessToken and refreshToken  
   - If null: `return Unauthorized(...)` → 401  

6. **Response**  
   The client (Swagger) receives the JSON and shows it to you.

</details>

---

## Part 5: How Do We Know It Works?

**Question 5.1:** *How can we test that authentication works?*

<details>
<summary>💡 Answer</summary>

1. **Login**  
   - Open Swagger: `http://localhost:5166/swagger`  
   - Find `POST /api/Authentication/login`  
   - Click "Try it out"  
   - Use: `{ "email": "admin@discounts.ge", "password": "Admin123!" }`  
   - Click "Execute"  
   - You should get 200 with `accessToken` and `refreshToken`

2. **Authorize**  
   - Click the "Authorize" button at the top  
   - Paste the `accessToken` (the long string starting with `eyJ`)  
   - Click "Authorize", then "Close"

3. **Call /me**  
   - Find `GET /api/Authentication/me`  
   - Click "Execute"  
   - You should get 200 with `{ "userId": "...", "role": "Administrator" }`

4. **Call /me without token**  
   - Click "Authorize" and "Logout" (to clear the token)  
   - Call `/me` again  
   - You should get 401 Unauthorized

If all of this works, authentication is set up correctly.

</details>

---

## Part 6: Summary — What We Built

| Piece | File(s) | Job |
|-------|---------|-----|
| **User & RefreshToken** | Domain entities | What we store in the database |
| **Seeder** | DiscountsSeeder.cs | Creates roles and admin user on startup |
| **DTOs** | LoginRequestDto, TokenResponseDto | Shape of data we send/receive |
| **TokenService** | TokenService.cs | Creates access + refresh tokens |
| **AuthenticationService** | AuthenticationService.cs | Login logic: check credentials, create tokens, save refresh token |
| **AuthenticationController** | AuthenticationController.cs | API endpoints: login, logout, me |
| **CurrentUserContext** | CurrentUserContext.cs | Reads current user from the token in the request |
| **Program.cs** | Program.cs | Registers services, configures JWT, runs seeder |

---

## Part 7: What We Haven't Done Yet

- **Refresh endpoint** — Exchange refresh token for new access token
- **Logout** — Invalidate refresh tokens in the database
- **MVC login** — The MVC app uses Cookie auth (different from API JWT); that's a separate flow

---

## Glossary

| Term | Meaning |
|------|---------|
| **API** | A way for programs to talk to each other over the network |
| **Token** | A string that proves you're logged in, without sending your password |
| **JWT** | JSON Web Token — a standard format for tokens |
| **Claim** | A piece of information inside a token (e.g. user id, role) |
| **DTO** | Data Transfer Object — a simple object for sending/receiving data |
| **Controller** | Handles HTTP requests and returns responses |
| **Service** | Contains business logic (e.g. login rules) |
| **Dependency Injection** | The framework creates and passes objects (services) to controllers automatically |

---

*End of conspect. If something is unclear, re-read the question, think about it, then check the answer. You can also look at the actual code files mentioned — even if you don't understand every line, you can see the structure.*
