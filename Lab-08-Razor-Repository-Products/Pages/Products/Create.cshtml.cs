using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab08.Models;
using Lab08.Data;

namespace Lab08.Pages.Products;

public class CreateModel(IProductRepository repository, ImageService images) : PageModel
{
    [BindProperty]
    public Product Product { get; set; } = new();
    [BindProperty]
    public IFormFile? Image { get; set; }

    public void OnGet() { }

    public IActionResult OnPost()
    {
        Product.ImagePath = null;
        if (!ModelState.IsValid) return Page();
        string? newImage;
        try { newImage = images.Save(Image); }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(Image), ex.Message);
            return Page();
        }
        Product.ImagePath = newImage;
        try { repository.Insert(Product); }
        catch
        {
            images.Delete(newImage);
            throw;
        }
        return RedirectToPage("Index");
    }
}
