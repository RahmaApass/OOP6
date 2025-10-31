using OOP6.ThirdProject.Part01;
using OOP6.ThirdProject.part02;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OOP6.ThirdProject.part03
{
    internal class Premium : User
    {
        public override Discount? GetDiscount()
        {
            return new FlatDiscount(100);
        }
    }
}
