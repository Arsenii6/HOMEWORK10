namespace BankAccounts
{
    public class BankAccount
    {
        private static long nextAccountNumber = 1; 
        public long AccountNumber { get; private set; }
        public string OwnerName { get; set; }
        public decimal Balance { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public bool IsActive { get; set; }
        internal BankAccount(string ownerName)
        {
            AccountNumber = GenerateAccountNumber();
            OwnerName = ownerName;
            Balance = 0;
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
        internal BankAccount(string ownerName, decimal initialBalance)
        {
            AccountNumber = GenerateAccountNumber();
            OwnerName = ownerName;
            Balance = initialBalance;
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
        internal BankAccount(long accountNumber, string ownerName, decimal balance, DateTime createdDate)
        {
            AccountNumber = accountNumber;
            OwnerName = ownerName;
            Balance = balance;
            CreatedDate = createdDate;
            IsActive = true;
            if (accountNumber >= nextAccountNumber)
            {
                nextAccountNumber = accountNumber + 1;
            }
        }
        private static long GenerateAccountNumber()
        {
            return nextAccountNumber++;
        }
        public void Deposit(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма депозита должна быть положительной");

            Balance += amount;
        }
        public bool Withdraw(decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сумма снятия должна быть положительной");

            if (amount > Balance)
                return false;

            Balance -= amount;
            return true;
        }
        public override string ToString()
        {
            return $"Счет №{AccountNumber}: {OwnerName}, Баланс: {Balance}, Активен: {IsActive}";
        }
    }
}
