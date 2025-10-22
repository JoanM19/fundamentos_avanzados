using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refact
{
    public class Order
    {
        public int Id { get; set; }
        public Product Product { get; set; } = new Product();
        public int Quantity { get; set; }

    }
}
