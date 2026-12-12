<a id="top"></a>

<div align="center">

# 📚 KetabKhone — .NET Bookstore

### A Multi-Vendor Bookstore Backend Built with ASP.NET Core 10

<p>
  <a href="README.fa.md">فارسی</a> · <strong>English</strong>
</p>

<p>
  <a href="https://github.com/matinamking1/dotnet-bookstore/stargazers"><img src="https://img.shields.io/github/stars/matinamking1/dotnet-bookstore?style=for-the-badge&logo=github&color=yellow" alt="GitHub stars"></a>
  <a href="https://github.com/matinamking1/dotnet-bookstore/network/members"><img src="https://img.shields.io/github/forks/matinamking1/dotnet-bookstore?style=for-the-badge&logo=git&color=blue" alt="GitHub forks"></a>
  <a href="https://github.com/matinamking1/dotnet-bookstore/issues"><img src="https://img.shields.io/github/issues/matinamking1/dotnet-bookstore?style=for-the-badge&logo=github" alt="GitHub issues"></a>
  <img src="https://img.shields.io/badge/.NET-10.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white" alt=".NET 10">
  <img src="https://img.shields.io/badge/Architecture-Modular%20Monolith-0A7EA4?style=for-the-badge" alt="Modular Monolith">
  <img src="https://img.shields.io/badge/Design-DDD%20%7C%20CQRS-6741D9?style=for-the-badge" alt="DDD and CQRS">
</p>

**KetabKhone** is a backend implementation of a multi-vendor bookstore where multiple sellers can offer new and used books through independent listings.

The project explores practical backend engineering with **Domain-Driven Design**, **CQRS**, **Clean Architecture principles**, and a **Modular Monolith** architecture.

> 🚧 **Project status:** Actively developed. Some integrations and production-readiness tasks are not implemented yet. See [Current limitations](#current-limitations) before using it in a real environment.

</div>

---

## 📖 Table of Contents

- [Overview](#overview)
- [Key Features](#features)
- [Domain Model](#domain-model)
- [Architecture](#architecture)
- [Repository Structure](#repository-structure)
- [Technology Stack](#technology-stack)
- [Getting Started](#getting-started)
- [Running Tests](#running-tests)
- [API Overview](#api-overview)
- [Documentation](#documentation)
- [Current Limitations](#current-limitations)
- [Roadmap](#roadmap)
- [Contributing](#contributing)
- [License](#license)

<a id="overview"></a>
## 🔎 Overview

KetabKhone is designed around the business needs of a multi-vendor bookstore rather than treating every book as a simple product record.

A book represents the intellectual work. A **BookEdition** represents a particular publication or translation. A **Listing** represents a seller's offer for that edition, including its price, condition, and available stock.

This separation makes it possible for multiple sellers to offer the same edition while maintaining independent prices, conditions, and inventory.

**Architectural note:** this repository uses a Modular Monolith. Business areas are separated into modules and projects, but they are not independently deployed microservices.

<a id="features"></a>
## ✨ Key Features

The following capabilities are represented in the current codebase. Integration-dependent features and known gaps are listed separately below.

| Area | Capabilities |
|---|---|
| 📚 Catalog | Books, authors, editions, categories, book images, specifications, and reviews |
| 🏪 Marketplace | Sellers, seller listings, listing conditions, pricing, discounts, and stock reservations |
| 🛒 Sales | Shopping cart, checkout, order snapshots, seller-specific shipments, and order lifecycle |
| 👤 Customers | User profiles, addresses, wishlists, and wallet accounts |
| 🔐 Identity & Access | Registration, JWT access tokens, refresh-token rotation, session revocation, roles, and permissions |
| 🧩 Content | Banners and sliders |
| 🗺️ Geography | States, cities, and address-related data |
| 🧪 Testing | Domain, application, infrastructure, query, and presentation/facade test projects |

<a id="domain-model"></a>
## 🧠 Domain Model

The catalog distinguishes the book itself from a specific edition and from the seller's offer.

```mermaid
classDiagram
    class Book {
      +Title
      +Description
      +Images
      +Specifications
    }
    class Author {
      +Name
      +Slug
      +Biography
    }
    class BookEdition {
      +Publisher
      +Translator
      +ISBN
      +Language
      +Format
    }
    class Seller {
      +Status
    }
    class Listing {
      +Price
      +Discount
      +Condition
      +AvailableStock
    }
    class StockReservation {
      +Quantity
      +ExpiresAt
    }
    class Order {
      +Status
    }
    class OrderItem {
      +PurchaseSnapshot
      +Quantity
      +UnitPrice
    }
    class OrderShipment {
      +SellerId
      +Status
    }

    Book "many" --> "many" Author : BookAuthors
    Book "1" --> "many" BookEdition
    BookEdition "1" --> "many" Listing
    Seller "1" --> "many" Listing
    Listing "1" --> "many" StockReservation
    Order "1" --> "many" OrderItem
    Order "1" --> "many" OrderShipment
```

A few important domain decisions:

- Price and stock belong to a `Listing`, not to `Book` or `BookEdition`.
- Different sellers can offer the same edition independently.
- Used-book listings carry a condition and require a real listing image.
- Order items keep purchase-time snapshots so historical orders do not depend on later catalog edits.
- Checkout validates the listing and seller again, then reserves stock as part of the order workflow.

For the detailed business rules, see [`docs/DOMAIN.md`](docs/DOMAIN.md).

<a id="architecture"></a>
## 🏗️ Architecture

The solution separates business rules, use-case orchestration, read-side queries, infrastructure, and HTTP delivery.

```mermaid
flowchart TB
    Client[HTTP Client]
    Api[Shop.Api]
    Facade[Presentation Facade]
    App[Shop.Application\nCommands and use cases]
    Query[Shop.Query\nRead models and queries]
    Domain[Shop.Domain\nEntities, aggregates and rules]
    Infra[Shop.Infrastructure\nEF Core, SQL Server, repositories]
    CommonDomain[Common.Domain]
    CommonApp[Common.Application]
    CommonQuery[Common.Query]
    Config[Shop.Config\nComposition and dependency registration]

    Client --> Api
    Api --> Facade
    Facade --> App
    Facade --> Query
    App --> Domain
    App --> CommonApp
    CommonApp --> CommonDomain
    Domain --> CommonDomain
    Infra --> Domain
    Infra --> CommonApp
    Query --> CommonQuery
    Query --> Infra
    Config -. configures .-> Api
    Config -. registers .-> App
    Config -. registers .-> Query
    Config -. registers .-> Infra
```

### Architectural principles

- **Domain-centered design:** business invariants live in the Domain layer.
- **CQRS:** write use cases and read queries have separate responsibilities; this does not imply separate databases.
- **Dependency direction:** Application coordinates use cases without depending on EF Core or the API host.
- **Persistence isolation:** EF Core and SQL Server implementation details stay in Infrastructure.
- **Concurrency-aware workflows:** inventory and other sensitive aggregates use concurrency tokens to protect competing updates.
- **Modular Monolith:** modules share one deployable application and database boundary; they are not microservices.

<a id="repository-structure"></a>
## 🗂️ Repository Structure

```text
.
├── Commin/                  # Shared building blocks
├── Shop/                    # Bookstore business and application projects
│   └── EndPoints/Shop.Api   # ASP.NET Core REST API host
├── Test/                    # Automated test projects
├── docs/                    # Domain, application, database, and API docs
├── tools/DatabaseScripts/   # SQL generation and model/snapshot checks
├── AGENTS.md                # Repository-specific engineering guidelines
└── KetabKhone.slnx          # Main solution
```

<a id="technology-stack"></a>
## 🛠️ Technology Stack

| Technology | Purpose |
|---|---|
| C# / .NET 10 | Application platform |
| ASP.NET Core | REST API host |
| Entity Framework Core 10 | ORM and persistence mapping |
| SQL Server | Relational database |
| FluentValidation | Command input validation |
| JWT (RS256) | Signed access tokens |
| CQRS | Separation of write and read use cases |
| LocalDB / automated tests | Database-backed integration checks in supported test environments |

<a id="getting-started"></a>
## 🚀 Getting Started

### Prerequisites

- .NET 10 SDK
- SQL Server for running the application against a database
- Windows for the currently implemented image-processing path (`System.Drawing`)
- A local HTTPS development certificate for running the API over HTTPS

> **Platform note:** the current image decoder relies on Windows/GDI+. Building the solution on another platform may be possible, but image upload is not currently a supported cross-platform workflow. Linux/Docker image upload has not been validated.

### 1. Clone the repository

```bash
git clone https://github.com/matinamking1/dotnet-bookstore.git
cd dotnet-bookstore
```

### 2. Restore and build

```bash
dotnet restore KetabKhone.slnx
dotnet build KetabKhone.slnx --no-restore
```

### 3. Configure the application

Before starting `Shop.Api`, configure the required settings through environment variables or a local secret manager. Do not commit credentials, connection strings, or private keys.

| Setting | Description |
|---|---|
| `ConnectionStrings__DefaultConnection` | SQL Server connection string |
| `Jwt__Issuer` | JWT issuer |
| `Jwt__Audience` | JWT audience |
| `Jwt__PrivateKeyPem` | RSA private key in PEM format (at least 2048 bits) |
| `Checkout__PerSellerShippingCost` | Shipping cost per seller, in IRR |
| `Checkout__ReservationMinutes` | Stock reservation duration in minutes (default: 15) |
| `AllowedHosts` | Allowed host names for the API |
| `Cors__AllowedOrigins__0` | Optional allowed browser-client origin |

The API requires valid JWT settings and HTTPS configuration. Use a dedicated local RSA key for development; never put a private key in source control or distribute it to clients.

### 4. Prepare the database

Database startup does **not** automatically apply migrations. Review [`docs/DATABASE.md`](docs/DATABASE.md) and the generated SQL before applying schema changes to your development database. The `tools/DatabaseScripts` utility checks the migration snapshot and generates SQL; it does not connect to or update a database.

To check the database script snapshot:

```bash
dotnet run --project tools/DatabaseScripts/DatabaseScripts.csproj -- --check
```

### 5. Run the API

After configuring the required settings, preparing a development database, and configuring a local HTTPS certificate:

```bash
dotnet run --project Shop/EndPoints/Shop.Api --urls https://localhost:7140
```

For endpoint details, authentication requirements, and security configuration, see [`docs/API.md`](docs/API.md).

<a id="running-tests"></a>
## 🧪 Running Tests

Run the solution tests:

```bash
dotnet test KetabKhone.slnx --no-restore
```

Some SQL-backed integration tests are opt-in and use a temporary SQL Server LocalDB database. On Windows PowerShell:

```powershell
$env:KETABKHONE_TEST_LOCALDB = "1"
dotnet test Test/Test.Infrastructure/Test.Infrastructure.csproj --no-restore
dotnet test Test/Test.Query/Test.Query.csproj --no-restore
```

These tests are designed to create and remove their own temporary test databases. Do not point test configuration at a production or shared database. See [`docs/DATABASE.md`](docs/DATABASE.md) for the database and test details.

<a id="api-overview"></a>
## 🌐 API Overview

The REST API is hosted by `Shop.Api`. Routes are versioned under `/api/v1`.

A few examples:

| Method | Route | Access |
|---|---|---|
| `POST` | `/api/v1/auth/registrations` | Public registration |
| `POST` | `/api/v1/auth/tokens` | Login |
| `POST` | `/api/v1/auth/tokens/refresh` | Refresh-token rotation |
| `GET` | `/api/v1/books` | `ManageCatalog` |
| `GET` | `/api/v1/book-offers` | Public offers |
| `GET` | `/api/v1/categories` | Public categories |
| `GET` | `/api/v1/users/me` | Authenticated user |
| `GET` | `/api/v1/users/me/wishlist` | Authenticated user |

Example registration request:

```http
POST /api/v1/auth/registrations
Content-Type: application/json

{
  "email": "developer@example.com",
  "password": "Replace-With-A-Strong-Password"
}
```

The current registration contract requires a password between 12 and 30 characters. Authentication uses signed RS256 access tokens (15-minute lifetime) and rotating refresh tokens (up to 7 days). The access-token payload is signed, not encrypted; do not put secrets in JWT claims.

> The OpenAPI document is available in Development at `/openapi/v1.json`, subject to the `ManageRoles` permission. See [`docs/API.md`](docs/API.md) for the complete route list, permissions, request details, and security behavior.

<a id="documentation"></a>
## 📚 Documentation

The detailed design documents currently available in the repository are written in Persian. The English README is the starting point; English translations of the deeper technical documents can be added as the documentation set grows.

| Document | Description |
|---|---|
| [Domain Model](docs/DOMAIN.md) | Aggregates, business invariants, catalog, listings, orders, stock reservation, and wallet rules *(Persian)* |
| [Application Design](docs/APPLICATION.md) | Command and query organization, use-case structure, and validation *(Persian)* |
| [Database](docs/DATABASE.md) | EF Core mapping, migrations, SQL scripts, schema, and database tests *(Persian)* |
| [REST API](docs/API.md) | Authentication, authorization, configuration, routes, and API limitations *(Persian)* |
| [Agent Guidelines](AGENTS.md) | Repository-specific coding and architecture instructions *(Persian)* |

<a id="current-limitations"></a>
## ⚠️ Current Limitations

This project is under active development and should not be considered production-ready. In particular:

- A real payment gateway adapter is not implemented. Order-payment confirmation is not available as a real gateway-backed flow yet.
- Wallet deposit requests are created as pending requests; they do not increase the wallet balance automatically.
- Email verification, password recovery, MFA, and production message-delivery providers are not implemented yet.
- The current image-processing implementation is Windows-specific. Linux/Docker image upload is not validated.
- The API rate limiter is in-memory per process. Multi-instance deployments need a shared rate-limiting strategy at the gateway or another shared component.
- Production deployment still requires operational work such as secret management, monitoring, auditing, backup strategy, and deployment-specific security review.

These limitations are documented intentionally so users can understand what is implemented and what remains future work.

<a id="roadmap"></a>
## 🗺️ Roadmap

The roadmap below is a high-level direction, not a promise that every item is already in progress.

- [ ] Add and validate a real payment-provider adapter.
- [ ] Complete email verification and password-recovery workflows.
- [ ] Evaluate and implement MFA.
- [ ] Replace or abstract the Windows-only image-processing dependency for cross-platform hosting.
- [ ] Expand end-to-end API examples and client collections.
- [ ] Add CI workflows for build and automated tests.
- [ ] Translate the detailed architecture and domain documents into English.

<a id="contributing"></a>
## 🤝 Contributing

Ideas, bug reports, and architecture discussions are welcome.

1. Check the existing [Issues](https://github.com/matinamking1/dotnet-bookstore/issues) before opening a duplicate.
2. For a bug report, include the expected behavior, actual behavior, reproduction steps, and relevant environment details. Never include secrets or personal data.
3. For a substantial change, open an issue first so the domain and architectural impact can be discussed.
4. Keep pull requests focused and include tests for changed business behavior.

Before contributing, read [`AGENTS.md`](AGENTS.md) and the relevant document under [`docs/`](docs/).

<a id="license"></a>
## 📄 License

A `LICENSE` file has not been added to this repository yet. Until a license is published, do not assume that the code may be redistributed or reused under an open-source license. A license should be added before inviting broad external reuse.

---

<div align="center">

### ⭐ Find this project useful?

If KetabKhone helps you learn about .NET backend development, DDD, CQRS, or Modular Monolith architecture, consider giving the repository a **Star**. It helps more developers discover the project.

**Built with curiosity and C#.**

[⬆ Back to top](#top)

</div>
