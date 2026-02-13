using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using POSSystem.Models;
using POSSystem.Repositories;
using Rotativa.AspNetCore;

[Authorize(Roles = "Cashier")]
public class SaleController : Controller
{
    private readonly IProductRepository _productRepository;
    private readonly ISaleRepository _saleRepository;
    private const string SessionCartKey = "Cart";

    public SaleController(IProductRepository productRepository, ISaleRepository saleRepository)
    {
        _productRepository = productRepository;
        _saleRepository = saleRepository;
    }

    public IActionResult Index(string search)
    {
        var products = _productRepository.GetAllActiveProducts();

        if (!string.IsNullOrEmpty(search))
        {
            products = products
                .Where(p => p.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                            p.Category.Name.Contains(search, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey) ?? new List<CartItem>();

        ViewBag.Cart = cart;
        ViewBag.TotalAmount = cart.Sum(c => c.Quantity * c.Price);

        return View(products);
    }

    [HttpPost]
    public IActionResult AddToCart(int productId, int quantity)
    {
        var product = _productRepository.GetById(productId);
        if (product == null) return NotFound();

        if (quantity > product.StockQty)
        {
            TempData["Error"] = "Insufficient stock!";
            return RedirectToAction("Index");
        }

        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey) ?? new List<CartItem>();
        var existing = cart.FirstOrDefault(c => c.ProductId == productId);

        if (existing != null)
        {
            existing.Quantity += quantity;
        }
        else
        {
            cart.Add(new CartItem
            {
                ProductId = product.ProductId,
                ProductName = product.Name,
                Price = product.Price,
                Quantity = quantity
            });
        }

        HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult UpdateCart(int productId, int quantity)
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey) ?? new List<CartItem>();
        var item = cart.FirstOrDefault(c => c.ProductId == productId);

        if (item != null)
        {
            if (quantity <= 0)
                cart.Remove(item);
            else
                item.Quantity = quantity;
        }

        HttpContext.Session.SetObjectAsJson(SessionCartKey, cart);
        return RedirectToAction("Index");
    }

    [HttpPost]
    public IActionResult Checkout()
    {
        var cart = HttpContext.Session.GetObjectFromJson<List<CartItem>>(SessionCartKey);
        if (cart == null || cart.Count == 0)
        {
            TempData["Error"] = "Cart is empty.";
            return RedirectToAction("Index");
        }

        try
        {
            // Validate stock
            foreach (var item in cart)
            {
                var product = _productRepository.GetById(item.ProductId);
                if (product == null)
                {
                    TempData["Error"] = "Product not found.";
                    return RedirectToAction("Index");
                }
                if (item.Quantity > product.StockQty)
                {
                    TempData["Error"] = $"Insufficient stock for {product.Name}";
                    return RedirectToAction("Index");
                }
            }

            // Create sale
            var sale = new Sale
            {
                InvoiceNo = GenerateInvoiceNo(),
                SaleDate = DateTime.Now,
                TotalAmount = cart.Sum(x => x.Price * x.Quantity),
                UserId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value,
                SaleItems = new List<SaleItem>()
            };

            // Deduct stock + add sale items
            foreach (var item in cart)
            {
                var product = _productRepository.GetById(item.ProductId);

                // Deduct stock
                product.StockQty -= item.Quantity;
                _productRepository.Update(product);

                sale.SaleItems.Add(new SaleItem
                {
                    ProductId = product.ProductId,
                    Quantity = item.Quantity,
                    Price = item.Price
                });
            }

            // Save sale
            _saleRepository.Add(sale);
            _saleRepository.Save();

            // Clear cart
            HttpContext.Session.Remove(SessionCartKey);

            TempData["Success"] = "Checkout completed successfully!";
            return RedirectToAction("Invoice", new { id = sale.SaleId });
        }
        catch
        {
            TempData["Error"] = "Checkout failed.";
            return RedirectToAction("Index");
        }
    }

    private string GenerateInvoiceNo()
    {
        return "INV-" + DateTime.Now.ToString("yyyyMMddHHmmss");
    }

    public IActionResult Invoice(int id)
    {
        var sale = _saleRepository.GetByIdWithItems(id);
        if (sale == null) return NotFound();
        return View(sale);
    }

    public IActionResult DownloadInvoice(int id)
    {
        return new ViewAsPdf("Invoice", id)
        {
            FileName = "Invoice_" + id + ".pdf"
        };
    }
}
