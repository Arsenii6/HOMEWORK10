using System.Collections;
using BankAccounts1;

namespace BankAccountFactories1
{
    public class BankAccountFactory1
    {
        private Hashtable accounts = new Hashtable();

        private static BankAccountFactory1 instance;
        public static BankAccountFactory1 Instance
        {
            get
            {
                if (instance == null)
                    instance = new BankAccountFactory1();
                return instance;
            }
        }
        public long CreateAccount(string ownerName)
        {
            var account = new BankAccount1(ownerName);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }
        public long CreateAccount(string ownerName, decimal initialBalance)
        {
            var account = new BankAccount1(ownerName, initialBalance);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }
        public long CreateAccount(long accountNumber, string ownerName, decimal balance, DateTime createdDate)
        {
            var account = new BankAccount1(accountNumber, ownerName, balance, createdDate);

            if (accounts.ContainsKey(accountNumber))
            {
                throw new ArgumentException($"Счет с номером {accountNumber} уже существует");
            }

            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }
        public BankAccount1 GetAccount(long accountNumber)
        {
            return accounts[accountNumber] as BankAccount1;
        }
        public bool CloseAccount(long accountNumber)
        {
            if (accounts.ContainsKey(accountNumber))
            {
                var account = accounts[accountNumber] as BankAccount1;
                if (account != null)
                {
                    account.IsActive = false;
                }
                accounts.Remove(accountNumber);
                return true;
            }
            return false;
        }
        public void DisplayAllAccounts()
        {
            Console.WriteLine("Все банковские счета:");
            foreach (DictionaryEntry entry in accounts)
            {
                var account = entry.Value as BankAccount1;
                if (account != null)
                {
                    Console.WriteLine(account);
                }
            }
        }
        public int GetAccountsCount()
        {
            return accounts.Count;
        }
        public void FindAccountsByOwner(string ownerName)
        {
            Console.WriteLine($"Счета владельца '{ownerName}':");
            foreach (DictionaryEntry entry in accounts)
            {
                var account = entry.Value as BankAccount1;
                if (account != null && account.OwnerName.Equals(ownerName, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(account);
                }
            }
        }
    }
}
