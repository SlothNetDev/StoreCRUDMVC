using StoresApp.Models;

namespace StoresApp.Repostitory;

public interface IStoreRepository
{
    Task<IEnumerable<ProductModel>> GetAllProductsAsync();
    Task<ProductModel?> GetProductById(int id);
    Task AddProductAsync(ProductModel product);
    Task UpdateProductAsync(ProductModel product);
    Task DeleteProductAsync(ProductModel product);
    Task SaveAsync();
}