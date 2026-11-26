//2. Handle FormatException
using System;
namespace Assingment5
{
    internal class Handle_FormatException
    {
        static void Main()
        {
            try
            {
                Console.Write("Enter an integer: ");
                int n = Convert.ToInt32(Console.ReadLine());
                Console.WriteLine("You entered: " + n);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a numeric value.");
            }
        }
    }
}

