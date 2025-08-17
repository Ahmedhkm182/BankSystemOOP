using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4
{
   public class Customer
    {
        private static int nextId = 1;
        public int CustomerId { get;private set; }
        public string FullName { get; set; }
        public string NationalID { get; set; }
        public DateTime Dateofbirthrty { get; set; }
        public List<Transaction> transactions { get; set; } = new List<Transaction>();
        public List<Account> accounts { get; set; } = new List<Account>();
        public Customer(string fullname , string national , DateTime date)
        {
            CustomerId = nextId++;
            FullName = fullname;
            NationalID = national;
            Dateofbirthrty = date;
        }
        public decimal GetTotalBalance()
        {
            return accounts.Sum(a => a.Balance);

        }


    }
}
