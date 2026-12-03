using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab07.Models;

namespace Lab07.Pages.Books;

public class DeleteModel(IConfiguration configuration) : PageModel
{
    private readonly string connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing connection string.");

    public Book Book { get; set; } = new();

    public IActionResult OnGet(int id)
    {
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand("SELECT Id, Title, Author, Price FROM dbo.Books WHERE Id=@Id", con);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        con.Open();
        using var reader = cmd.ExecuteReader();
        if (!reader.Read()) return NotFound();
        Book = new Book
        {
            Id = reader.GetInt32(0),
            Title = reader.GetString(1),
            Author = reader.GetString(2),
            Price = reader.GetDecimal(3)
        };
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand("DELETE FROM dbo.Books WHERE Id=@Id", con);
        cmd.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        con.Open();
        if (cmd.ExecuteNonQuery() == 0) return NotFound();
        return RedirectToPage("Index");
    }
}
