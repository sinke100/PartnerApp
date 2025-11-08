# PartnerApp 🧾  
**Insurance Partner Management Web Application**  
ASP.NET Core MVC + Dapper + SQL Server (LocalDB)

---

## 📋 Overview

PartnerApp is a lightweight web application that allows an insurance company to manage its partners and their insurance policies.  
It supports viewing all partners, adding new partners, and assigning insurance policies to each partner.

The system validates and enforces data integrity both on the client side and server side — including database-level rules for unique, required, and format-constrained fields.

---

## 🧰 Tech Stack

| Layer | Technology |
|-------|-------------|
| Backend | ASP.NET Core 8 MVC |
| ORM | Dapper Micro ORM |
| Database | SQL Server LocalDB |
| Frontend | Bootstrap 4, jQuery, AJAX |
| Validation | ASP.NET Data Annotations + DB CHECK constraints |
| Styling | Bootstrap with custom CSS |

---

## 🚀 Features

### Partner Management
- List all partners with real-time policy summary.
- Add new partners via validated form.
- Each partner has:
  - Full name (First + Last)
  - Address
  - PartnerNumber (20 digits, unique)
  - OIB (Croatian personal ID, validated)
  - PartnerType (1 = Personal, 2 = Legal)
  - CreateByUser (email, validated + unique)
  - IsForeign (boolean)
  - ExternalCode (optional, 10–20 alphanumeric, unique when present)
  - Gender (M/F/N)
  - CreatedAtUtc (auto UTC timestamp)

### Policy Management
- Add insurance policies directly from partner modal.
- Policy has:
  - PolicyNumber (10–15 alphanumeric)
  - Amount (decimal, ≥ 0)
- Partner is marked with a `*` if:
  - Has **more than 5 policies**, or
  - Has **total policy amount ≥ 5000 kn**.
- Policy updates happen in **real time** (AJAX).

### Validation & Safety
- Client-side (jQuery + unobtrusive) validation for all inputs.
- Server-side DataAnnotation validation and model binding.
- Database constraints guarantee correctness:
  - CHECK: OIB validity (`dbo.IsOibValid()` function)
  - CHECK: Email format
  - UNIQUE: PartnerNumber, CreateByUser
  - UNIQUE INDEX: ExternalCode (filtered for non-null)
- Anti-forgery token protection for all POSTs.
- Dapper parameterized queries only — no raw string concatenation.

### Quality of Life
- Newly added partner flashes (animation) and highlights on list.
- Partner highlight persists between reloads using cookies.
- Policy form transitions in/out smoothly with CSS animations.
- Amount formatting consistent (`.` decimal, invariant culture).
- OIB validation matches official algorithm.

---

## ⚙️ Setup Instructions

### 1️⃣ Database Setup

1. Open **SQL Server Object Explorer** in Visual Studio.
2. Connect to `(localdb)\MSSQLLocalDB`.
3. Run `sql/001_init.sql` → creates tables and functions.
4. (Optional) Run `sql/010_seed.sql` → adds sample data.

### 2️⃣ Run Application

- make sure you have dotnet v8.0
```
dotnet run --launch-profile "https"
```
### 3️⃣ Health Check (optional)
```
https://localhost:7196/health/db
```
## 🧮 SQL Components Summary
- Tables

	- dbo.Partners

	- dbo.Policies

- View

	- dbo.vPartnerPolicyStats

- Function

	- dbo.IsOibValid(@oib CHAR(11))

- Constraints

| Name | Type | Description |
|---|---|---|
| CK_Partners_Email_Basic |	CHECK | ensures basic email format |
| CK_Partners_OibValid | CHECK | validates OIB using function |
| UX_Partners_PartnerNumber	| UNIQUE | enforces unique partner number |
| UX_Partners_CreateByUser	| UNIQUE | enforces unique email |
| UQ_Partners_ExternalCode	| UNIQUE INDEX | optional, unique when present |


## 🧑‍💻 Developer Notes

- InvariantCulture used for numeric output → decimal dot . displayed everywhere.

- Comma-to-dot normalization added in JavaScript for Amount field.

- Frontend uses jQuery AJAX with anti-forgery token serialization.

- Dapper repositories ensure fully parameterized SQL calls.

- All POSTs have [ValidateAntiForgeryToken].