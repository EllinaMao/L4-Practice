using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_Practice
{
    public class Shop
    {
        public int Id { get; set; }
        public string Name { get; set; }
        // Many-to-many
        public List<ShopProduct> ShopProducts { get; set; } = new();
    }
}
