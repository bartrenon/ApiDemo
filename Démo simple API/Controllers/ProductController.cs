using BLL.Interfaces;
using Démo_simple_API.DTO.Products;
using Démo_simple_API.Mapper;
using Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Démo_simple_API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductService _productService;

    public ProductsController(IProductService productService)
    {
        _productService = productService;
    }

    [HttpGet]
    public async Task<ActionResult<List<FullProduct>>> GetAll()
    {
        List<Product> products = await _productService.GetAllProductsAsync();

        List<FullProduct> results = new List<FullProduct>();

        foreach (Product product in products) 
        {
            results.Add(MappingProductType.ToFullProduct(product));
        }

        return Ok(results);
    }

    [HttpGet("search")]
    public async Task<ActionResult<List<FullProduct>>> GetByName(string name)
    {
        List<Product> products = await _productService.GetAllByNameAsync(name);

        if (products is null)
        {
            return NotFound("Aucun produit trouver pour cette recherche!");
        }

        List<FullProduct> results = new List<FullProduct>();

        foreach (Product product in products)
        {
            results.Add(MappingProductType.ToFullProduct(product));
        }

        return Ok(results);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<FullProduct>> GetById(int id)
    {
        Product? product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound("Produit non trouvé");
        }

        FullProduct result = MappingProductType.ToFullProduct(product);

        return Ok(result);

    }


    [HttpPost]
    public async Task<ActionResult> Create(InfoProduct p)
    {
        if (p is null) 
        {
            return BadRequest("L'objet ne peut pas être null");
        }

        Product product = MappingProductType.ToProduct(p);
        await _productService.CreateAsync(product);

        return Created("", p);
    }



    [HttpPut("{id}")]
    public async Task<ActionResult> Update(InfoProduct p, int id)
    {
        if (p is not null && id >= 0 ) 
        {
            Product product = MappingProductType.ToProduct(p);

            product.Id = id;

            await _productService.UpdateAsync(product);
            return NoContent();

        }

        return BadRequest("L'objet ne peut pas etre null");
        
    }

    
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(int id)
    {
        if(id > 0) 
        {
            await _productService.DeleteAsync(id);
            return NoContent();
        }


        return BadRequest("L'id na pas une valeur valide");
    }
}
