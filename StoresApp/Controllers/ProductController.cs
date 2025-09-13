using Microsoft.AspNetCore.Mvc;
using StoresApp.Models;
using StoresApp.Models.Dto;
using StoresApp.Services;

namespace StoresApp.Controllers;

public class ProductController(ILogger<ProductController> logger,
    IStoreServices services) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var products = await services.GetAllProductsAsync();
        return View(products);
    }

    [HttpGet("products/details/{id:int}")]
    public async Task<IActionResult> Details(int id)
    {
        var products = await services.GetProductId(id);
        return View(products);
    }
    [HttpGet]
    public IActionResult Create() => View();

    [HttpPost, ActionName("Create")]
    public async Task<IActionResult> CreateConfirmed(CreateDto product)
    {
        if (!ModelState.IsValid) return View(product);
        await services.AddAsync(product);
        
        return RedirectToAction(nameof(Index));
    }

    [HttpGet($"product/edit/{{id:int}}")]
    public async Task<IActionResult> Edit(int? id)
    {
        var product = await services.GetProductId(id.Value);
        if(product is null) return NotFound();
        
        var update = new  UpdateDto
        {
            Id = product.Id,
            Name = product.Name,
            Description = product.Description,
            Price = product.Price,
            ImagePath = product.ImagePath
        };
        return View(update);
    }

    [HttpPost, ActionName("Edit")]
    public async Task<IActionResult> EditConfirmed(UpdateDto product)
    {
        if (!ModelState.IsValid) return View(product);
        
        await services.UpdateAsync(product);
        return RedirectToAction(nameof(Index));
    }
    
    [HttpGet($"product/delete/{{id:int}}")]
    public async Task<IActionResult> Delete(int? id)
    {
        var product = await services.GetProductId(id.Value);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost, ActionName("Delete")]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        await services.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }
}