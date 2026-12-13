\# Library Dunia



\## About the Project



Library Dunia is a library management system built with ASP.NET Core and C#. It manages books, authors, categories, loans, and stock movements. It uses SQL Server as its database and ASP.NET Core Identity for user management.



\## Project Structure



The solution follows a layered architecture:



\- \*\*Domain:\*\* Contains the core entities and business rules.

\- \*\*Application:\*\* Contains application logic and services.

\- \*\*Infrastructure:\*\* Handles database access, Entity Framework Core, and Identity.

\- \*\*Web:\*\* Contains the ASP.NET Core web application and user interface.



\## Requirements



\- .NET 10 SDK

\- SQL Server

\- Visual Studio or Visual Studio Code



\## Database Connection String



Before running the application, configure the SQL Server connection string.



Open `src/LibrarySystem.Web/appsettings.json` and add:



```json

{
 "ConnectionStrings": "LibraryDb": "Server=YOUR\_SERVER;Database=LibraryDuniaDB;Trusted\_Connection=True;TrustServerCertificate=True;"
 }



```



Replace `YOUR\_SERVER` with your SQL Server instance name.



Do not commit real passwords or private connection details to GitHub.



\## How to Run



1\. Clone the repository:



 ```bash

 git clone https://github.com/rayanzaatari/library-dunia.git

  ```



2\. Restore dependencies:



 ```bash

  dotnet restore LibrarySystem.slnx

 ```



3\. Build the solution:



 ```bash

&#x20;  dotnet build LibrarySystem.slnx

&#x20;  ```



4\. Apply database migrations:



&#x20;  ```bash

&#x20;  dotnet ef database update -p src/LibrarySystem.Infrastructure -s src/LibrarySystem.Web

&#x20;  ```



5\. Run the web application:



&#x20;  ```bash

&#x20;  dotnet run --project src/LibrarySystem.Web

&#x20;  ```



6\. Open the localhost URL displayed in the terminal.



