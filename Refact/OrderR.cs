using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Refact
{
    public record OrderR(int Id, ProductR Product, int Quantity);

}
