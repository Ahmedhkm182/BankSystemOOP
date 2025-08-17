using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Task_4
{
     public abstract class Account
    {
        private static int nextNumber = 1000;

        public string AccountNumber { get; private set; }
        public decimal Balance { get; protected set; }
        public DateTime DateOpened { get; private set; }
        public List<Transaction> transactions { get; set; } = new List<Transaction>();


        public Account()
        {
            AccountNumber = "Acc" + (nextNumber++);
            Balance = 0;
            DateOpened = DateTime.Now;
        }
        public virtual void Deposit(decimal amount)
        {
            Balance += amount;
            transactions.Add(new Transaction("Deposit", amount));
        }

        public virtual bool Withdraw(decimal amount)
        {
            if (Balance >= amount)
            {
                Balance -= amount;
                transactions.Add(new Transaction("Withdraw", amount));
                return true;
            }
            return false;
        }
      
        


    }
}
