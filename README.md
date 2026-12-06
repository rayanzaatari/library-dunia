# Library-dunia

## Purpose
My project is about Library.
My project manages the Books,Authors,Category,Loans,StockMovement.
It is used by the librarian and the borrowers.

## How to run

.NET 10 SDK, SQL Server Express, Git, localhost\SQLEXPRESS.
clone the repository: https://github.com/rayanzaatari/library-dunia.git
dotnet build
dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web
dotnet run --project src/LibrarySystem.Web
 open the website at http://localhost:5276

## Project layers
Domain: (Book، Author , category , Loans , StockMovement) .
Infrastructure:DBContext and migrations.
Web:ASP.NET Core MVC.
Tests: xUnit tests.

## Dependency rules
 web references to Application, Infrastructure
Infrastructure to Application and Application to Domain.
Application: interfaces and use cases.
Tests: xUnit tests.


