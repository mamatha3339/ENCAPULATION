
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ENCAPULATION
{
    class account
    {
        private double balance;
        public void deposit(double amount)
        {
            if(amount>0)
            {
                balance += amount;
            }
        }
        public void withdraw(double amount)
        {
            if(amount<=balance)
            {
                balance -= amount;
            }
        }
        public double getbalance()
        {
            return balance;
        }
    }
    internal class Program
    {
        static void Main(string[] args)
        {
            account acc = new account();
            acc.deposit(5000);
            acc.withdraw(2000);
            Console.WriteLine("balance is:" +acc. getbalance());
        }
    }
}
