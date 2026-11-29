# Lockheed Martin — Aircraft Catalog & Inquiry Portal

An ASP.NET Core MVC web application built as a high school diploma project (with a Bulgarian user interface). It features an aerospace product catalog with multi-image galleries, specification filtering, role-based access control, and a client inquiry system with status history tracking.

## Features

- **Aircraft Catalog:** Browse aircraft by category with technical specs, availability status, and multi-image galleries.
- **Inquiry & Status Tracking:** Submit information requests (capturing firm name, UIC, custodian, and location) and monitor progress through an audited status history.
- **Role-Based Authentication:** Built with ASP.NET Core Identity and extended user profiles to separate standard user inquiries from administrative catalog and request management.
- **Automated Seeding:** Populates initial aircraft categories, models, gallery images, and default accounts on startup.
- **Localization:** Full Bulgarian-language interface tailored to local enterprise registration standards (e.g., UIC/ЕИК).

## Tech Stack

- **Backend:** C#, ASP.NET Core MVC, Entity Framework Core 9, ASP.NET Core Identity
- **Database:** Microsoft SQL Server / LocalDB
- **Frontend:** Razor Views, HTML5, CSS3, JavaScript, Bootstrap

## Running Locally

### Prerequisites
- [.NET SDK](https://dotnet.microsoft.com/download) (.NET 8+)
- SQL Server LocalDB (included with Visual Studio) or SQL Server Express

### Setup

1. **Clone the repository:**
   ```bash
   git clone [https://github.com/martsingilev/LockheedMartin.git](https://github.com/martsingilev/LockheedMartin.git)
   cd LockheedMartin
   ```

2. **Verify the connection string:**
   `LockheedMartin/appsettings.json` defaults to SQL Server LocalDB. Update `DefaultConnection` if you are using SQL Server Express or a custom instance:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=LockheedMartinDb;Trusted_Connection=True;MultipleActiveResultSets=true"
   }
   ```

3. **Launch the application:**
   - **Visual Studio:** Open `LockheedMartin.sln` and press **F5**.
   - **Terminal:**
     ```bash
     dotnet run --project LockheedMartin
     ```
   *Migrations and seed data initialize automatically on first run.*

### Default Admin Credentials
To access administrative features (managing catalog entries and reviewing inquiries), log in with:
- **Username:** `admin`
- **Password:** `Admin@123`
