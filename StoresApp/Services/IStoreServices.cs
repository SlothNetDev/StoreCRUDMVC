using StoresApp.Models;
using StoresApp.Models.Dto;

namespace StoresApp.Services;

public interface IStoreServices
{
    Task<IEnumerable<ResponseDto>> GetAllProductsAsync();
    Task<ResponseDto> GetProductId(int productId);
    Task AddAsync(CreateDto product);
    Task UpdateAsync(UpdateDto product);
    Task DeleteAsync(int id);
}