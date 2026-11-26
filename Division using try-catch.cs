//Write a C# program to accept two integers from the user and perform division. Handle
//the DivideByZeroException using try-catch.

using System;

class DivisionUsingTryCatch
{
    static void Main()
    {
        try
        {
            Console.Write("Enter first integer: ");
            int a = Convert.ToInt32(Console.ReadLine());

            Console.Write("Enter second integer: ");
            int b = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Result = " + (a / b));
        }
        catch (DivideByZeroException)
        {
            Console.WriteLine("Error: Cannot divide by zero.");
        }
    }
}