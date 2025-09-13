using Microsoft.EntityFrameworkCore;
using StoresApp.Data;
using StoresApp.Models;
using StoresApp.Models.Dto;

namespace StoresApp.Repostitory;

public class StoreRepository(ApplicationDbContext _context) : IStoreRepository
{
    public async Task<IEnumerable<ProductModel>> GetAllProductsAsync() => await _context.Products.ToListAsync();

    public async Task<ProductModel?> GetProductById(int id) => await _context.Products.FindAsync(id);

    public async Task AddProductAsync(ProductModel product) => await _context.Products.AddAsync(product);
    
    public Task UpdateProductAsync(ProductModel product)
    {
        _context.Products.Update(product);
        return Task.CompletedTask;
    }

    public Task DeleteProductAsync(ProductModel product)
    {
        _context.Products.Remove(product);
        return Task.CompletedTask;
    }

    public async Task SaveAsync() =>  await _context.SaveChangesAsync();
}