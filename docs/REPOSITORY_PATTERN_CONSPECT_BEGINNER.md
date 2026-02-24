# Repository Pattern Conspect — For Complete Beginners

This document explains **what the Repository Pattern is** and **what we built** in the Discounts project. Written for someone who has never seen code before. Each section has questions for you to think about first, then answers.

---

## Part 0: What Problem Does the Repository Solve?

### Question 0.1
**Where does our app store data (users, discounts, categories)?**

<details>
<summary>💡 Answer</summary>

In a **database**. A database is like a big Excel file with many tables. Each table has rows (records) and columns (fields).

Examples:
- **Users** table: Id, Email, PasswordHash, etc.
- **Discounts** table: Id, Title, Description, Price, etc.
- **Categories** table: Id, Name, etc.

</details>

---

### Question 0.2
**How does our C# code talk to the database?**

<details>
<summary>💡 Answer</summary>

We use **Entity Framework Core (EF Core)**. It's a library that:
- Connects to the database
- Lets us write C# code like `context.Discounts.Add(discount)` instead of raw SQL
- Translates our C# into SQL behind the scenes

So: **C# code** → **EF Core** → **Database**

</details>

---

### Question 0.3
**What if we put database code everywhere (in controllers, services)?**

<details>
<summary>💡 Answer</summary>

**Problems:**
1. **Messy** — Controllers would be full of `context.Discounts.Where(...)` instead of business logic
2. **Hard to change** — If we switch from SQL Server to PostgreSQL, we'd have to change code in 100 places
3. **Hard to test** — We can't easily "fake" the database in tests

**Solution:** Put all database access in one place — the **Repository**.

</details>

---

## Part 1: What is the Repository Pattern?

### Question 1.1
**What is a Repository?**

<details>
<summary>💡 Answer</summary>

A **Repository** is a class that acts like a **middleman** between your app and the database.

Think of it like a **warehouse manager**:
- You (the controller/service) say: "Give me discount with ID 123"
- The manager (repository) goes to the warehouse (database), gets it, and brings it back
- You never go into the warehouse yourself

**In code:**
- The controller calls: `await _discountRepository.GetByIdAsync(id)`
- The repository runs the database query and returns the result
- The controller doesn't know (or care) how the data was fetched

</details>

---

### Question 1.2
**What is an Interface? Why do we use `IDiscountRepository` instead of just `DiscountRepository`?**

<details>
<summary>💡 Answer</summary>

An **interface** is a **contract** — a list of what a class must do, without saying *how*.

**Example:**
```
IDiscountRepository says: "Whoever implements me MUST have:
- GetByIdAsync(id)
- AddAsync(discount)
- Update(discount)
- Remove(discount)
..."
```

**Why use it?**
1. **Flexibility** — We can swap `DiscountRepository` for `FakeDiscountRepository` in tests
2. **Clean architecture** — The Domain layer defines *what* we need; Infrastructure provides *how*
3. **Dependency Inversion** — High-level code depends on the interface (abstraction), not the concrete class

**Rule:** Domain has `IDiscountRepository` (the contract). Infrastructure has `DiscountRepository` (the real implementation).

</details>

---

## Part 2: What We Built — The Interfaces (Contracts)

We created **6 repository interfaces** in `Discounts.Domain/Contracts/`:

---

### IDiscountRepository

**Question 2.1:** *What can we do with discounts in the database?*

<details>
<summary>💡 Answer</summary>

| Method | What it does |
|--------|--------------|
| `GetByIdAsync(id)` | Get one discount by its ID |
| `GetByIdWithDetailsAsync(id)` | Get discount + its Category and Merchant (for the details page) |
| `GetPendingAsync()` | Get all discounts waiting for admin approval |
| `GetApprovedAsync()` | Get all approved discounts that are still valid (for customers to browse) |
| `GetByMerchantIdAsync(merchantId)` | Get all discounts of one merchant (for merchant dashboard) |
| `GetExpiredAsync()` | Get approved discounts whose `ValidUntil` has passed (for the Worker to mark as expired) |
| `AddAsync(discount)` | Add a new discount |
| `Update(discount)` | Mark a discount as changed (will be saved when we call Save) |
| `Remove(discount)` | Mark a discount for deletion |

</details>

---

### ICategoryRepository

**Question 2.2:** *What can we do with categories?*

<details>
<summary>💡 Answer</summary>

| Method | What it does |
|--------|--------------|
| `GetByIdAsync(id)` | Get one category by ID |
| `GetAllAsync()` | Get all categories (for dropdowns, admin list) |
| `AddAsync(category)` | Add a new category |
| `Update(category)` | Update a category |
| `Remove(category)` | Delete a category |

</details>

---

### IMerchantRepository

**Question 2.3:** *What can we do with merchants?*

<details>
<summary>💡 Answer</summary>

| Method | What it does |
|--------|--------------|
| `GetByIdAsync(id)` | Get one merchant by ID |
| `GetByUserIdAsync(userId)` | Get the merchant linked to a user (each merchant has one User) |
| `GetAllAsync()` | Get all merchants (for admin user management) |
| `AddAsync(merchant)` | Add a new merchant |
| `Update(merchant)` | Update a merchant |
| `Remove(merchant)` | Delete a merchant |

</details>

---

### IReservationRepository

**Question 2.4:** *What can we do with reservations?*

<details>
<summary>💡 Answer</summary>

| Method | What it does |
|--------|--------------|
| `GetByIdAsync(id)` | Get one reservation |
| `GetByUserIdAsync(userId)` | Get all reservations of a customer (for "My Reservations") |
| `GetExpiredAsync()` | Get reservations that expired (for the Worker to cancel them) |
| `AddAsync(reservation)` | Add a new reservation |
| `Remove(reservation)` | Remove a reservation (e.g. when it expires) |

</details>

---

### IPurchaseRepository

**Question 2.5:** *What can we do with purchases?*

<details>
<summary>💡 Answer</summary>

| Method | What it does |
|--------|--------------|
| `GetByIdAsync(id)` | Get one purchase |
| `GetByUserIdAsync(userId)` | Get all purchases of a customer (for "My Coupons") |
| `GetByDiscountIdAsync(discountId)` | Get all purchases of a discount (for merchant "Sales History") |
| `AddAsync(purchase)` | Add a new purchase |

*Note: We don't have Update/Remove for purchases — once you buy, it's final. Status changes (active/used/expired) might be done via Update on the entity later.*

</details>

---

### IGlobalSettingsRepository

**Question 2.6:** *What can we do with global settings?*

<details>
<summary>💡 Answer</summary>

| Method | What it does |
|--------|--------------|
| `GetAsync()` | Get the single global settings row (reservation duration, edit limit) |
| `GetByIdAsync(id)` | Get by ID (if we have multiple in future) |
| `AddAsync(settings)` | Add (first time setup) |
| `Update(settings)` | Update (admin changes reservation duration, etc.) |

</details>

---

## Part 3: What is UnitOfWork?

### Question 3.1
**Why do we need UnitOfWork? Can't we just use the repositories?**

<details>
<summary>💡 Answer</summary>

**Problem:** When we do multiple operations (add discount + update merchant + add reservation), we want them to **succeed or fail together** — like a single transaction.

**Example:** Customer reserves a coupon. We must:
1. Add a Reservation
2. Decrease the discount's NumberOfCoupons

If step 1 works but step 2 fails, we'd have a reservation without reducing coupons — **inconsistent data**.

**Solution:** **Unit of Work** — we do all operations, then call `SaveChangesAsync()` **once** at the end. Either everything is saved, or nothing is.

</details>

---

### Question 3.2
**What does IUnitOfWork contain?**

<details>
<summary>💡 Answer</summary>

```csharp
public interface IUnitOfWork
{
    IDiscountRepository Discounts { get; }
    ICategoryRepository Categories { get; }
    IMerchantRepository Merchants { get; }
    IReservationRepository Reservations { get; }
    IPurchaseRepository Purchases { get; }
    IGlobalSettingsRepository GlobalSettings { get; }
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
```

So: **UnitOfWork** = a box that holds all repositories + one `SaveChangesAsync` to save everything at once.

**Usage:**
```csharp
_unitOfWork.Discounts.AddAsync(newDiscount);
_unitOfWork.Reservations.AddAsync(newReservation);
await _unitOfWork.SaveChangesAsync();  // Both saved in one transaction
```

</details>

---

## Part 4: The Implementations — How Do Repositories Work?

Each repository **implements** its interface. That means: it has all the methods the interface requires, and it uses **EF Core** to talk to the database.

---

### Question 4.1
**What does `_context.Discounts` mean?**

<details>
<summary>💡 Answer</summary>

`_context` is the **DbContext** — our connection to the database.  
`_context.Discounts` is the **DbSet** — the table of discounts.

So:
- `_context.Discounts.FindAsync(id)` → "Find a row in the Discounts table with this ID"
- `_context.Discounts.AddAsync(discount)` → "Add this row to the Discounts table"
- `_context.Discounts.Where(...)` → "Filter rows by a condition"

</details>

---

### Question 4.2
**What does `Include(d => d.Category)` do?**

<details>
<summary>💡 Answer</summary>

**Include** = "Also load the related data."

A Discount has a `CategoryId` and a `Category`. By default, EF Core only loads the Discount. The `Category` property would be null.

With `Include(d => d.Category)`, we say: "When you load the Discount, also run a query to load its Category." So we get the full object with `discount.Category.Name` etc.

**Use case:** On the discount details page, we need the category name. So we use `GetByIdWithDetailsAsync` which includes Category and Merchant.

</details>

---

### Question 4.3
**Why do Add/Update/Remove not save immediately?**

<details>
<summary>💡 Answer</summary>

EF Core uses **change tracking**. When we call:
- `AddAsync` → EF Core marks the entity as "to be inserted"
- `Update` → EF Core marks it as "modified"
- `Remove` → EF Core marks it as "to be deleted"

Nothing is sent to the database until we call **`SaveChangesAsync()`**.

This lets us:
1. Do many operations
2. Call SaveChangesAsync once
3. All changes go in one transaction (all or nothing)

</details>

---

## Part 5: Registration — How Does the App Know About Repositories?

### Question 5.1
**Where do we register the repositories?**

<details>
<summary>💡 Answer</summary>

In **Shared/Extensions/RepositoryExtensions.cs**:

```csharp
services.AddScoped<IDiscountRepository, DiscountRepository>();
services.AddScoped<ICategoryRepository, CategoryRepository>();
// ... etc
services.AddScoped<IUnitOfWork, UnitOfWork>();
```

And in **Program.cs** (both API and MVC):
```csharp
builder.Services.AddRepositories();
```

**AddScoped** means: "For each HTTP request, create one instance. When the request ends, dispose it."

So: one request = one DbContext = one set of repositories. They all share the same database connection.

</details>

---

## Part 6: How to Use Repositories in Your Code

### Example 1: Get approved discounts (for customer browse)

```csharp
public class SomeService
{
    private readonly IDiscountRepository _discountRepository;

    public SomeService(IDiscountRepository discountRepository)
    {
        _discountRepository = discountRepository;
    }

    public async Task<IReadOnlyList<Discount>> GetApprovedDiscountsAsync(CancellationToken ct)
    {
        return await _discountRepository.GetApprovedAsync(ct);
    }
}
```

---

### Example 2: Add discount and save (using UnitOfWork)

```csharp
public class DiscountService
{
    private readonly IUnitOfWork _unitOfWork;

    public DiscountService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task AddDiscountAsync(Discount discount, CancellationToken ct)
    {
        await _unitOfWork.Discounts.AddAsync(discount, ct);
        await _unitOfWork.SaveChangesAsync(ct);
    }
}
```

---

### Example 3: Multiple operations in one transaction

```csharp
// Reserve a coupon: add reservation + decrease discount coupons
await _unitOfWork.Reservations.AddAsync(reservation, ct);
var discount = await _unitOfWork.Discounts.GetByIdAsync(discountId, ct);
discount.NumberOfCoupons--;
_unitOfWork.Discounts.Update(discount);
await _unitOfWork.SaveChangesAsync(ct);
```

---

## Part 7: Summary Table

| File | Location | Purpose |
|------|----------|---------|
| IDiscountRepository | Domain/Contracts | Contract for discount data access |
| ICategoryRepository | Domain/Contracts | Contract for category data access |
| IMerchantRepository | Domain/Contracts | Contract for merchant data access |
| IReservationRepository | Domain/Contracts | Contract for reservation data access |
| IPurchaseRepository | Domain/Contracts | Contract for purchase data access |
| IGlobalSettingsRepository | Domain/Contracts | Contract for global settings data access |
| IUnitOfWork | Domain/Contracts | Contract for transaction + all repos |
| DiscountRepository | Infrastructure/Repositories | Real implementation for discounts |
| CategoryRepository | Infrastructure/Repositories | Real implementation for categories |
| MerchantRepository | Infrastructure/Repositories | Real implementation for merchants |
| ReservationRepository | Infrastructure/Repositories | Real implementation for reservations |
| PurchaseRepository | Infrastructure/Repositories | Real implementation for purchases |
| GlobalSettingsRepository | Infrastructure/Repositories | Real implementation for settings |
| UnitOfWork | Infrastructure/Repositories | Holds all repos + SaveChangesAsync |
| RepositoryExtensions | Shared/Extensions | Registers all in DI |

---

## Glossary

| Term | Meaning |
|------|---------|
| **Repository** | A class that handles all database access for one entity type |
| **Interface** | A contract: list of methods a class must implement |
| **DbContext** | EF Core object that represents the database connection |
| **DbSet** | A "table" in C# — e.g. `context.Discounts` |
| **Include** | Load related data (e.g. Discount + its Category) |
| **Unit of Work** | Groups multiple repository operations and saves them in one transaction |
| **Dependency Injection (DI)** | The framework creates and injects objects (repositories) into your classes |
| **AddScoped** | Create one instance per HTTP request |

---

*End of conspect. Re-read the questions, think, then check the answers. Look at the actual code files to see the structure.*
