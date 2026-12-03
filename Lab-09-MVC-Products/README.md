# Lab 09: Product Management System using ASP.NET Core MVC

## Objective
Build a Product Management System with the Model-View-Controller architecture, a SQL Server repository and CRUD operations.

## MVC architecture
| Layer | Responsibility |
| --- | --- |
| Model | Product data and validation rules. |
| View | Razor views under Views/Products for presenting and editing data. |
| Controller | ProductsController receives GET/POST requests and calls the repository. |
| Repository | SQL Server commands, separated from the controller. |

## Setup and run
1. Install the .NET 8 SDK, Visual Studio with ASP.NET and web development, and SQL Server Express LocalDB on Windows. Connect to `(localdb)\MSSQLLocalDB` in SQL Server Object Explorer or SSMS.
2. Execute [Database.sql](Database.sql) on that server to create the `SMTLab09` database and table.
3. Open the project file in Visual Studio, or use a terminal in this lab folder. The connection string in `appsettings.json` uses Windows integrated authentication and LocalDB. Change only the server/database if using a different SQL Server instance.
4. Restore packages and run:

```bash
dotnet restore
dotnet build
dotnet run
```

5. Open [http://localhost:5109/Products](http://localhost:5109/Products) (or use the address printed by the terminal).

This is a local classroom example. No passwords are stored in the repository. The .NET 8 target is chosen for consistency with the other labs; use a supported framework and updated packages for real deployments.

## Procedure
1. Create the Products database table and configure the SQL connection.
2. Create the Product model and repository; register IProductRepository in Program.cs.
3. Add ProductsController and the Index, Create, Edit and Delete views.
4. Run the application, add a product, edit its price, and delete the product.
5. Verify that an invalid name or price fails validation and that changes persist in the database.

## Expected observation
The Index view displays products. The Create form inserts a record, Edit updates it, and Delete removes it after confirmation. All modifying controller actions use POST with anti-forgery validation.

## Files
- [Models/Product.cs](Models/Product.cs)
- [Data/ProductRepository.cs](Data/ProductRepository.cs)
- [Controllers/ProductsController.cs](Controllers/ProductsController.cs)
- [Views/Products](Views/Products)
- [Program.cs](Program.cs), [appsettings.json](appsettings.json), [Database.sql](Database.sql)

## Result
The example demonstrates CRUD with a clear separation between Model, View, Controller and Repository. Runtime verification is required.

## References
- [Teacher's video: SMT Lab 9 Product Management System MVC ASP.NET Core](https://www.youtube.com/watch?v=R0g0CKz-uiU)
- [Teacher's reference repository](https://github.com/MuhammadUmarHayat/PMS_MVC_Example_Lab9)

Independent implementation based on the supplied tutorial summary. The application has not been executed.
