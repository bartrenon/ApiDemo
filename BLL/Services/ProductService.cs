using BLL.Interfaces;
using DAL.Interfaces;
using Domain.Entities;

namespace BLL.Services;

public class ProductService : IProductService
{
    private readonly IProductRepository _productRepository;

    public ProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task CreateAsync(Product p)
    {
        await _productRepository.CreateAsync(p);
    }

    public async Task DeleteAsync(int id)
    {
       await  _productRepository.DeleteAsync(id);
    }

    public async Task<List<Product>> GetAllByNameAsync(string name)
    {
       return await _productRepository.GetAllByNameAsync(name);
    }

    public async Task<List<Product>> GetAllProductsAsync()
    {
        
        return await _productRepository.GetAllAsync();
    }

    public async Task<Product?> GetProductByIdAsync(int id)
    {
        return await _productRepository.GetByIdAsync(id);
    }

    public async Task UpdateAsync(Product p)
    {
        await _productRepository.UpdateAsync(p);
    }


}
