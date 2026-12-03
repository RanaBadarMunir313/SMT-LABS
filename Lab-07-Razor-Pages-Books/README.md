# Lab 07: Books Management System using ASP.NET Core Razor Pages

## Objective
Create, read, update and delete book records using Razor Pages, C#, ADO.NET and SQL Server.

## Database and project
The Books table contains Id, Title, Author and Price. The Book model uses data annotations for validation. Each Razor Page contains a .cshtml view and its .cshtml.cs PageModel.

## Setup and run
1. Install the .NET 8 SDK, Visual Studio with ASP.NET and web development, and SQL Server Express LocalDB on Windows. Connect to `(localdb)\MSSQLLocalDB` in SQL Server Object Explorer or SSMS.
2. Execute [Database.sql](Database.sql) on that server to create the `SMTLab07` database and table.
3. Open the project file in Visual Studio, or use a terminal in this lab folder. The connection string in `appsettings.json` uses Windows integrated authentication and LocalDB. Change only the server/database if using a different SQL Server instance.
4. Restore packages and run:

```bash
dotnet restore
dotnet build
dotnet run
```

5. Open [http://localhost:5107/Books](http://localhost:5107/Books) (or use the address printed by the terminal).

This is a local classroom example. No passwords are stored in the repository. The .NET 8 target is chosen for consistency with the other labs; use a supported framework and updated packages for real deployments.

## Working
| Page | Handler | Operation |
| --- | --- | --- |
| Index | OnGet | SELECT ordered by Id DESC; SqlDataReader loads records. |
| Create | OnPost | Parameterized INSERT and ExecuteNonQuery(). |
| Edit | OnGet / OnPost | Read book by Id, then parameterized UPDATE. |
| Delete | OnGet / OnPost | Load confirmation page, then parameterized DELETE. |

## Expected test
1. Add a book: C# Basics, Ali, 500.00.
2. Check the new record at the top of the list.
3. Edit the price to 550.00.
4. Delete the book and confirm that it disappears.
5. Try an empty title or a negative price; validation should prevent the insert.

## Files
- [Models/Book.cs](Models/Book.cs)
- [Pages/Books/Index.cshtml.cs](Pages/Books/Index.cshtml.cs)
- [Pages/Books/Create.cshtml.cs](Pages/Books/Create.cshtml.cs)
- [Pages/Books/Edit.cshtml.cs](Pages/Books/Edit.cshtml.cs)
- [Pages/Books/Delete.cshtml.cs](Pages/Books/Delete.cshtml.cs)
- [Program.cs](Program.cs), [appsettings.json](appsettings.json), [Database.sql](Database.sql)

## Result
The code demonstrates CRUD using separate Razor Pages and parameterized ADO.NET commands. The expected tests require running the application with SQL Server.

## References
- [Part 1: ASP.NET Core Razor Pages CRUD](https://youtu.be/QzvYAsYW8NQ)
- [Part 2: Razor CRUD Demo and Code Explanation](https://youtu.be/U8MzmoG9y0w)
- [Teacher's reference repository](https://github.com/MuhammadUmarHayat/BMS_CRUD_with_Razor_Pages_ASP_Core)

Independent implementation based on the supplied tutorial summaries. The runtime tests have not been performed.
