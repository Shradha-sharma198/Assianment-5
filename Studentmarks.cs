// 6. Student marks for 5 subjects

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment5
{
    internal class Studentmarks
    {
        static void Main()
        {
            try
            {
                int total = 0;

                for (int i = 1; i <= 5; i++)
                {
                    Console.Write("Enter marks for subject " + i + ": ");
                    int marks = Convert.ToInt32(Console.ReadLine());

                    if (marks < 0 || marks > 100)
                        throw new Exception("Marks must be between 0 and 100.");

                    total += marks;
                }

                Console.WriteLine("Total Marks = " + total);
                Console.WriteLine("Percentage = " + (total / 5.0));
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter numeric marks.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }

    }
}
