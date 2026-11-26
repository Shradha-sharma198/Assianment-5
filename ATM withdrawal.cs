//5. ATM withdrawal using try-catch-finally
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment4
{
    internal class ATM_withdrawal
    {
        static void Main()
        {
            try
            {
                Console.Write("Enter account balance: ");
                double balance = Convert.ToDouble(Console.ReadLine());

                Console.Write("Enter withdrawal amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                if (amount > balance)
                    throw new Exception("Insufficient balance.");

                balance -= amount;
                Console.WriteLine("Withdrawal successful.");
                Console.WriteLine("Remaining balance: " + balance);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            finally
            {
                Console.WriteLine("Transaction completed.");
            }
        }
    }
}
