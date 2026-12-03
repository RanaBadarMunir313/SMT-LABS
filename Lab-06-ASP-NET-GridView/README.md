# Lab 06: Insert, Edit, Update and Delete Data in GridView Using ASP.NET C#

## Objective
Create an ASP.NET Web Forms page that displays student records in a GridView and supports inserting, editing, updating and deleting records using C# and SQL Server.

## Tools
- Visual Studio 2022 on Windows with ASP.NET and web development workload, .NET Framework 4.8 targeting pack and ASP.NET Web Forms support.
- SQL Server Express LocalDB and SQL Server Object Explorer (or SQL Server Management Studio).
- A web browser.

## Concept
GridView displays database records in a table. CRUD stands for Create, Read, Update and Delete. A primary key identifies the selected record. SQL parameters keep user input separate from the SQL query.

| Operation | Implementation |
| --- | --- |
| Insert | Add a name and email using the form above the GridView. |
| Read | Retrieve all students and display them in the GridView. |
| Edit | Click Edit to open a row for modification. |
| Update | Save the changed name and email to the database. |
| Delete | Remove the selected student after confirmation. |

## Procedure
1. Open Visual Studio and select View > SQL Server Object Explorer. Connect to `(localdb)\MSSQLLocalDB`.
2. Open a new query on that server and execute [Database.sql](Database.sql). This creates the SMTLab06 database and Students table.
3. Open the lab folder as an ASP.NET Web Site using File > Open > Web Site > File System. Alternatively, create an ASP.NET Empty Web Site targeting .NET Framework 4.8 and copy Default.aspx, Default.aspx.cs and Web.config into it. This is classic ASP.NET Web Forms, not ASP.NET Core.
4. Confirm that the connection string in Web.config points to the same LocalDB instance and database. If your SQL Server instance differs, change the data source accordingly.
5. Start Default.aspx using IIS Express (Ctrl+F5 in Visual Studio, with Default.aspx selected). Enter a student name and email and click Insert.
6. Click Edit on a row, modify its name or email and click Update. Click Cancel to discard changes.
7. Click Delete on a row, confirm the action, and check that it disappears. Refresh to verify database persistence.

## Program files
- [Default.aspx](Default.aspx): form, GridView, editable columns and action buttons.
- [Default.aspx.cs](Default.aspx.cs): C# database operations and GridView events.
- [Web.config](Web.config): database connection and .NET Framework configuration.
- [Database.sql](Database.sql): SQL database and table setup.

## Expected observations
| Step | Input or action | Expected result |
| --- | --- | --- |
| 1 | Insert Ali, ali@example.com | A row is added. |
| 2 | Edit Ali's row | Name and email become editable. |
| 3 | Change name to Ali Ahmed and update | The edited row is saved. |
| 4 | Reload the page | Saved records are still visible. |
| 5 | Delete Ali Ahmed and confirm | The selected row is removed. |
| 6 | Attempt to insert an empty name | Validation message appears; no row is inserted. |

## Result
The source implements the basic CRUD operations in an ASP.NET Web Forms GridView. The expected observations require execution on Windows with .NET Framework and SQL Server LocalDB.

## Reference
- [Teacher's video: Insert, Edit, Update, Delete Data in GridView Using Asp.Net C#](https://www.youtube.com/watch?v=pH7E-GM8HjE)
- [Microsoft Learn: GridView insert, update and delete concepts](https://learn.microsoft.com/en-us/aspnet/web-forms/overview/data-access/editing-inserting-and-deleting-data/an-overview-of-inserting-updating-and-deleting-data-cs)

The supplied video title and description specify GridView CRUD with TemplateField and MS SQL Server. The existing implementation uses TemplateField for editable columns and parameterized SQL commands. It is an independent example and has not been executed in a Web Forms runtime.
