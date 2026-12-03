using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Lab08.Models;
using Lab08.Data;

namespace Lab08.Pages.Products;

public class EditModel(IProductRepository repository, ImageService images) : PageModel
{
    [BindProperty]
    public Product Product { get; set; } = new();
    [BindProperty]
    public IFormFile? Image { get; set; }

    public IActionResult OnGet(int id)
    {
        var product = repository.GetById(id);
        if (product is null) return NotFound();
        Product = product;
        return Page();
    }

    public IActionResult OnPost(int id)
    {
        var old = repository.GetById(id);
        if (old is null) return NotFound();
        Product.Id = id;
        Product.ImagePath = old.ImagePath;
        if (!ModelState.IsValid) return Page();

        string? newImage;
        try { newImage = images.Save(Image); }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(Image), ex.Message);
            return Page();
        }

        if (newImage is not null) Product.ImagePath = newImage;
        bool updated;
        try { updated = repository.Update(Product); }
        catch
        {
            images.Delete(newImage);
            throw;
        }
        if (!updated)
        {
            images.Delete(newImage);
            return NotFound();
        }
        if (newImage is not null) images.Delete(old.ImagePath);
        return RedirectToPage("Index");
    }
}
