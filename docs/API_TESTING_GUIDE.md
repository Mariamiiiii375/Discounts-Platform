# API Endpoint Testing Guide (Swagger)

Step-by-step guide to test all Discounts API endpoints using Swagger at `http://localhost:5166/swagger`.

---

## Prerequisites

1. **API running** – `dotnet run` in `Discounts.API`
2. **SQL Server** – Database accessible (test with `GET /test-db`)
3. **Admin credentials** – `admin@discounts.ge` / `Admin123!`

---

## Step 1: Authorize (Get JWT Token)

1. Open **Authentication** section.
2. **POST** `/api/Authentication/login`
3. Request body:
   ```json
   {
     "email": "admin@discounts.ge",
     "password": "Admin123!"
   }
   ```
4. Execute → Copy `accessToken` from the response.
5. Click **Authorize** (top right).
6. Enter: `Bearer <paste-your-token>`
7. Click **Authorize** → **Close**.

---

## Step 2: Test Database

- **GET** `/test-db`
- Expected: `200` with `{ "success": true, "message": "Connection successful!" }`

---

## Step 3: Authentication Endpoints

### GET /api/Authentication/me
- Expected: `200` with `{ "userId": "...", "role": "Administrator" }`

### POST /api/Authentication/logout
- Expected: `200` with `{ "message": "Logged out successfully." }`
- After logout, call **GET /me** again → should get `401`.
- Log in again before continuing.

---

## Step 4: Categories (Admin)

### GET /api/Categories
- No auth required.
- Expected: `200` with array (may be empty).

### POST /api/Categories
- Request body:
  ```json
  {
    "name": "Food & Dining",
    "description": "Restaurants and cafes"
  }
  ```
- Expected: `201` with `{ "id": "<guid>" }`
- Copy the `id` for later (e.g. `categoryId`).

### GET /api/Categories/{id}
- Use the category ID from above.
- Expected: `200` with category object.

### PUT /api/Categories/{id}
- Request body:
  ```json
  {
    "name": "Food & Beverages",
    "description": "Updated description"
  }
  ```
- Expected: `204` No Content.

### DELETE /api/Categories/{id}
- Use a category ID you don’t need anymore.
- Expected: `204` No Content.
- Avoid deleting categories used by discounts.

---

## Step 5: GlobalSettings (Admin)

### GET /api/settings
- Expected: `200` with settings, or `404` if none exist yet.

If `404`:
- GlobalSettings must exist in the database before GET/PUT work.
- Add a row via SQL or extend the seeder, then retry.

### PUT /api/settings
- Use the `id` from GET response.
- Request body:
  ```json
  {
    "id": "<settings-id-from-get>",
    "reservationDurationMinutes": 30,
    "merchantEditLimitHours": 24
  }
  ```
- Expected: `204` No Content.

---

## Step 6: Discounts (Public + Admin)

### GET /api/Discounts
- No auth required.
- Expected: `200` with array of approved discounts (may be empty).

### GET /api/Discounts/pending (Admin)
- Expected: `200` with array of pending discounts.

### GET /api/Discounts/{id}
- Use any discount ID from GET /api/Discounts.
- Expected: `200` with discount details, or `404` if not found.

---

## Step 7: Discounts – Merchant & Admin (Requires Merchant User)

These need a **Merchant** user with a linked Merchant profile:

- **POST** `/api/Discounts` – create discount
- **PUT** `/api/Discounts/{id}` – update discount
- **GET** `/api/Discounts/my` – merchant’s discounts
- **GET** `/api/Merchant/dashboard`
- **GET** `/api/Merchant/sales-history`

The API has no registration endpoint. To test these:

1. Create a Merchant user and Merchant record (e.g. via MVC or SQL).
2. Log in as that user and get a new JWT.
3. Use that token in **Authorize**.

---

## Step 8: Discount Moderation (Admin)

Use the admin token.

### GET /api/Discounts/pending
- Expected: `200` with pending discounts.

### PUT /api/Discounts/{id}/approve
- Use a pending discount ID.
- Expected: `204` No Content.

### PUT /api/Discounts/{id}/reject
- Use a pending discount ID.
- Request body:
  ```json
  {
    "rejectionReason": "Does not meet guidelines"
  }
  ```
- Expected: `204` No Content.

---

## Step 9: Reservations (Customer)

Requires a **Customer** user.

- **POST** `/api/Reservations` – body: `{ "discountId": "<guid>" }`
- **GET** `/api/Reservations/my`
- **DELETE** `/api/Reservations/{id}`

---

## Step 10: Purchases (Customer)

Requires a **Customer** user.

- **POST** `/api/Purchases` – body: `{ "discountId": "<guid>" }`
- **GET** `/api/Purchases/my-coupons`

---

## Quick Reference – Request Bodies

| Endpoint | Method | Body |
|----------|--------|------|
| Login | POST | `{ "email": "...", "password": "..." }` |
| Create Category | POST | `{ "name": "...", "description": "..." }` |
| Update Category | PUT | `{ "name": "...", "description": "..." }` |
| Update Settings | PUT | `{ "id": "...", "reservationDurationMinutes": 30, "merchantEditLimitHours": 24 }` |
| Create Discount | POST | See below |
| Reject Discount | PUT | `{ "rejectionReason": "..." }` |
| Create Reservation | POST | `{ "discountId": "<guid>" }` |
| Create Purchase | POST | `{ "discountId": "<guid>" }` |

### CreateDiscountDto
```json
{
  "title": "50% Off Pizza",
  "description": "Half price on all pizzas",
  "categoryId": "<category-guid>",
  "imageUrl": null,
  "originalPrice": 20.00,
  "discountedPrice": 10.00,
  "numberOfCoupons": 50,
  "terms": "Valid Mon–Fri",
  "validUntil": "2026-12-31T23:59:59Z"
}
```

---

## Role Summary

| Role | Endpoints |
|------|-----------|
| **Anonymous** | GET Categories, GET Discounts, GET Discount by id, POST login |
| **Administrator** | Categories CRUD, Settings GET/PUT, Discounts pending/approve/reject |
| **Merchant** | POST/PUT Discounts, GET my discounts, Merchant dashboard, sales-history |
| **Customer** | Reservations, Purchases, my-coupons |
