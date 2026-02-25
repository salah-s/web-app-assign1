// Controllers/ProductsController.cs
using Microsoft.AspNetCore.Mvc;
using WebApplication1.Models;
using WebApplication1.Interfaces;

namespace WebApplication1.Controllers;

public class ProductsController : Controller 
{
    private readonly IProductService _service;

    // The "Manager" (Program.cs) sends the "Worker" (Service) here
    public ProductsController(IProductService service) 
    {
        _service = service;
    }

    public IActionResult Index() 
    {
        var data = _service.GetAll();
        return View(data); 
    }

    public IActionResult Details(int id) 
    {
        var item = _service.GetById(id);
        return View(item); // Ensure you have a Details.cshtml!
    }

    // A simple endpoint that returns text
    public string Status() => "Product Service is Online";
}