using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace P02_SalesDatabase.Models
{
    public class Product
        {
            public int ProductId { get; set; }

            public string Name { get; set; } = null!;

            public double Quantity { get; set; }

            public decimal Price { get; set; }

            public string Description { get; set; } = "No description";

            public ICollection<Sale> Sales { get; set; } = new HashSet<Sale>();
        }
}
