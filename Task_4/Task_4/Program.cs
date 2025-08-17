namespace Task_4
{
    internal class Program
    {
        static Bank bank = new Bank("MyBank", "001");
        static void Main(string[] args)
        {
            while (true)
            {
                Console.WriteLine("\n===== Bank System =====");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Create Account (Savings/Current)");
                Console.WriteLine("3. Deposit");
                Console.WriteLine("4. Withdraw");
                Console.WriteLine("5. Transfer");
                Console.WriteLine("6. Bank Report");
                Console.WriteLine("7. Show Transactions");
                Console.WriteLine("8. Exit");
                Console.Write("Choose: ");

                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1": AddCustomer(); break;
                    case "2": CreateAccount(); break;
                    case "3": Deposit(); break;
                    case "4": Withdraw(); break;
                    case "5": Transfer(); break;
                    case "6": bank.BankReport(); break;
                    case "7": ShowTransactions(); break;
                    case "8": return;
                    default: Console.WriteLine(" Invalid choice."); break;
                }


            }
            static void AddCustomer()
            {
                Console.Write("Full Name: ");
                string name = Console.ReadLine();
                Console.Write("National ID: ");
                string nid = Console.ReadLine();
                Console.Write("Date of Birth (yyyy-mm-dd): ");
                DateTime dob = DateTime.Parse(Console.ReadLine());

                foreach (var cust in bank.customers)
                {
                    if (cust.NationalID == nid)
                    {
                        Console.WriteLine(" Customer with this National ID already exists!");
                        return;
                    }
                }

                Customer c = bank.AddCustomer(name, nid, dob);
                Console.WriteLine($" Customer Added. ID: {c.CustomerId}");
            }

            static void CreateAccount()
            {
                Console.Write("Customer ID: ");
                int id = int.Parse(Console.ReadLine());
                Customer c = bank.customers.FirstOrDefault(x => x.CustomerId == id);
                if (c == null)
                {
                    Console.WriteLine(" Customer not found.");
                    return;
                }

                Console.Write("1. Savings | 2. Current: ");
                string type = Console.ReadLine();

                Account newAccount = null;

                if (type == "1")
                {
                    Console.Write("Interest Rate: ");
                    double rate = double.Parse(Console.ReadLine());
                    newAccount = new SavingAccount(rate);
                    c.accounts.Add(newAccount);
                }
                else if (type == "2")
                {
                    Console.Write("Overdraft Limit: ");
                    decimal limit = decimal.Parse(Console.ReadLine());
                    newAccount = new CurrentAccount(limit);
                    c.accounts.Add(newAccount);
                }

                if (newAccount != null)
                {
                    Console.WriteLine(" Account Created Successfully!");
                    Console.WriteLine($"   Customer ID: {c.CustomerId}");
                    Console.WriteLine($"   Account Number: {newAccount.AccountNumber}");
                }
            }


            static void Deposit()
            {
                Account acc = GetAccount();
                if (acc == null) return;

                Console.Write("Amount: ");
                decimal amt = decimal.Parse(Console.ReadLine());
                acc.Deposit(amt);
                Console.WriteLine(" Deposit Successful.");
            }

            static void Withdraw()
            {
                Account acc = GetAccount();
                if (acc == null) return;

                Console.Write("Amount: ");
                decimal amt = decimal.Parse(Console.ReadLine());
                if (acc.Withdraw(amt)) Console.WriteLine(" Withdraw Successful.");
                else Console.WriteLine(" Insufficient Balance.");
            }

            static void Transfer()
            {
                Console.WriteLine("From Account:");
                Account fromAcc = GetAccount();
                if (fromAcc == null) return;

                Console.WriteLine("To Account:");
                Account toAcc = GetAccount();
                if (toAcc == null) return;

                Console.Write("Amount: ");
                decimal amt = decimal.Parse(Console.ReadLine());

                if (fromAcc.Withdraw(amt))
                {
                    toAcc.Deposit(amt);
                    fromAcc.transactions.Add(new Transaction("Transfer Out", amt));
                    toAcc.transactions.Add(new Transaction("Transfer In", amt));
                    Console.WriteLine(" Transfer Successful.");
                }
                else Console.WriteLine(" Transfer Failed (Insufficient Balance).");
            }

            static void ShowTransactions()
            {
                Account acc = GetAccount();
                if (acc == null) return;

                Console.WriteLine($"==== Transactions for {acc.AccountNumber} ====");
                foreach (var t in acc.transactions)
                    Console.WriteLine(t);
            }

            static Account GetAccount()
            {
                Console.Write("Customer ID: ");
                int id = int.Parse(Console.ReadLine());
                Customer c = bank.customers.FirstOrDefault(x => x.CustomerId == id);
                if (c == null) { Console.WriteLine(" Customer not found."); return null; }

                Console.Write("Account Number: ");
                string accNum = Console.ReadLine();
                Account acc = c.accounts.FirstOrDefault(a => a.AccountNumber == accNum);
                if (acc == null) { Console.WriteLine(" Account not found."); return null; }
                return acc;
            }
        }
    }
    
}
