using EventManagers;
using HobbyTrackers;
namespace file
{
    class Program
    {
        static void Main()
        {
            //Задание 1
            Console.WriteLine("№1");
            Console.WriteLine("=== СИСТЕМА РОЗЫГРЫША УЧАСТНИКОВ МЕРОПРИЯТИЙ ===\n");
            var manager = new EventManager();
            while (true)
            {
                Console.WriteLine("\n=== ГЛАВНОЕ МЕНЮ ===");
                Console.WriteLine("1. Показать всех студентов");
                Console.WriteLine("2. Показать историю мероприятий");
                Console.WriteLine("3. Провести розыгрыш участников");
                Console.WriteLine("4. Выход");
                Console.Write("Выберите действие: ");
                string choice = Console.ReadLine();
                switch (choice)
                {
                    case "1":
                        manager.ShowAllStudents();
                        break;
                    case "2":
                        manager.ShowEventHistory();
                        break;
                    case "3":
                        manager.ConductRaffle();
                        break;
                    case "4":
                        Console.WriteLine("До свидания!");
                        return;
                    default:
                        Console.WriteLine("Неверный выбор. Попробуйте снова.");
                        break;
                }
            }
            //Задание 2
            Console.WriteLine("№2");
            HobbyTracker tracker = new HobbyTracker();
            tracker.ShowMenu();
            string menuChoice = Console.ReadLine();
            switch (menuChoice)
            {
                case "1":
                    tracker.ShowEventsAndReact();
                    break;

                case "2":
                    tracker.EnterCustomEvent();
                    break;

                case "3":
                    tracker.ShowPeopleInfo();
                    break;

                case "4":
                    Console.WriteLine("До свидания!");
                    return;

                default:
                    Console.WriteLine("Неверный выбор!");
                    break;
            }

        }
    }
}