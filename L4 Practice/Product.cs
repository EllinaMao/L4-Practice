using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_Practice
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Price { get; set; }

        // навигация через промежуточную сущность
        public List<ShopProduct> ShopProducts { get; set; } = new();

        // category
        public int CategoryId { get; set; }
        public Category Categ { get; set; }

        // one-to-one addition 
        public ProductAddition Addition { get; set; } = new();


    }
}
