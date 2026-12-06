Purpose :
My project is about Library.
My project manages the Books,Authors,Category,Loans,StockMovement.
It is used by the librarian and the borrowers.

How to run:

.NET 10 SDK, SQL Server Express, Git, localhost\SQLEXPRESS.
how does it by git clone https://github.com/rayanzaatari/library-dunia.git
dotnet build
dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web
dotnet run --project src/LibrarySystem.Web.
 open the website at this http://localhost:5276

Project layers:
Domain: (Book، Author, category, Loans, StockMovement) .
Application:
Infrastructure:DBContext،migrations.
Web:ASP.NET Core MVC.
Accreditation rules: web references to Application, Infrastructure
Infrastructure to Application and Application to Domain.
Application: interfaces and use cases.
Test: xUnit tests.


