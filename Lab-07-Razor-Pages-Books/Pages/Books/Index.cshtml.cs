using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab07.Models;

namespace Lab07.Pages.Books;

public class IndexModel(IConfiguration configuration) : PageModel
{
    private readonly string connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing connection string.");

    public List<Book> Books { get; } = new();

    public void OnGet()
    {
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand("SELECT Id, Title, Author, Price FROM dbo.Books ORDER BY Id DESC", con);
        con.Open();
        using var reader = cmd.ExecuteReader();
        while (reader.Read())
            Books.Add(new Book
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            Author = reader.GetString(2),
            Price = reader.GetDecimal(3)
        });
    }
}
