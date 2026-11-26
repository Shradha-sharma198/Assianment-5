//8. Bank Account with Custom Exception

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assingment4
{
   
       

class InsufficientBalanceException : Exception
    {
        public InsufficientBalanceException(string message) : base(message)
        {
        }
    }

    class BankAccount
    {
        private double balance;

        public BankAccount(double balance)
        {
            this.balance = balance;
        }

        public void Withdraw(double amount)
        {
            if (amount > balance)
            {
                throw new InsufficientBalanceException(
                    "Withdrawal amount exceeds available balance.");
            }

            balance -= amount;
            Console.WriteLine("Withdrawal successful.");
            Console.WriteLine("Remaining balance: " + balance);
        }
    

   
        static void Main()
        {
            try
            {
                Console.Write("Enter account balance: ");
                double balance = Convert.ToDouble(Console.ReadLine());

                BankAccount account = new BankAccount(balance);

                Console.Write("Enter withdrawal amount: ");
                double amount = Convert.ToDouble(Console.ReadLine());

                account.Withdraw(amount);
            }
            catch (InsufficientBalanceException ex)
            {
                Console.WriteLine("Error: " + ex.Message);
            }
            catch (FormatException)
            {
                Console.WriteLine("Error: Please enter a valid number.");
            }
            finally
            {
                Console.WriteLine("Bank transaction completed.");
            }
        }
    }
}

