using OOP6.FirstProject;
using System.Collections.Immutable;

namespace OOP6
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region first project
            //3
            FirstProject._3DPoint p1, p2;
            //double x, y, z; bool xValid, yValid, zValid;
            //do
            //{
            //    Console.WriteLine("Enter coordinates for Point 1:");
            //    xValid = double.TryParse(Console.ReadLine(), out x);
            //    yValid = double.TryParse(Console.ReadLine(), out y);
            //    zValid = double.TryParse(Console.ReadLine(), out z);
            //} while (!(xValid || yValid || zValid));
            //p1 = new FirstProject._3DPoint(x, y, z);
            //do
            //{
            //    Console.WriteLine("Enter coordinates for Point 2:");
            //    xValid = double.TryParse(Console.ReadLine(), out x);
            //    yValid = double.TryParse(Console.ReadLine(), out y);
            //    zValid = double.TryParse(Console.ReadLine(), out z);
            //} while (!(xValid || yValid || zValid));

            //p2 = new FirstProject._3DPoint(x, y, z);
            //Console.WriteLine("Point 1: " + p1);
            //Console.WriteLine("Point 2: " + p2);
            ////4
            //Console.WriteLine(p1 == p2);//does not work proberly => overload operator ==
            ////5
            //_3DPoint[]Points = new _3DPoint[]
            //{ 
            //    new _3DPoint(1,2,3),
            //    new _3DPoint(4,5,6),
            //    new _3DPoint(7,8,9)
            //};
            //Points.Sort(); //does not work properly => implement IComparable
            //Array.Sort(Points);
            //foreach (var point in Points)
            //{
            //    Console.WriteLine(point);
            //}
            //6
            //p1 = new _3DPoint(1, 2, 3);
            //p2 = (FirstProject._3DPoint)p1.Clone();
            //Console.WriteLine($"Point 1: {p1}" + p1.GetHashCode());
            //Console.WriteLine($"Point 2: {p2}" + p2.GetHashCode());

            #endregion
            #region second project
            //int x = 5, y = 10;
            //Console.WriteLine($"Addition: {SecondProject.Maths.Add(x, y)}");
            //Console.WriteLine($"Subtraction: {SecondProject.Maths.Subtract(x, y)}");
            //Console.WriteLine($"Multiplication: {SecondProject.Maths.Multiply(x, y)}");
            //Console.WriteLine($"Division: {SecondProject.Maths.Divide(x, y)}");

            #endregion
            #region third project
            Console.WriteLine("Select user type:  Regular User , Guest User , Premium ");
            string? userType = Console.ReadLine();
            ThirdProject.part03.User? user;
            switch(userType?.ToLower())
            {
                case "regular user":
                    user = new ThirdProject.part03.Regular();
                    break;
                case "guest user":
                    user = new ThirdProject.part03.Guest();
                    break;
                case "premium":
                    user = new ThirdProject.part03.Premium();
                    break;
                default:
                    Console.WriteLine("Invalid user type selected.");
                    return;
            }
            Console.WriteLine("Enter product details: \n price:");
            decimal.TryParse(Console.ReadLine(), out decimal price);
            Console.WriteLine(" quantity:");
            int.TryParse(Console.ReadLine(), out int quantity);

            ThirdProject.Part01.Discount? discount = user.GetDiscount();
            if (discount != null)
            {
                decimal discountAmount = discount.CalculateDiscount(price, quantity);
                Console.WriteLine($"Discount Amount: {discountAmount:C}");
                Console.WriteLine($"Total Price after Discount: {(price * quantity) - discountAmount:C}");
            }
            else
            {
                Console.WriteLine($"Total Price: {(price * quantity):C}");
            }


            #endregion


        }
    }
}
