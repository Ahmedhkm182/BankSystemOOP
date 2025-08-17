using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Task_4
{
    class CurrentAccount: Account
    {
        public decimal OverdraftLimit { get; set; }

        public CurrentAccount(decimal overdraft)
        {
            OverdraftLimit = overdraft;
            
        }
        public override bool Withdraw(decimal amount)
        {
            if (Balance + OverdraftLimit >= amount)
            {
                Balance -= amount;
                transactions.Add(new Transaction("Withdraw", amount));

                return true;
            }
            return false;
        }

    }
}
