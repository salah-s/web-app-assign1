// Interfaces/IProductService.cs
using WebApplication1.Models;
public interface IProductService {
    List<Product> GetAll();
    Product GetById(int id);
    void Add(Product product);
}