using StoresApp.Models;
using StoresApp.Repostitory;

namespace StoresApp.Services;

public class StoreService(
    IStoreRepository repo,
    IWebHostEnvironment env) : IStoreServices
{
    //Image
    private string SaveIMage(IFormFile? imageFile)
    {
        if(imageFile is null) return string.Empty;
        
        var uploadDir = Path.Combine(env.WebRootPath, "images");
        if(!Directory.Exists(uploadDir)) 
            Directory.CreateDirectory(uploadDir);

        var fileName = Guid.NewGuid() + Path.GetExtension(imageFile.FileName);
        var filepath = Path.Combine(uploadDir, fileName);
        
        using (var stream = new FileStream(filepath, FileMode.Create))
        {
            imageFile.CopyTo(stream);
        }
        return filepath;
    }
    
    public async Task<IEnumerable<ProductModel>> GetAllProductsAsync() =>  await repo.GetAllProductsAsync();

    public async Task<ProductModel?>GetCategoryId(int categoryId) => await repo.GetProductById(categoryId);

    public async Task AddAsync(ProductModel product, IFormFile? imagefile)
    {
        product.ImagePath = SaveIMage(imagefile);
        await repo.AddProductAsync(product);
        await repo.SaveAsync();
    }

    public async Task UpdateAsync(ProductModel product, IFormFile? imagefile)
    {
        if(imagefile is not null)
            product.ImagePath = SaveIMage(imagefile);
        
        await repo.UpdateProductAsync(product);
        await repo.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await repo.GetProductById(id);
        if(product is null) return;
        
        var filepath = Path.Combine(env.WebRootPath, "images", product.ImagePath ?? "");
        if(File.Exists(filepath))
            File.Delete(filepath);
        
        await repo.DeleteProductAsync(product);
        await repo.SaveAsync();
    }
}