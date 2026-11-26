//3. Handle IndexOutOfRangeException

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment4
{
    internal class IORangeException
    {

        static void Main()          
        {
            int[] numbers = { 10, 20, 30, 40, 50 };

            try
            {
                Console.Write("Enter index (0-4): ");
                int index = Convert.ToInt32(Console.ReadLine());

                Console.WriteLine("Value = " + numbers[index]);
            }
            catch (IndexOutOfRangeException)
            {
                Console.WriteLine("Error: Index must be between 0 and 4.");
            }
        }
    }
}

