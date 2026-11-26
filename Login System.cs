//7. Login System with Custom Exception
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment4
{
    internal class Login_System
    {
class InvalidLoginException : Exception
    {
        public InvalidLoginException(string message) : base(message)
        {
        }
    }

    
        static void Main()
        {
            try
            {
                Console.Write("Enter username: ");
                string username = Console.ReadLine();

                Console.Write("Enter password: ");
                string password = Console.ReadLine();

                if (username != "admin" || password != "1234")
                {
                    throw new InvalidLoginException("Invalid username or password.");
                }

                Console.WriteLine("Login successful!");
            }
            catch (InvalidLoginException ex)
            {
                Console.WriteLine("Login Failed: " + ex.Message);
            }
        }
    }
}
