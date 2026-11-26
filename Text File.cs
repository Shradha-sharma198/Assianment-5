//9. Create, Write and Read a Text File

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment4
{
    internal class Text_File
    {
        
class Program
    {
        static void Main()
        {
            string fileName = "student.txt";

            try
            {
                // Create and write to the file
                using (StreamWriter writer = new StreamWriter(fileName))
                {
                    writer.WriteLine("Student Name: Rahul");
                    writer.WriteLine("Roll Number: 101");
                    writer.WriteLine("Course: BCA");
                    writer.WriteLine("Marks: 85");
                }

                Console.WriteLine("Student details written successfully.\n");

                // Read and display the file
                using (StreamReader reader = new StreamReader(fileName))
                {
                    string content = reader.ReadToEnd();

                    Console.WriteLine("Student Details:");
                    Console.WriteLine(content);
                }
            }
            catch (IOException ex)
            {
                Console.WriteLine("File Error: " + ex.Message);
            }
        }
    }
}
}
