using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using OOP6.ThirdProject.Part01;

namespace OOP6.ThirdProject.part02
{
    internal class BuyOneGetOneDiscount : Discount
    {
        public override decimal CalculateDiscount(decimal price, int quantity)
        {
            return price / 2 * (quantity / 2);

        }
    }
}
