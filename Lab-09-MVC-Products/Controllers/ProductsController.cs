using Microsoft.AspNetCore.Mvc;
using Lab09.Data;
using Lab09.Models;

namespace Lab09.Controllers;

public class ProductsController(IProductRepository repository) : Controller
{
    public IActionResult Index() => View(repository.GetAll());

    [HttpGet]
    public IActionResult Create() => View(new Product());

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid) return View(product);
        repository.Insert(product);
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Edit(int id)
    {
        var product = repository.GetById(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Product product)
    {
        product.Id = id;
        if (!ModelState.IsValid) return View(product);
        if (!repository.Update(product)) return NotFound();
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public IActionResult Delete(int id)
    {
        var product = repository.GetById(id);
        return product is null ? NotFound() : View(product);
    }

    [HttpPost, ActionName("Delete"), ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        if (!repository.Delete(id)) return NotFound();
        return RedirectToAction(nameof(Index));
    }
}
