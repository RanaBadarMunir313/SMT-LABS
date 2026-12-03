# Lab 10: REST API using ASP.NET Core, MSSQL and Swagger

## Objective
Build a product REST API using ASP.NET Core Web API, Entity Framework Core and SQL Server, then test all CRUD endpoints using Swagger UI.

## Part 1 - Create the API
- Product model maps to the Products table; ProductInput describes the JSON request body.
- AppDbContext exposes DbSet<Product> and handles database access through EF Core.
- ProductsController uses attribute routes, HTTP methods, asynchronous database operations and status codes.
- Program.cs registers SQL Server, controllers and Swagger; Swagger is available in the Development environment only.

## Setup and run
1. Install the .NET 8 SDK, Visual Studio with ASP.NET and web development, and SQL Server Express LocalDB on Windows. Connect to `(localdb)\MSSQLLocalDB` in SQL Server Object Explorer or SSMS.
2. Execute [Database.sql](Database.sql) on that server to create the `SMTLab10` database and table.
3. Open the project file in Visual Studio, or use a terminal in this lab folder. The connection string in `appsettings.json` uses Windows integrated authentication and LocalDB. Change only the server/database if using a different SQL Server instance.
4. Restore packages and run:

```bash
dotnet restore
dotnet build
dotnet run
```

5. Open [http://localhost:5110/swagger](http://localhost:5110/swagger) (or use the address printed by the terminal).

This is a local classroom example. No passwords are stored in the repository. The .NET 8 target is chosen for consistency with the other labs; use a supported framework and updated packages for real deployments.

The project uses the .NET 8 target and matching EF Core 8 packages, with a Swagger package compatible with .NET 8. Keep the EF Core major version aligned with the target framework. If Visual Studio or NuGet reports a package incompatibility, check the installed SDK and package compatibility rather than installing a random latest version.

## Part 2 - Test using Swagger
Open /swagger. Expand each operation, click **Try it out**, enter the request data or ID, then click **Execute**.

| Method | Endpoint | Expected success |
| --- | --- | --- |
| GET | /api/products | 200 OK, list of products |
| GET | /api/products/{id} | 200 OK, one product |
| POST | /api/products | 201 Created, product and its Location |
| PUT | /api/products/{id} | 204 No Content |
| DELETE | /api/products/{id} | 204 No Content |

### Sample POST request
```json
{
  "name": "Keyboard",
  "price": 1500,
  "description": "USB keyboard"
}
```

Copy the ID returned by POST, retrieve the product by ID, update its price to 1700 with PUT, then verify it with GET. Delete that same ID. GET after deletion should return 404 Not Found. A request with an empty name or invalid price should return 400 Bad Request. Check the SQL Server table to confirm the database changes.

The [Lab10.http](Lab10.http) file provides equivalent HTTP requests for practice in Visual Studio.

## Files
- [Models/Product.cs](Models/Product.cs)
- [Data/AppDbContext.cs](Data/AppDbContext.cs)
- [Controllers/ProductsController.cs](Controllers/ProductsController.cs)
- [Program.cs](Program.cs), [appsettings.json](appsettings.json), [Database.sql](Database.sql)

## Result
The source implements a REST API with CRUD endpoints and Swagger documentation. The listed HTTP codes are expected outcomes; no live API or SQL Server test has been performed.

## References
- [Part 1: Lab 10 REST API using ASP.NET Core and MSSQL](https://www.youtube.com/watch?v=_Or6UoNxG_Q)
- [Part 2: Test REST API using Swagger](https://www.youtube.com/watch?v=E-1ddOLyz0Y)
- [Teacher's reference repository](https://github.com/MuhammadUmarHayat/PMS_REST_API)
- [EF Core SQL Server provider](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.SqlServer)
- [Swashbuckle ASP.NET Core](https://www.nuget.org/packages/Swashbuckle.AspNetCore/8.1.4)

Independent implementation based on the supplied tutorial summaries.
