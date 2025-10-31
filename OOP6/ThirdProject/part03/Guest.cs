using OOP6.ThirdProject.Part01;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP6.ThirdProject.part03
{
    internal class Guest : User
    {
        public override Discount? GetDiscount()
        {
            Console.WriteLine("Guests do not receive any discounts.");
            return null;
        }
    }
}
