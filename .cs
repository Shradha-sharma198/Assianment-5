
//4
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment4
{
    internal class Program
    {
        static void Main(string[] args)
        {
            using System;

class Program
        {
            static void Main()
            {
                try
                {
                    Console.Write("Enter first number: ");
                    int a = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    int b = Convert.ToInt32(Console.ReadLine());

                    Console.WriteLine("Result = " + (a / b));
                }
                catch (FormatException)
                {
                    Console.WriteLine("Error: Invalid numeric input.");
                }
                catch (DivideByZeroException)
                {
                    Console.WriteLine("Error: Cannot divide by zero.");
                }
                catch (Exception)
                {
                    Console.WriteLine("Error: An unexpected error occurred.");
                }
            }
        }
    }
    }
}
