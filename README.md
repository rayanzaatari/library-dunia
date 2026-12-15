# Library Dunia

## About the Project

Library Dunia is a library management system built with ASP.NET Core and C#. It manages books, authors, categories, loans, and stock movements. It uses SQL Server as its database and ASP.NET Core Identity for user management.

## Project Structure

The solution follows a layered architecture:

- **Domain:** Contains the core entities and business rules.
- **Application:** Contains application logic and services.
- **Infrastructure:** Handles database access, Entity Framework Core, and Identity.
- **Web:** Contains the ASP.NET Core web application and user interface.

## Requirements

- .NET 10 SDK
- SQL Server
- Visual Studio or Visual Studio Code

## Database Connection String

Before running the application, configure the SQL Server connection string.

Open `src/LibrarySystem.Web/appsettings.json` and add the following configuration:

```json
{
  "ConnectionStrings": {
    "LibraryDb": "Server=.\\SQLEXPRESS;Database=LibraryDb;Trusted_Connection=True;TrustServerCertificate=True;"
  }
}
```

If your SQL Server instance has a different name, replace `.\\SQLEXPRESS` with your server name.

Do not commit real passwords or private connection details to GitHub.

## How to Run

1. Clone the repository:

   ```bash
   git clone https://github.com/rayanzaatari/library-dunia.git
   ```

2. Restore dependencies:

   ```bash
   dotnet restore LibrarySystem.slnx
   ```

3. Build the solution:

   ```bash
   dotnet build LibrarySystem.slnx
   ```

4. Apply database migrations:

   ```bash
   dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web
   ```

5. Run the web application:

   ```bash
   dotnet run --project src/LibrarySystem.Web
   ```


6. Open the localhost URL displayed in the terminal.




## Admin Account Setup

The application requires an Admin email and password stored securely using User Secrets.

Run these commands from the project root:

```powershell
dotnet user-secrets set "Seed:AdminEmail" "admin@example.com" --project src/LibrarySystem.Web
dotnet user-secrets set "Seed:AdminPassword" "YourStrongPassword" --project src/LibrarySystem.Web
```

Replace the example email and password with your own Admin credentials.

Do not commit real credentials or passwords to the repository.
