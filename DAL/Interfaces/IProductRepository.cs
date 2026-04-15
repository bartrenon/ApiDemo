using Domain.Entities;

namespace DAL.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync();
    Task<Product?> GetByIdAsync(int id);
    Task UpdateAsync(Product p );
    Task CreateAsync(Product p);
    Task DeleteAsync(int id);
    Task<List<Product>> GetAllByNameAsync(string name);
}
