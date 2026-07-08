# Magazin Piese Auto 🔧

**A full-stack e-commerce web application for car parts, built with ASP.NET Core 8 MVC and Entity Framework Core.**

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![ASP.NET Core](https://img.shields.io/badge/ASP.NET%20Core-MVC-512BD4)
![EF Core](https://img.shields.io/badge/Entity%20Framework%20Core-8.0-68217A)
![SQL Server](https://img.shields.io/badge/SQL%20Server-LocalDB-CC2927)
![Bootstrap](https://img.shields.io/badge/Bootstrap-5.3-7952B3?logo=bootstrap&logoColor=white)
![License](https://img.shields.io/badge/License-MIT-green)

Customers browse a product catalog with filtering and sorting, manage a shopping cart, and place orders with delivery details. Administrators manage products, categories and order statuses from a role-protected panel. Started as a university project for the Web Application Programming course and later refined (security hardening, stock management, per-user orders). The UI is in Romanian.

---

## Screenshots

| Home | Catalog |
|:---:|:---:|
| ![Home page](docs/screenshots/home.png) | ![Catalog with filtering](docs/screenshots/catalog.png) |

| Product page |
|:---:|
| ![Product details](docs/screenshots/product.png) |

## Features

**Shop**
- Product catalog with category filtering and price sorting
- Product detail pages with live stock display
- Session-based shopping cart — quantities are capped server-side at available stock
- Checkout with validated delivery form; orders and order lines are persisted and stock is decremented atomically per order

**Accounts**
- Registration, login and profile management with ASP.NET Core Identity
- Role-based authorization: `Client` (assigned automatically) and `Admin`
- Profile picture upload with file-type and size validation
- Per-user order history with live order status

**Admin panel**
- Product CRUD with image upload (whitelisted extensions, 5 MB limit, server-generated file names)
- Category CRUD
- Order overview across all users, with status management (În procesare → Expediată → Livrată / Anulată)

**Security**
- Anti-forgery tokens on every state-changing request
- Server-side + unobtrusive client-side validation on all forms
- Parameterized data access through EF Core only (no raw SQL)

## Architecture

```mermaid
flowchart LR
    B["Browser<br/>(Razor + Bootstrap 5)"] --> C[Controllers]
    C --> S["Services<br/>(business logic, interfaces)"]
    S --> R["Generic Repository&lt;T&gt;"]
    R --> EF["EF Core 8<br/>DbContext"]
    EF --> DB[("SQL Server<br/>LocalDB")]
```

- **Controllers** stay thin and depend only on service interfaces, wired through built-in dependency injection.
- **Services** hold the business logic (stock checks, order creation, image storage, account flows).
- A **generic repository** wraps the `DbContext`, keeping EF Core out of the upper layers.
- **Code-first migrations** define the schema and are applied automatically at startup — clone and run, no manual database setup.

### Database schema

```mermaid
erDiagram
    CATEGORIE ||--o{ PRODUS : "are"
    FURNIZOR ||--o{ PRODUS : "furnizeaza"
    PRODUS ||--o{ DETALII_COMANDA : "este inclus in"
    COMANDA ||--|{ DETALII_COMANDA : "contine"
    USER ||--o{ COMANDA : "plaseaza"
    PRODUS ||--o{ RECENZIE : "primeste"

    PRODUS {
        int Id PK
        string Nume
        decimal Pret
        int Stoc
        string ImaginePath
    }
    COMANDA {
        int Id PK
        datetime DataComanda
        decimal Total
        string Status
        string NumeClient
        string AdresaLivrare
        string MetodaPlata
    }
    DETALII_COMANDA {
        int Id PK
        int Cantitate
        decimal PretUnitar
    }
    USER {
        string Id PK
        string Email
        string NumeComplet
        string ProfilPicturePath
    }
```

Plus the standard ASP.NET Core Identity tables for roles, claims and logins.

## Getting started

**Prerequisites:** [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) and SQL Server LocalDB (included with Visual Studio 2022).

```bash
git clone https://github.com/<your-username>/magazin-piese-auto.git
cd magazin-piese-auto/MagazinAutoWeb
dotnet run --launch-profile http
```

Open **http://localhost:5063** — the `MagazinAutoDB` database is created and migrated automatically on first start. Alternatively, open `MagazinAutoWeb.sln` in Visual Studio 2022 and press F5.

### Becoming an admin

1. Register a normal account in the app.
2. Set its email in `MagazinAutoWeb/appsettings.json`:

   ```json
   "AdminSettings": { "Email": "your-email@example.com" }
   ```

3. Restart the app — that account now has the **Admin** role and sees the admin panel in the navbar menu.

## Project structure

```
MagazinAutoWeb/
├── Controllers/     Home, Catalog, Cart, Checkout, Order, Account, Produs (admin), Category (admin)
├── Models/          EF Core entities: Produs, Categorie, Furnizor, Comanda, DetaliiComanda, Recenzie
├── ViewModels/      Form models: CartItem, Login, Register, Profile, Checkout
├── Services/        Business logic behind interfaces (products, orders, account, image storage)
├── Repositories/    Generic Repository<T> over the DbContext
├── Data/            MagazinAutoContext : IdentityDbContext<ApplicationUser>
├── Migrations/      EF Core code-first migrations
├── Views/           Razor views (Bootstrap 5, Animate.css)
└── wwwroot/         Static assets (custom CSS, product images)
```

## Roadmap

Ideas for future iterations:

- [ ] Product reviews UI (the `Recenzii` table already exists)
- [ ] Catalog pagination and text search
- [ ] Supplier management pages for admins
- [ ] Transactional checkout (single `SaveChanges` / explicit transaction around order + stock)
- [ ] Order confirmation emails
- [ ] Unit and integration tests

## License

Released under the [MIT License](LICENSE).
