using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using POSSystem.Models;
using POSSystem.Repositories;

[Authorize(Roles = "Admin")]
public class ProductsController : Controller
{
    private readonly IProductRepository _productRepo;
    private readonly ICategoryRepository _categoryRepo;

    public ProductsController(IProductRepository productRepo, ICategoryRepository categoryRepo)
    {
        _productRepo = productRepo;
        _categoryRepo = categoryRepo;
    }

    // GET: Products
    public IActionResult Index()
    {
        var products = _productRepo.GetAll();
        return View(products);
    }

    // GET: Products/Create
    public IActionResult Create()
    {
        ViewBag.CategoryId = new SelectList(
      _categoryRepo.GetActiveCategories(),
      "CategoryId",
      "Name"
  );
        return View();
    }

    // POST: Products/Create
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Create(Product product)
    {
        if (!ModelState.IsValid)
        {
            foreach (var state in ModelState.Values)
            {
                foreach (var error in state.Errors)
                {
                    ModelState.AddModelError("", error.ErrorMessage);
                }
            }
        }
        if (ModelState.IsValid)
        {
            _productRepo.Add(product);
            _productRepo.Save();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CategoryId = new SelectList(_categoryRepo.GetActiveCategories(), "CategoryId", "Name", product.CategoryId);
        return View(product);
    }

    // GET: Products/Edit/5
    public IActionResult Edit(int? id)
    {
        if (id == null) return NotFound();

        var product = _productRepo.GetById(id.Value);
        if (product == null) return NotFound();

        ViewBag.CategoryId = new SelectList(_categoryRepo.GetActiveCategories(), "CategoryId", "Name", product.CategoryId);
        return View(product);
    }

    // POST: Products/Edit/5
    [HttpPost]
    [ValidateAntiForgeryToken]
    public IActionResult Edit(int id, Product product)
    {
        if (id != product.ProductId) return NotFound();

        if (ModelState.IsValid)
        {
            _productRepo.Update(product);
            _productRepo.Save();
            return RedirectToAction(nameof(Index));
        }

        ViewBag.CategoryId = new SelectList(_categoryRepo.GetActiveCategories(), "CategoryId", "Name", product.CategoryId);
        return View(product);
    }

    // GET: Products/Delete/5
    public IActionResult Delete(int? id)
    {
        if (id == null) return NotFound();

        var product = _productRepo.GetById(id.Value);
        if (product == null) return NotFound();

        return View(product);
    }

    // POST: Products/Delete/5
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public IActionResult DeleteConfirmed(int id)
    {
        _productRepo.Delete(id);
        _productRepo.Save();
        return RedirectToAction(nameof(Index));
    }
}
