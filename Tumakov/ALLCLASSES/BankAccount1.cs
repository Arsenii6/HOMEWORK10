namespace BankAccounts1
{
    public class BankAccount1 : IEquatable<BankAccount1>
    {
        private static long nextAccountNumber = 1;

        public long AccountNumber { get; private set; }
        public string OwnerName { get; set; }
        public decimal Balance { get; private set; }
        public DateTime CreatedDate { get; private set; }
        public bool IsActive { get; set; }
        internal BankAccount1(string ownerName)
        {
            AccountNumber = GenerateAccountNumber();
            OwnerName = ownerName;
            Balance = 0;
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
        internal BankAccount1(string ownerName, decimal initialBalance)
        {
            AccountNumber = GenerateAccountNumber();
            OwnerName = ownerName;
            Balance = initialBalance;
            CreatedDate = DateTime.Now;
            IsActive = true;
        }
        internal BankAccount1(long accountNumber, string ownerName, decimal balance, DateTime createdDate)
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
        public static bool operator ==(BankAccount1 account1, BankAccount1 account2)
        {
            if (ReferenceEquals(account1, account2))
                return true;

            if (account1 is null || account2 is null)
                return false;

            return account1.AccountNumber == account2.AccountNumber &&
                   account1.OwnerName == account2.OwnerName &&
                   account1.Balance == account2.Balance &&
                   account1.CreatedDate == account2.CreatedDate &&
                   account1.IsActive == account2.IsActive;
        }
        public static bool operator !=(BankAccount1 account1, BankAccount1 account2)
        {
            return !(account1 == account2);
        }
        public override bool Equals(object obj)
        {
            return Equals(obj as BankAccount1);
        }

        public bool Equals(BankAccount1 other)
        {
            return other != null &&
                   AccountNumber == other.AccountNumber &&
                   OwnerName == other.OwnerName &&
                   Balance == other.Balance &&
                   CreatedDate == other.CreatedDate &&
                   IsActive == other.IsActive;
        }
        public override int GetHashCode()
        {
            unchecked
            {
                int hash = 17;
                hash = hash * 23 + AccountNumber.GetHashCode();
                hash = hash * 23 + (OwnerName?.GetHashCode() ?? 0);
                hash = hash * 23 + Balance.GetHashCode();
                hash = hash * 23 + CreatedDate.GetHashCode();
                hash = hash * 23 + IsActive.GetHashCode();
                return hash;
            }
        }
        public override string ToString()
        {
            return $"Банковский счет [№: {AccountNumber}, Владелец: {OwnerName}, " +
                   $"Баланс: {Balance}, Дата открытия: {CreatedDate:dd.MM.yyyy}, " +
                   $"Статус: {(IsActive ? "Активен" : "Закрыт")}]";
        }
    }
}
