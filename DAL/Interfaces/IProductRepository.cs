using Domain.Entities;

namespace DAL.Interfaces;

public interface IProductRepository
{
    Task<List<Product>> GetAllAsync(int pageNumber, int pageSize);
    Task<Product?> GetByIdAsync(int id);
    Task<bool> UpdateAsync(Product p );
    Task<int> CreateAsync(Product p);
    Task<bool> DeleteAsync(int id);
    Task<List<Product>> GetAllByNameAsync(string name);
}
