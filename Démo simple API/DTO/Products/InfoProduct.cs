using System.ComponentModel.DataAnnotations;

namespace Démo_simple_API.DTO.Products;

public class InfoProduct
{
    [Required(ErrorMessage = "Le nom est obligatoire.")]
    [StringLength(100, ErrorMessage = "Le nom ne peut pas dépasser 100 caractères.")]
    public string Name { get; set; } = "";

    [Range(0.01, 999999, ErrorMessage = "Le prix doit être supérieur à 0.")]
    public decimal Price { get; set; }
}
