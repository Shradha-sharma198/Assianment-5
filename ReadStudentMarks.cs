//10. Write a C# program to read a text file containing student marks and calculate the total,
//average, highest, and lowest marks. Handle FileNotFoundException and other possible
//exceptions appropriately.

using System;

using System.IO;


namespace Assingment4
{
    internal class ReadStudentMarks
    
    {
        static void Main()
        {
            string fileName = "marks.txt";

            try
            {
                string[] lines = File.ReadAllLines(fileName);

                int total = 0;
                int highest = int.MinValue;
                int lowest = int.MaxValue;

                foreach (string line in lines)
                {
                    int marks = Convert.ToInt32(line);

                    total += marks;

                    if (marks > highest)
                        highest = marks;

                    if (marks < lowest)
                        lowest = marks;
                }

                double average = (double)total / lines.Length;

                Console.WriteLine("Total Marks = " + total);
                Console.WriteLine("Average Marks = " + average);
                Console.WriteLine("Highest Marks = " + highest);
                Console.WriteLine("Lowest Marks = " + lowest);
            }
            catch (FileNotFoundException)
            {
                Console.WriteLine("Error: marks.txt file was not found.");
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: File contains invalid marks.");
            }
            catch (DivideByZeroException)
            {
                Console.WriteLine("Error: No marks are available.");
            }
            catch (IOException ex)
            {
                Console.WriteLine("File Error: " + ex.Message);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
        }
    
    }
}
