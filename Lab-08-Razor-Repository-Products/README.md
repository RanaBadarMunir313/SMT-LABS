# Lab 08: ASP.NET Core Razor CRUD using Repository Design Pattern

## Objective
Develop a Product Management System using Razor Pages, SQL Server, the Repository Pattern and an image service.

## Concept
The repository separates database commands from the user interface. IProductRepository defines operations, ProductRepository implements them using parameterized SQL, and ImageService stores or deletes product images. Dependency injection in Program.cs supplies these services to the PageModels.

## Setup and run
1. Install the .NET 8 SDK, Visual Studio with ASP.NET and web development, and SQL Server Express LocalDB on Windows. Connect to `(localdb)\MSSQLLocalDB` in SQL Server Object Explorer or SSMS.
2. Execute [Database.sql](Database.sql) on that server to create the `SMTLab08` database and table.
3. Open the project file in Visual Studio, or use a terminal in this lab folder. The connection string in `appsettings.json` uses Windows integrated authentication and LocalDB. Change only the server/database if using a different SQL Server instance.
4. Restore packages and run:

```bash
dotnet restore
dotnet build
dotnet run
```

5. Open [http://localhost:5108/Products](http://localhost:5108/Products) (or use the address printed by the terminal).

This is a local classroom example. No passwords are stored in the repository. The .NET 8 target is chosen for consistency with the other labs; use a supported framework and updated packages for real deployments.

## Components
| Component | Purpose |
| --- | --- |
| Product | Model with Id, Name, Price, Description and ImagePath. |
| ProductRepository | GetAll, GetById, Insert, Update and Delete using SQL Server. |
| ImageService | Validate JPG/PNG extension, signature and size (2 MB); store generated filenames under wwwroot/images/products; remove old images. |
| Razor Pages | Index, Create, Details, Edit and Delete. |
| Program.cs | Register the repository and image service; map Razor Pages. |

## Expected test
1. Add a product named USB Drive, price 1200, description 32 GB, and a small JPG/PNG image.
2. View its image and product details.
3. Edit the price and replace the image. The previous uploaded file should be removed.
4. Edit without a new image. The existing image should remain.
5. Attempt to upload a text file; the image service should reject it.
6. Delete the product; its database record and uploaded image should be removed.

## Files
- [Models/Product.cs](Models/Product.cs)
- [Data/ProductRepository.cs](Data/ProductRepository.cs)
- [Data/ImageService.cs](Data/ImageService.cs)
- [Pages/Products](Pages/Products)
- [Program.cs](Program.cs), [appsettings.json](appsettings.json), [Database.sql](Database.sql)

## Result
The source demonstrates CRUD with reusable data access and image handling. The test observations are expected, not measured. The image checks are basic classroom validation, not a complete production upload security system.

## Reference
[Teacher's tutorial: ASP.NET Core Razor CRUD Repository Design Pattern](https://youtu.be/Mzmxhs-Ud7Q)

Independent implementation based on the supplied tutorial summary. The application has not been executed.
