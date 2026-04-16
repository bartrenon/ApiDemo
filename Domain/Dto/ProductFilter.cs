using System.ComponentModel.DataAnnotations;

namespace Domain.Dto;

public class ProductFilter
{
    [Range(0.01, 999999, ErrorMessage = "Le prix minimum doit être supérieur à 0.")]
    public decimal? MinPrice { get; set; }

    [Range(0.01, 999999, ErrorMessage = "Le prix maximum doit être supérieur à 0.")]
    public decimal? MaxPrice { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "PageNumber doit être supérieur ou égal à 1.")]
    public int PageNumber { get; set; } = 1;

    [Range(1, 100, ErrorMessage = "PageSize doit être entre 1 et 100.")]
    public int PageSize { get; set; } = 10;
}
