using System.ComponentModel.DataAnnotations;

namespace StoresApp.Models.Dto;

public record CreateDto
{
    [Required(ErrorMessage = "Product Name is required")]
    public string Name { get; init; } = string.Empty;
    
    [Required(ErrorMessage = "Product Description is required")]
    public string Description { get; init; } = string.Empty;

    [Required(ErrorMessage = "Product Price is required")]
    public decimal Price { get; init; }
    
    [StringLength(2048, ErrorMessage = "Image Url Cannot be longer than 2048 characters")]
    public string ImagePath { get; init; } = string.Empty;
    
    public IFormFile?  ImageFile { get; init; }
}