using Domain.Entities;

namespace BLL.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync();
    Task<Product?> GetProductByIdAsync(int id);
    Task UpdateAsync(Product p);
    Task CreateAsync(Product p);
    Task DeleteAsync(int id);
    Task<List<Product>> GetAllByNameAsync(string name);
}
