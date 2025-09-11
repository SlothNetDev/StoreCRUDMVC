using StoresApp.Models;

namespace StoresApp.Services;

public interface IStoreServices
{
    Task<IEnumerable<ProductModel>> GetAllProductsAsync();
    Task<ProductModel?> GetCategoryId(int categoryId);
    Task AddAsync(ProductModel product, IFormFile? imagefile);
    Task UpdateAsync(ProductModel product, IFormFile? imagefile);
    Task DeleteAsync(int id);
}