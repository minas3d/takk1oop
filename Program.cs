namespace takk1oop
{
    public class Account
    {
        protected string name;
        protected double balance;
        public Account(string name = "Unnamed Account", double balance = 0.0)
        {
            this.name = name;
            this.balance = balance;
        }
        public virtual bool Deposit(double amount)
        {
            if (amount < 0)
                return false;
            else
            {
                balance += amount;
                return true;
            }
        }

        public virtual bool Withdraw(double amount)
        {
            if (balance - amount >= 0)
            {
                balance -= amount;
                return true;
            }
            else
            {
                return false;
            }
        }

        public virtual double GetBalance()
        {
            return balance;
        }

        public override string ToString()
        {
            return $"[Account: {name}: {balance}]";
        }
    }
    public static class AccountUtil
    {
        // Utility helper functions for Account class
        public static void Display(List<Account> accounts)
        {
            Console.WriteLine("\n=== Accounts ==========================================");
            foreach (var acc in accounts)
            {
                Console.WriteLine(acc);
            }
        }

        public static void Deposit(List<Account> accounts, double amount)
        {
            Console.WriteLine("\n=== Depositing to Accounts =================================");
            foreach (var acc in accounts)
            {
                if (acc.Deposit(amount))
                    Console.WriteLine($"Deposited {amount} to {acc}");
                else
                    Console.WriteLine($"Failed Deposit of {amount} to {acc}");
            }
        }

        public static void Withdraw(List<Account> accounts, double amount)
        {
            Console.WriteLine("\n=== Withdrawing from Accounts ==============================");
            foreach (var acc in accounts)
            {
                if (acc.Withdraw(amount))
                    Console.WriteLine($"Withdrew {amount} from {acc}");
                else
                    Console.WriteLine($"Failed Withdrawal of {amount} from {acc}");
            }
        }

    }
    public class SavingsAccount : Account
    {
        double intrest_reat { get; set; }
        public SavingsAccount(string name, double balance, double intrest_reat) : base(name, balance)
        {
            this.intrest_reat = intrest_reat;
        }

        public override bool Deposit(double amount)
        {

            if (amount < 0)
                return false;
            else
            {
                balance += amount;
                balance += amount * intrest_reat;
                return true;
            }

        }
        public override double GetBalance()
        {
            return balance;
        }
        public override string ToString()
        {
            return $"[Account: {name}: {balance}]";
        }

    }
    public class CheckingAccount : Account
    {
        public CheckingAccount(string name, double balance) : base(name, balance)
        {

        }
        public override bool Withdraw(double amount)
        {
            if (balance - amount >= 0)
            {
                balance -= amount - 1.5;
                return true;
            }
            else
            {
                return false;
            }
        }
        public override double GetBalance()
        {
            return balance;
        }
        public override string ToString()
        {
            return $"[Account: {name}: {balance}]";
        }
    }

    public class TrustAccount : SavingsAccount
    {
        private int withdrawalCount = 0;
        private const int MaxWithdrawals = 3;
        private const double MaxWithdrawalPercent = 0.2;
        private int currentYear = DateTime.Now.Year;
        public TrustAccount(string name, double balance, double intrest_reat) : base(name, balance, intrest_reat)
        {

        }


        public override bool Deposit(double amount)
        {
            if (amount < 0)
                return false;

            if (amount >= 5000)
                balance += amount + 50;
            else
                balance += amount;

            return true;
        }


        public override bool Withdraw(double amount)
        {
            if (DateTime.Now.Year != currentYear)
            {
                withdrawalCount = 0;

            }

            if (withdrawalCount >= MaxWithdrawals)
                return false;

            if (amount > balance * MaxWithdrawalPercent)
                return false;

            if (base.Withdraw(amount))
            {
                withdrawalCount++;
                return true;
            }
            return false;
        }

        public override string ToString()
        {
            return $"[Trust Account: {name}: {balance}, Withdrawals: {withdrawalCount}]";
        }
    }


    internal class Program
    {
        static void Main(string[] args)
        {
            // Accounts
            var accounts = new List<Account>();
            accounts.Add(new Account());
            accounts.Add(new Account("Larry"));
            accounts.Add(new Account("Moe", 2000));
            accounts.Add(new Account("Curly", 5000));

            AccountUtil.Display(accounts);
            AccountUtil.Deposit(accounts, 1000);
            AccountUtil.Withdraw(accounts, 2000);

            //saving
            Console.WriteLine("***************************************************************************************************");
            Console.WriteLine("Saving");

            List<Account> savAccounts = new List<Account>
            {
              new SavingsAccount("Spyderman", 5000, 0.05),
              new SavingsAccount("Superman", 5000, 0.05),
              new SavingsAccount("Batman", 5000, 0.05),
              new SavingsAccount("Wonderwoman", 5000, 0.05)
            };

            AccountUtil.Display(savAccounts);
            AccountUtil.Deposit(savAccounts, 1000);
            AccountUtil.Withdraw(savAccounts, 2000);

            // cheack 
            Console.WriteLine("***************************************************************************************************");
            Console.WriteLine("Checking");
            List<Account> checAccounts = new List<Account>
            {
             new CheckingAccount("Larry2", 2000),
             new CheckingAccount("Moe2", 2000),
             new CheckingAccount("Curly2", 5000)
            };

            AccountUtil.Display(checAccounts);
            AccountUtil.Deposit(checAccounts, 1000);
            AccountUtil.Withdraw(checAccounts, 2000);

            Console.WriteLine("***************************************************************************************************");
            Console.WriteLine("Trust");
            // Trust
            List<Account> trustAccounts = new List<Account>
            {
             new TrustAccount("Superman2", 10000, 0.05),
             new TrustAccount("Batman2", 2000, 0.05),
             new TrustAccount("Wonderwoman2", 5000, 0.05)
             };

            AccountUtil.Display(trustAccounts);
            AccountUtil.Deposit(trustAccounts, 1000);
            AccountUtil.Deposit(trustAccounts, 6000);
            AccountUtil.Withdraw(trustAccounts, 2000);
            AccountUtil.Withdraw(trustAccounts, 3000);
            AccountUtil.Withdraw(trustAccounts, 500);

            Console.WriteLine("***************************************************************************************************");
        }
    }
}
