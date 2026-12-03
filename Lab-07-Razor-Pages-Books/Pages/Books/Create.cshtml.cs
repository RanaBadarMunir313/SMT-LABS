using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab07.Models;

namespace Lab07.Pages.Books;

public class CreateModel(IConfiguration configuration) : PageModel
{
    private readonly string connectionString =
        configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Missing connection string.");

    [BindProperty]
    public Book Book { get; set; } = new();

    public void OnGet() { }

    public IActionResult OnPost()
    {
        if (!ModelState.IsValid) return Page();

        using var con = new SqlConnection(connectionString);
        using var cmd = new SqlCommand(
            "INSERT INTO dbo.Books (Title, Author, Price) VALUES (@Title, @Author, @Price)", con);
        cmd.Parameters.Add("@Title", SqlDbType.NVarChar, 150).Value = Book.Title.Trim();
        cmd.Parameters.Add("@Author", SqlDbType.NVarChar, 100).Value = Book.Author.Trim();
        var price = cmd.Parameters.Add("@Price", SqlDbType.Decimal);
        price.Precision = 18; price.Scale = 2; price.Value = Book.Price;
        con.Open();
        cmd.ExecuteNonQuery();
        return RedirectToPage("Index");
    }
}
