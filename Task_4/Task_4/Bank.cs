using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task_4
{
    class Bank
    {
        public string Name { get; set; }
        public string BranchCode { get; set; }
        public List<Customer> customers { get; set; } = new List<Customer>();
        public List<Transaction> transactions { get; set; } = new List<Transaction>();
        public Bank(string name, string branch)
        {
            Name = name;
            BranchCode = branch;
        }
        public Customer AddCustomer(string fullName, string nationalId, DateTime date)
        {
            Customer c = new Customer(fullName, nationalId, date);
            customers.Add(c);
            return c;
        }

        public bool removeCustomer(int customerid)
        {
            Customer c = customers.FirstOrDefault(c => c.CustomerId == customerid);
            if (c != null || c.GetTotalBalance() == 0)
            {
                customers.Remove(c);
                return true;
            }
            return false;
        }


        public Customer SearchCustomer(string keyword)
        {
            return customers.FirstOrDefault(c => c.FullName.Contains(keyword) || c.NationalID == keyword);
        }


        public void BankReport()
        {
            Console.WriteLine($"\n==== Bank Report: {Name} ({BranchCode}) ====");
            foreach (var c in customers)
            {
                Console.WriteLine($"Customer {c.CustomerId}: {c.FullName} | Total Balance: {c.GetTotalBalance():C}");
                foreach (var acc in c.accounts)
                {
                    Console.WriteLine($"   {acc.AccountNumber} | Balance: {acc.Balance:C}");
                }
            }




        }

    }
}
