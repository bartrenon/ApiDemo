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

    public async Task<int> CreateAsync(Product p)
    {
        if (p == null) 
        {
            throw new ArgumentNullException(nameof(p));
        }

        if (string.IsNullOrWhiteSpace(p.Name) && decimal.IsNegative(p.Price)) 
        {
            throw new ArgumentException("Un ou plusieur champ sont invalides");
        }

       return await _productRepository.CreateAsync(p);
    }

    public async Task DeleteAsync(int id)
    {
        bool deleted =  await _productRepository.DeleteAsync(id);

        if (!deleted)
        {
            throw new KeyNotFoundException("Produit introuvable");
        }
    }

    public async Task<List<Product>> GetAllByNameAsync(string name)
    {
       return await _productRepository.GetAllByNameAsync(name);
    }

    public async Task<List<Product>> GetAllProductsAsync(int pageNumber, int pageSize)
    {
        
        return await _productRepository.GetAllAsync(pageNumber, pageSize);
    }

    public async Task<Product> GetProductByIdAsync(int id)
    {
        Product? product = await _productRepository.GetByIdAsync(id);

        if (product == null)
        {
            throw new ArgumentException("Produit introuvable");
        }

        return product;
    }

    public async Task UpdateAsync(Product p)
    {
        if (p == null) 
        {
            throw new ArgumentNullException(nameof(p));
        }

        if (string.IsNullOrWhiteSpace(p.Name) && decimal.IsNegative(p.Price))
        {
            throw new ArgumentException("Un ou plusieur champ sont invalides");
        }

        bool updated = await _productRepository.UpdateAsync(p);

        if (!updated)
        {
            throw new KeyNotFoundException("Produit introuvable");
        }
    }


}
