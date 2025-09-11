namespace StoresApp.Models.Dto;

public record ResponseDto(
    int Id,
    string Name ,
    string Description,
    decimal Price ,
    string ImagePath
    )
{
    public ResponseDto(ProductModel model) : this (
        model.Id,
        model.Name,
        model.Description,
        model.Price,
        model.ImagePath
        )
    {
       
        
    }
}