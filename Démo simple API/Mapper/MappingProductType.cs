using Démo_simple_API.DTO.Products;
using Domain.Entities;

namespace Démo_simple_API.Mapper;

public class MappingProductType
{
    public static Product ToProductWithId(FullProduct dto)
    {
        return new Product
        {
            Id = dto.Id,
            Name = dto.Name,
            Price = dto.Price
        };
    }

    public static FullProduct ToFullProduct(Product product)
    {
        return new FullProduct
        {
            Id = product.Id,
            Name = product.Name,
            Price = product.Price
        };
    }

    public static Product ToProduct(InfoProduct dto)
    {
        return new Product
        {
            Name = dto.Name,
            Price = dto.Price
        };
    }

}
