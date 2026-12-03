using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab08.Models;
using Lab08.Data;

namespace Lab08.Pages.Products;

public class DeleteModel(IProductRepository repository, ImageService images) : PageModel
{
    public Product Product { get; private set; } = new();

    public IActionResult OnGet(int id)
    {
        var product = repository.GetById(id);
        if (product is null) return NotFound();
        Product = product;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        var product = repository.GetById(id);
        if (product is null || !repository.Delete(id)) return NotFound();
        images.Delete(product.ImagePath);
        return RedirectToPage("Index");
    }
}
