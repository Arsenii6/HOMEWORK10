using BankAccounts;
using System.Collections;
namespace BankAccountFactories
{
    public class BankAccountFactory
    {
        private Hashtable accounts = new Hashtable();
        private static BankAccountFactory instance;
        public static BankAccountFactory Instance
        {
            get
            {
                if (instance == null)
                    instance = new BankAccountFactory();
                return instance;
            }
        }
        public long CreateAccount(string ownerName)
        {
            var account = new BankAccount(ownerName);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }
        public long CreateAccount(string ownerName, decimal initialBalance)
        {
            var account = new BankAccount(ownerName, initialBalance);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }
        public long CreateAccount(long accountNumber, string ownerName, decimal balance, DateTime createdDate)
        {
            var account = new BankAccount(accountNumber, ownerName, balance, createdDate);
            accounts.Add(account.AccountNumber, account);
            return account.AccountNumber;
        }
        public BankAccount GetAccount(long accountNumber)
        {
            return accounts[accountNumber] as BankAccount;
        }
        public bool CloseAccount(long accountNumber)
        {
            var account = GetAccount(accountNumber);
            if (account != null)
            {
                account.IsActive = false;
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
                Console.WriteLine(entry.Value);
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
                var account = entry.Value as BankAccount;
                if (account != null && account.OwnerName.Equals(ownerName, StringComparison.OrdinalIgnoreCase))
                {
                    Console.WriteLine(account);
                }
            }
        }
    }
}
