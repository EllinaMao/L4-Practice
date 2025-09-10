using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace L4_Practice
{
/// <summary>
///для клиента
/// </summary>

public class ProductAddition
    {
        [Key, ForeignKey("Product")]
        public int Id { get; set; }// PK + FK на Product
        public string Name { get; set; }
        public string Description { get; set; }
        public string Picture { get; set; }

        public Product Product { get; set; } // навигация

    }
}
