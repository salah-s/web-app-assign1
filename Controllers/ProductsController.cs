using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;

public class ProductsController : Controller {
    // 1. Endpoint: List all products (GET /Products)
    public IActionResult Index() {
        var products = new List<Product> { new Product { Id = 1, Name = "Laptop", Price = 1000 } };
        return View(products); 
    }

    // 2. Endpoint: View details (GET /Products/Details/1)
    public IActionResult Details(int id) {
        return Content($"Viewing product ID: {id}");
    }

    // 3. Endpoint: Create form (GET /Products/Create)
    public IActionResult Create() {
        return View();
    }

}