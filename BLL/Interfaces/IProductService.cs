using Domain.Entities;

namespace BLL.Interfaces;

public interface IProductService
{
    Task<List<Product>> GetAllProductsAsync(int pageNumber, int pageSize);
    Task<Product> GetProductByIdAsync(int id);
    Task UpdateAsync(Product p);
    Task<int> CreateAsync(Product p);
    Task DeleteAsync(int id);
    Task<List<Product>> GetAllByNameAsync(string name);
}
