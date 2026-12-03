using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab08.Models;
using Lab08.Data;

namespace Lab08.Pages.Products;

public class IndexModel(IProductRepository repository) : PageModel
{
    public List<Product> Products { get; private set; } = new();
    public void OnGet() => Products = repository.GetAll();
}
