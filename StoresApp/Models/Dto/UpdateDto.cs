using System.ComponentModel.DataAnnotations;

namespace StoresApp.Models.Dto;

public record UpdateDto
{
    [Required(ErrorMessage = "Id is required")]
    public int Id { get; init; }
    
    [StringLength(120)]
    [Required(ErrorMessage = "Product Name is required")]
    public string Name { get; init; } = string.Empty;

    [StringLength(1000)]
    public string Description { get; init; } = string.Empty;
    
    [Required(ErrorMessage = "Price is required")]
    public decimal Price { get; init; }

    // Store image file name (not full path!)
    public string ImagePath { get; init; } = string.Empty;
    
    public IFormFile?  ImageFile { get; init; }
}