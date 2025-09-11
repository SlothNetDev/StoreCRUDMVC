using Microsoft.EntityFrameworkCore;
using StoresApp.Models;

namespace StoresApp.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> option) : DbContext(option)
{
     public virtual DbSet<ProductModel> Products { get; set; }

     protected override void OnModelCreating(ModelBuilder modelBuilder)
     {
          modelBuilder.Entity<ProductModel>(entity =>
          {
               entity.Property(x => x.Name)
                    .IsRequired()
                    .HasMaxLength(120);
               entity.Property(x => x.Description)
                    .HasMaxLength(1000);

               entity.Property(x => x.Price)
                    .HasPrecision(18, 2)
                    .IsRequired();

               entity.Property(x => x.ImagePath)
                    .HasMaxLength(1024)
                    .IsRequired();

          });
     }
};