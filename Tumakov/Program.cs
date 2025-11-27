using BankAccountFactories;
using BankAccountFactories1;
using BankAccounts1;
using BookComparerss;
using BookContainers;
using Books;
using Buildings;
using ComplexNumbers;
using Creators;
using RationalNumbers;
namespace Tumakov
{
    class Program
    {
        static void Main()
        {
            //Задание 1
            Console.WriteLine("№1");
            var factory = BankAccountFactory.Instance;
            long account1 = factory.CreateAccount("Иван Иванов");
            long account2 = factory.CreateAccount("Петр Петров", 1000m);
            long account3 = factory.CreateAccount(40817810, "Сергей Сергеев", 500, DateTime.Now.AddDays(-30));
            var acc1 = factory.GetAccount(account1);
            acc1.Deposit(500m);
            var acc2 = factory.GetAccount(account2);
            acc2.Withdraw(200m);
            Console.WriteLine($"Номер счета 1: {account1}");
            Console.WriteLine($"Номер счета 2: {account2}");
            Console.WriteLine($"Номер счета 3: {account3}");
            factory.DisplayAllAccounts();
            Console.WriteLine($"\nВсего счетов: {factory.GetAccountsCount()}");
            bool closed = factory.CloseAccount(account3);
            Console.WriteLine($"Счет {account3} закрыт: {closed}");
            Console.WriteLine($"\nПосле закрытия счета: {factory.GetAccountsCount()}");
            factory.DisplayAllAccounts();
            factory.FindAccountsByOwner("Иван Иванов");

            //Задание 2
            Console.WriteLine("№2");
            Console.WriteLine("1. Создание зданий через фабричные методы:");
            Building building1 = Creator.CreateBuild(30.5, 10, 40, 2);
            Building building2 = Creator.CreateBuild(45.2, 15, 90, 3);
            Building building3 = Creator.CreateBuild(25, 60.8, 20, 120, 4);
            Console.WriteLine($"Создано зданий: {Creator.GetBuildingsCount()}");
            Console.WriteLine("\n2. Информация о созданных зданиях:");
            building1.PrintInfo();
            Console.WriteLine();
            building2.PrintInfo();
            Console.WriteLine();
            building3.PrintInfo();
            Creator.DisplayAllBuildings();
            Console.WriteLine("\n3. Удаление здания по уникальному номеру:");
            long idToRemove = building2.Id;
            Console.WriteLine($"Удаляем здание с ID: {idToRemove}");
            Creator.RemoveBuilding(idToRemove);
            Console.WriteLine($"\nПосле удаления осталось зданий: {Creator.GetBuildingsCount()}");
            Creator.DisplayAllBuildings();
            Console.WriteLine("\n4. Попытка удаления несуществующего здания:");
            Creator.RemoveBuilding(9999999L);
            Console.WriteLine($"Количество зданий осталось прежним: {Creator.GetBuildingsCount()}");
            Console.WriteLine("\n5. Создание нового здания после удаления:");
            Building building4 = Creator.CreateBuild(25.0, 8, 32, 2);
            building4.PrintInfo();
            Console.WriteLine($"\nИтоговое количество зданий: {Creator.GetBuildingsCount()}");
            Creator.DisplayAllBuildings();

            //Задание 3
            Console.WriteLine("№3");
            var factory1 = new BankAccountFactory1();
            long acc11 = factory1.CreateAccount("Иван Иванов", 1000m);
            long acc21 = factory1.CreateAccount("Петр Петров", 2000m);
            long acc31 = factory1.CreateAccount(3000000000L, "Сергей Сергеев", 1500m, DateTime.Now.AddDays(-10));
            BankAccount1 account11 = factory1.GetAccount(acc11);
            BankAccount1 account21 = factory1.GetAccount(acc21);
            BankAccount1 account31 = factory1.GetAccount(acc31);
            Console.WriteLine("1. ИНФОРМАЦИЯ О СЧЕТАХ:");
            Console.WriteLine("account1: " + account11.ToString());
            Console.WriteLine("account2: " + account21.ToString());
            Console.WriteLine("account3: " + account31.ToString());
            Console.WriteLine("\n2. ТЕСТИРОВАНИЕ ОПЕРАТОРОВ СРАВНЕНИЯ:");
            Console.WriteLine($"account1 == account2: {account11 == account21}");
            Console.WriteLine($"account1 != account2: {account11 != account21}");
            BankAccount1 account1Copy = new BankAccount1(account11.AccountNumber, account11.OwnerName,
                                                       account11.Balance, account11.CreatedDate);
            Console.WriteLine($"account1 == account1Copy: {account11 == account1Copy}");
            Console.WriteLine("\n3. ТЕСТИРОВАНИЕ МЕТОДОВ:");
            Console.WriteLine($"account1.Equals(account2): {account11.Equals(account21)}");
            Console.WriteLine($"account1.Equals(account1Copy): {account11.Equals(account1Copy)}");
            Console.WriteLine($"Хеш-код account1: {account11.GetHashCode()}");
            Console.WriteLine($"Хеш-код account1Copy: {account1Copy.GetHashCode()}");
            Console.WriteLine("\n4. ОПЕРАЦИИ СО СЧЕТАМИ:");
            account11.Deposit(500m);
            account21.Withdraw(300m);
            Console.WriteLine($"После операций - account1: {account11.Balance}, account2: {account21.Balance}");
            Console.WriteLine("\n5. ВСЕ СЧЕТА В ФАБРИКЕ:");
            factory1.DisplayAllAccounts();
            Console.WriteLine($"Всего счетов: {factory1.GetAccountsCount()}");
            Console.WriteLine("\n6. ПОИСК ПО ВЛАДЕЛЬЦУ:");
            factory1.FindAccountsByOwner("Иван Иванов");
            Console.WriteLine("\n7. ЗАКРЫТИЕ СЧЕТА:");
            bool closed1 = factory1.CloseAccount(acc31);
            Console.WriteLine($"Счет {acc31} закрыт: {closed1}");
            Console.WriteLine($"Осталось счетов: {factory1.GetAccountsCount()}");
            Console.WriteLine("\n8. ФИНАЛЬНОЕ СОСТОЯНИЕ:");
            factory1.DisplayAllAccounts();
            Console.WriteLine("\n9. ТЕСТИРОВАНИЕ SINGLETON:");
            var factorySingleton = BankAccountFactory1.Instance;
            Console.WriteLine($"Один и тот же экземпляр: {factory1 == factorySingleton}");
            Console.WriteLine($"Количество счетов через Singleton: {factorySingleton.GetAccountsCount()}");

            //Задание 4
            Console.WriteLine("№4");
            RationalNumber r1 = new RationalNumber(1, 2);
            RationalNumber r2 = new RationalNumber(3, 4);
            RationalNumber r3 = new RationalNumber(2, 4);
            Console.WriteLine("Дроби:");
            Console.WriteLine($"r1 = {r1}");
            Console.WriteLine($"r2 = {r2}");
            Console.WriteLine($"r3 = {r3}");
            Console.WriteLine("\nОператоры сравнения:");
            Console.WriteLine($"r1 == r2: {r1 == r2}");
            Console.WriteLine($"r1 == r3: {r1 == r3}");
            Console.WriteLine($"r1 != r2: {r1 != r2}");
            Console.WriteLine($"r1 < r2: {r1 < r2}");
            Console.WriteLine($"r1 > r2: {r1 > r2}");
            Console.WriteLine("\nАрифметические операторы:");
            Console.WriteLine($"r1 + r2 = {r1 + r2}");
            Console.WriteLine($"r1 - r2 = {r1 - r2}");
            Console.WriteLine($"r1 * r2 = {r1 * r2}");
            Console.WriteLine($"r1 / r2 = {r1 / r2}");
            Console.WriteLine($"r1 % r2 = {r1 % r2}");
            Console.WriteLine("\nИнкремент и декремент:");
            RationalNumber r4 = new RationalNumber(3, 2);
            Console.WriteLine($"r4++ = {r4++}");
            Console.WriteLine($"++r4 = {++r4}");
            Console.WriteLine("\nПреобразование типов:");
            Console.WriteLine($"r1 в float: {(float)r1}");
            Console.WriteLine($"r2 в int: {(int)r2}");
            Console.WriteLine("\nМетод Equals:");
            Console.WriteLine($"r1.Equals(r2): {r1.Equals(r2)}");
            Console.WriteLine($"r1.Equals(r3): {r1.Equals(r3)}");

            //Задание 4
            Console.WriteLine("№4");
            ComplexNumber c1 = new ComplexNumber(3, 4);
            ComplexNumber c2 = new ComplexNumber(1, 2);
            ComplexNumber c3 = new ComplexNumber(3, 4); 
            Console.WriteLine("Комплексные числа:");
            Console.WriteLine($"c1 = {c1}");
            Console.WriteLine($"c2 = {c2}");
            Console.WriteLine($"c3 = {c3}");
            Console.WriteLine("\nАрифметические операции:");
            Console.WriteLine($"c1 + c2 = {c1 + c2}");
            Console.WriteLine($"c1 - c2 = {c1 - c2}");
            Console.WriteLine($"c1 * c2 = {c1 * c2}");
            Console.WriteLine("\nПроверка на равенство:");
            Console.WriteLine($"c1 == c2: {c1 == c2}");
            Console.WriteLine($"c1 == c3: {c1 == c3}");
            Console.WriteLine($"c1 != c2: {c1 != c2}");
            Console.WriteLine($"c1 != c3: {c1 != c3}");
            Console.WriteLine("\nМетод Equals:");
            Console.WriteLine($"c1.Equals(c2): {c1.Equals(c2)}");
            Console.WriteLine($"c1.Equals(c3): {c1.Equals(c3)}");
            Console.WriteLine("\nДополнительные примеры:");
            ComplexNumber c4 = new ComplexNumber(0, 5);
            ComplexNumber c5 = new ComplexNumber(2, 0);
            ComplexNumber c6 = new ComplexNumber(-1, -3);
            Console.WriteLine($"c4 = {c4}");
            Console.WriteLine($"c5 = {c5}");
            Console.WriteLine($"c6 = {c6}");
            Console.WriteLine($"c4 + c5 = {c4 + c5}");
            Console.WriteLine($"c5 * c6 = {c5 * c6}");

            //Задание 4
            Console.WriteLine("№4");
            Book[] booksArray = new Book[]
        {
            new Book("Война и мир", "Лев Толстой", "Эксмо"),
            new Book("Преступление и наказание", "Федор Достоевский", "АСТ"),
            new Book("Мастер и Маргарита", "Михаил Булгаков", "Речь"),
            new Book("Отцы и дети", "Иван Тургенев", "Эксмо"),
            new Book("Герой нашего времени", "Михаил Лермонтов", "Азбука")
        };
            BookContainer container = new BookContainer(booksArray);
            Console.WriteLine("Исходный список книг:");
            container.PrintBooks();
            Console.WriteLine("Сортировка по НАЗВАНИЮ:");
            container.SortBooks(BookComparers.CompareByTitle);
            container.PrintBooks();
            Console.WriteLine("Сортировка по АВТОРУ:");
            container.SortBooks(BookComparers.CompareByAuthor);
            container.PrintBooks();
            Console.WriteLine("Сортировка по ИЗДАТЕЛЬСТВУ:");
            container.SortBooks(BookComparers.CompareByPublisher);
            container.PrintBooks();
            Console.WriteLine("Сортировка по длине названия:");
            container.SortBooks((b1, b2) => b1.Title.Length.CompareTo(b2.Title.Length));
            container.PrintBooks();
            Console.WriteLine("Сортировка по фамилии автора:");
            container.SortBooks((b1, b2) =>
            {
                string author1 = b1.Author.Split(' ')[0];
                string author2 = b2.Author.Split(' ')[0];
                return string.Compare(author1, author2, StringComparison.OrdinalIgnoreCase);
            });
            container.PrintBooks();

        }
    }
}