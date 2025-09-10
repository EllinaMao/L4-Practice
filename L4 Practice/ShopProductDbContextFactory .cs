using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_Practice
{
    public class ShopProductDbContextFactory : IDesignTimeDbContextFactory<ShopProductDbContext>
    {
        public ShopProductDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ShopProductDbContext>();
            optionsBuilder.UseSqlServer(
                "Server=DESKTOP-BDMPPLC\\SQLEXPRESS;Database=Shop;Trusted_Connection=True;TrustServerCertificate=True;"
            );

            return new ShopProductDbContext(optionsBuilder.Options);
        }
    }
}