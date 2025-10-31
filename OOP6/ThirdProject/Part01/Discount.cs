using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP6.ThirdProject.Part01
{
    internal abstract class Discount
    {
        string? Name { get; set; }
        public abstract decimal CalculateDiscount(decimal price, int quantity);

    }
}
