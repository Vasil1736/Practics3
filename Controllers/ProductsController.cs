using Microsoft.AspNetCore.Mvc;
using ViewsApp.Models;
using ViewsApp.Services;

namespace ViewsApp.Controllers;

public class ProductsController : Controller
{
    private readonly ProductStore store;

    public ProductsController(ProductStore store)
    {
        this.store = store;
    }

    [HttpGet]
    [Route("products")]
    [Route("products/index")]
    [Route("items")]
    [Route("items/index")]
    public IActionResult Index(string? name, string? category, decimal? minPrice, decimal? maxPrice)
    {
        IEnumerable<Product> products = store.GetAll();

        if (!string.IsNullOrWhiteSpace(name))
            products = products.Where(p => p.Name.Contains(name, StringComparison.OrdinalIgnoreCase));

        if (!string.IsNullOrWhiteSpace(category))
            products = products.Where(p => p.Category.Contains(category, StringComparison.OrdinalIgnoreCase));

        if (minPrice.HasValue)
            products = products.Where(p => p.Price >= minPrice.Value);

        if (maxPrice.HasValue)
            products = products.Where(p => p.Price <= maxPrice.Value);

        return View(products.ToList());
    }

    [HttpGet]
    [Route("products/{id:int}")]
    public IActionResult Details(int id)
    {
        var product = store.GetById(id);
        if (product == null) return RedirectToAction(nameof(NotFoundProduct));
        return View(product);
    }

    [HttpGet]
    [Route("products/edit/{id:int}")]
    public IActionResult Edit(int id)
    {
        var product = store.GetById(id);
        if (product == null) return RedirectToAction(nameof(NotFoundProduct));
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("products/edit/{id:int}")]
    public IActionResult Edit(int id, Product product)
    {
        if (id != product.Id) return BadRequest();
        if (!ModelState.IsValid) return View(product);
        if (!store.Update(product)) return RedirectToAction(nameof(NotFoundProduct));
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Route("products/create")]
    [Route("products/new")]
    public IActionResult Create()
    {
        return View(new Product());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    [Route("products/create")]
    [Route("products/new")]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid) return View(product);
        store.Add(product);
        return RedirectToAction(nameof(Index));
    }

    // Видалення виконується переходом за посиланням /products/delete/{id}.
    [HttpGet]
    [Route("products/delete/{id:int}")]
    public IActionResult Delete(int id)
    {
        if (!store.Delete(id)) return RedirectToAction(nameof(NotFoundProduct));
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    [Route("products/not-found")]
    public IActionResult NotFoundProduct()
    {
        Response.StatusCode = 404;
        return View();
    }
}
