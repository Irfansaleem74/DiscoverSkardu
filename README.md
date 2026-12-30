# Discover Skardu — Tourism Information & Community Discovery Platform

**Discover Skardu** is a full-stack ASP.NET Core 8 MVC web application designed to showcase the natural beauty, Balti culture, traditional cuisine, hotels, and local businesses of Skardu, Gilgit-Baltistan, Pakistan. It combines a curated tourism portal with a community-driven submission and administrator approval workflow backed by SQLite.

---

## Technology Stack

- **Backend:** ASP.NET Core 8.0 MVC (C#)
- **ORM & Database:** Entity Framework Core 8 + SQLite
- **Authentication & Authorization:** ASP.NET Core Identity (Role-based: `Admin`, `User`)
- **Frontend:** HTML5, CSS3, JavaScript, Bootstrap 5, Bootstrap Icons

---

## Key Features

1. **Luxury Travel Home Page** — Full-screen Skardu hero section, live destination search, featured destinations, popular experience categories, Balti culture & food highlights, hotels & businesses, scenic gallery, testimonials, and database-backed newsletter subscription.
2. **Tourist Destinations Module** — Complete listing, category filtering, search, and rich detail pages (altitude, best time to visit, visitor info, travel tips) for 10+ iconic Skardu landmarks (Shangrila Resort, Upper & Lower Kachura Lakes, Deosai National Park, Satpara Lake, Shigar Fort, Khaplu Fort, Katpana & Sarfaranga Cold Deserts, Manthokha Waterfall).
3. **Culture & Traditional Balti Food** — Dedicated showcase for Mamtu, Chuli (apricot soup), Payoo Cha (butter tea), freestyle polo festivals, and Tibetan-Balti wooden architecture.
4. **Hotels & Local Businesses** — Filterable directory of resorts, guest houses, restaurants, handicraft shops, and tour operators with contact details and pricing tiers.
5. **Unified Search & Filtering** — Database-backed search across destinations, businesses, and cultural experiences.
6. **ASP.NET Core Identity Authentication** — Registration, login, logout, profile editing, and submission tracking.
7. **Community Submission Workflow** — Authenticated users can submit new destinations, businesses, or cultural stories with photo uploads (`Pending` → Admin Review → `Approved` / `Rejected`). Approved submissions are automatically published to the live public tables.
8. **Admin Dashboard** — Protected by `[Authorize(Roles = "Admin")]`, featuring KPI overview cards, community submission review queue, full CRUD for destinations, businesses, categories, and user role management.

---

## Demo Login Credentials

Seeded automatically on startup by `Data/DbInitializer.cs`:

| Role | Email | Password |
| :--- | :--- | :--- |
| **Administrator** | `admin@discoverskardu.pk` | `SkarduAdmin@2026` |
| **Traveler (User)** | `traveler@discoverskardu.pk` | `SkarduUser@2026` |
| **Local Host (User)** | `balti.host@discoverskardu.pk` | `SkarduUser@2026` |

---

## Database Setup (SQLite)

The default connection string in `appsettings.json` uses a local SQLite database file:

```json
"ConnectionStrings": {
  "DefaultConnection": "Data Source=DiscoverSkardu.db"
}
```

The application creates the SQLite schema and seeds the roles, users, and demo content on first startup.

---

## How to Run the Project

### Option 1: Visual Studio 2022
1. Open `DiscoverSkardu/DiscoverSkardu.csproj` in **Visual Studio 2022**.
2. No external database server is required; the app creates `DiscoverSkardu.db` automatically.
3. Press **F5** or click **https** / **http** Run.

### Option 2: VS Code / .NET CLI
```bash
cd DiscoverSkardu
dotnet restore
dotnet build
dotnet run
```
Then open the URL printed in the terminal (e.g. `https://localhost:7xxx` or `http://localhost:5xxx`).

---

## Project Architecture

```text
DiscoverSkardu/
├── Controllers/        # Home, Destinations, Culture, Businesses, Search, Account, Community, Admin
├── Data/               # ApplicationDbContext & DbInitializer (roles, users, Skardu seed data)
├── Models/             # ApplicationUser, Category, Destination, Business, CulturalExperience, CommunitySubmission, NewsletterSubscriber
├── Services/           # IFileUploadService / FileUploadService (safe image uploads & slug generation)
├── ViewModels/         # Strongly typed ViewModels for listings, search, auth, submissions, admin
├── Views/              # Razor Views (Bootstrap 5 + custom luxury alpine design)
└── wwwroot/            # css/site.css, js/site.js, images/, lib/
```
