using StoresApp.Models;
using StoresApp.Models.Dto;
using StoresApp.Repostitory;

namespace StoresApp.Services;

public class StoreService(
    IStoreRepository repo,
    IWebHostEnvironment env) : IStoreServices
{

    public async Task<IEnumerable<ResponseDto>> GetAllProductsAsync()
    {
        var getProducts = await repo.GetAllProductsAsync();

        var productModels = getProducts.ToList();
        var product = productModels
            .Select(p => new ResponseDto(
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.ImagePath))
            .ToList();
        
        return product;
    }

    public async Task<ResponseDto> GetProductId(int productId)
    {
        if (productId == 0 || productId < 0)
            return null;
        
        var product = await repo.GetProductById(productId);
        
        var productCreated = new ResponseDto(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.ImagePath);
        
        return productCreated;
    }

    public async Task AddAsync(CreateDto request)
    {
        string? imageUrl = null;

        if (request.ImageFile is not null)
        {
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var fileName = Path.GetFileNameWithoutExtension(request.ImageFile.FileName);
            var extension = Path.GetExtension(request.ImageFile.FileName);
            var newFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(dir, newFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await request.ImageFile.CopyToAsync(stream);
            }

            imageUrl = $"/images/{newFileName}";
        }
        
        var createProduct = new ProductModel
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            ImagePath = imageUrl
        };

        await repo.AddProductAsync(createProduct);
        await repo.SaveAsync();
    }

    public async Task UpdateAsync(UpdateDto product)
    {
        var getProduct = await repo.GetProductById(product.Id);
        
        getProduct.Name = product.Name ?? string.Empty;
        getProduct.Description = product.Description  ?? string.Empty;
        getProduct.Price = product.Price;
        getProduct.ImagePath = product.ImagePath;
        
        if (product.ImageFile != null)
        {
            // Save new image
            var dir = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images");
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var fileName = Path.GetFileNameWithoutExtension(product.ImageFile.FileName);
            var extension = Path.GetExtension(product.ImageFile.FileName);
            var newFileName = $"{fileName}_{Guid.NewGuid()}{extension}";
            var filePath = Path.Combine(dir, newFileName);

            using (var stream = new FileStream(filePath, FileMode.Create))
            {
                await product.ImageFile.CopyToAsync(stream);
            }

            // optionally: delete old file
            if (!string.IsNullOrEmpty(product.ImagePath))
            {
                var oldPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", product.ImagePath.TrimStart('/'));
                if (File.Exists(oldPath))
                    File.Delete(oldPath);
            }

            getProduct.ImagePath = $"/images/{newFileName}";
        }

        await repo.UpdateProductAsync(getProduct);
        await repo.SaveAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var product = await repo.GetProductById(id);
        if(product is null) return;
        
        var relativePath = product.ImagePath?.Replace("/images/", "");
        if (!string.IsNullOrEmpty(relativePath))
        {
            var filepath = Path.Combine(env.WebRootPath, "images", relativePath);
            if (File.Exists(filepath))
                File.Delete(filepath);
        }
        await repo.DeleteProductAsync(product);
        await repo.SaveAsync();
    }
}