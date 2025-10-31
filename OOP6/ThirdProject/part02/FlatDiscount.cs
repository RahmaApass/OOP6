using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP6.ThirdProject.Part01;

namespace OOP6.ThirdProject.part02
{
    internal class FlatDiscount : Discount
    {
        public decimal Amount { get; set; }

        public FlatDiscount(decimal amount)
        {
            Amount = amount;
        }
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return Amount * Math.Min(quantity, 1);
        }
    }
    
    
}
