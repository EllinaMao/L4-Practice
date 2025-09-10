using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_Practice
{
    public class ShopProductDbContext : DbContext
    {
        public DbSet<Shop> Shops { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ShopProduct> ShopProducts { get; set; }
        public DbSet<ProductAddition> ProductAdditions { get; set; }
        public DbSet<Category> Categories { get; set; }

        public ShopProductDbContext(DbContextOptions<ShopProductDbContext> options)
            : base(options)
        { }

        /// <summary>
        /// Делаем настройки Fluent Api
        /// </summary>
        /// <param name="modelBuilder"></param>
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // composite key
            modelBuilder.Entity<ShopProduct>()
                .HasKey(sp => new { sp.ShopId, sp.ProductId });

            modelBuilder.Entity<ShopProduct>()
                .HasOne(sp => sp.Shop)
                .WithMany(s => s.ShopProducts)   
                .HasForeignKey(sp => sp.ShopId);

            modelBuilder.Entity<ShopProduct>()
                .HasOne(sp => sp.Product)
                .WithMany(p => p.ShopProducts)   
                .HasForeignKey(sp => sp.ProductId);

            // one-to-one Product <-> ProductAddition
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Addition)
                .WithOne(pa => pa.Product)
                .HasForeignKey<ProductAddition>(pa => pa.Id);

            // one-to-many Category -> Products 
            modelBuilder.Entity<Product>()
                .HasOne(p => p.Categ)
                .WithMany() 
                .HasForeignKey(p => p.CategoryId);
        }
    }
}
