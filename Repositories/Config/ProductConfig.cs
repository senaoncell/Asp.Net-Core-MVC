using Entities.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Repositories.Config
{
    public class ProductConfig : IEntityTypeConfiguration<Product>
    {
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.HasKey(p => p.ProductId);
            builder.Property(p => p.ProductName).IsRequired();
            builder.Property(p => p.Price).IsRequired();
            
            builder.HasData(
                new Product() { ProductId = 1,  ImageUrl="/images/1.jpg", CategoryId=2, ProductName = "Computer", Price = 25_000, ShowCase =false},
                new Product() { ProductId = 2,  ImageUrl="/images/2.jpg", CategoryId=2, ProductName = "Keyboard", Price = 1_000, ShowCase =false},
                new Product() { ProductId = 3,  ImageUrl="/images/3.jpg", CategoryId=2, ProductName = "Mouse", Price = 750, ShowCase =false},
                new Product() { ProductId = 4,  ImageUrl="/images/4.jpg", CategoryId=2, ProductName = "Monitor", Price = 11_500, ShowCase =false},
                new Product() { ProductId = 5,  ImageUrl="/images/5.jpg", CategoryId=2, ProductName = "Telephone", Price = 20_000, ShowCase =false},
                new Product() { ProductId = 6,  ImageUrl="/images/6.jpg", CategoryId=1, ProductName = "Polyanna", Price = 90, ShowCase =false},
                new Product() { ProductId = 7,  ImageUrl="/images/7.jpg", CategoryId=1, ProductName = "The Little Prince", Price = 200, ShowCase =false},
                new Product() { ProductId = 8,  ImageUrl="/images/8.jpg", CategoryId=1, ProductName = "Sherlock Holmes", Price = 150, ShowCase =false},
                new Product() { ProductId = 9,  ImageUrl="/images/9.jpg", CategoryId=1, ProductName = "Tom Sawyer", Price = 80, ShowCase =false}
            );
        }
    }
}