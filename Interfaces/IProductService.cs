// Interfaces/IProductService.cs
using WebApplication1.Models;
namespace WebApplication1.Interfaces; // Ensure the 'I' is capitalized
public interface IProductService {
    List<Product> GetAll();
    Product GetById(int id);
    void Add(Product product);
}