// Services/ProductService.cs
using WebApplication1.Models;
using WebApplication1.Interfaces;

namespace WebApplication1.Services;

public class ProductService : IProductService 
{
    private List<Product> _products = new List<Product>
    {
        new Product { Id = 1, Name = "Laptop", Price = 999.99m },
        new Product { Id = 2, Name = "Mouse", Price = 25.50m },
        new Product { Id = 3, Name = "Keyboard", Price = 75.00m }
    };

    public List<Product> GetAll() => _products;

    public Product GetById(int id) => _products.FirstOrDefault(p => p.Id == id)!;

    public void Add(Product product) => _products.Add(product);
}