namespace Model
{
    public class Account
    {
        public int AccountNumber { get; set; }
        public string OwnerName { get; set; }
        public double Balance { get; set; }

        public Account(int accNum, string owner, double initialBalance = 0)
        {
            AccountNumber = accNum;
            OwnerName = owner;
            Balance = initialBalance;
        }

        public bool Deposit(double amount)
        {
            if (amount <= 0) return false;
            Balance += amount;
            return true;
        }

        public bool Withdraw(double amount)
        {
            if (amount <= 0 || amount > Balance) return false;
            Balance -= amount;
            return true;
        }
    }
}
