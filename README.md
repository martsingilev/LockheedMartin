# Lockheed Martin — Aircraft Catalog & Inquiry Portal

An ASP.NET Core MVC web application built as my final high school diploma project. The platform showcases an aerospace product catalog with multi-image galleries, specification filtering, role-based user accounts, and a client inquiry management system with full status history tracking.

## Features

- **Aircraft Catalog:** Browse aircraft organized by category (Stealth Fighters, Multirole Fighters, Cargo Aircraft, Reconnaissance), complete with technical specifications, availability status, and multi-image galleries.
- **Client Inquiry & Status Tracking:** Submit procurement/information inquiries for specific aircraft (capturing organization details such as firm name, UIC, custodian, and location) and track inquiry progress through an audited status history.
- **Authentication & Role Management:** Built on ASP.NET Core Identity with extended user profiles and role-based access control for managing catalog entries and reviewing inquiries.
- **Database Seeding:** Automatically populates initial aircraft categories, featured models, and gallery images on startup.

## Tech Stack

- **Backend:** C#, ASP.NET Core MVC, Entity Framework Core 9, ASP.NET Core Identity
- **Database:** Microsoft SQL Server / LocalDB
- **Frontend:** Razor Views, HTML5, CSS3, JavaScript, Bootstrap

## Running Locally

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (compatible with EF Core 9 / .NET 8+)
- SQL Server LocalDB (included with Visual Studio) or SQL Server Express

### Setup & Launch

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/martsingilev/LockheedMartin.git](https://github.com/martsingilev/LockheedMartin.git)
   cd LockheedMartin
   ```

2. **Configure the database connection:**
   By default, `LockheedMartin/appsettings.json` is configured for SQL Server LocalDB:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LockheedMartinDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```
   If you are using SQL Server Express or a custom instance, update `DefaultConnection` in `LockheedMartin/appsettings.json` to match your local server name.

3. **Run the application:**
   - **Visual Studio:** Open `LockheedMartin.sln` and press **F5**.
   - **Terminal:**
     ```bash
     dotnet run --project LockheedMartin
     ```
   Database migrations and initial seed data will initialize automatically on launch.
