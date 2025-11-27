using Persons;
namespace HobbyTrackers
{
    public class HobbyTracker
    {
        private List<Person> people;
        private List<string> events;
        public HobbyTracker()
        {
            people = new List<Person>
        {
            new Person("Анна", new List<string> {"сериал", "кино", "нетфликс"}),
            new Person("Дмитрий", new List<string> {"концерт", "музыка", "рок", "фестиваль"}),
            new Person("Ольга", new List<string> {"выставка", "искусство", "галерея", "картина"}),
            new Person("Иван", new List<string> {"спорт", "футбол", "матч", "соревнование"})
        };
            events = new List<string>
        {
            "Выход нового сериала",
            "Концерт рок-группы",
            "Выставка современного искусства",
            "Футбольный матч",
            "Кинофестиваль",
            "Театральная премьера"
        };
        }
        public void ShowMenu()
        {
            Console.WriteLine("=== СЛЕЖЕНИЕ ЗА СОБЫТИЯМИ ===");
            Console.WriteLine("\n1. Выбрать событие из списка");
            Console.WriteLine("2. Ввести свое событие");
            Console.WriteLine("3. Показать всех людей и их увлечения");
            Console.WriteLine("4. Выход");
            Console.Write("\nВыберите действие (1-4): ");
        }
        public void ShowEventsAndReact()
        {
            Console.WriteLine("\n=== ДОСТУПНЫЕ СОБЫТИЯ ===");
            for (int i = 0; i < events.Count; i++)
            {
                Console.WriteLine($"{i + 1}. {events[i]}");
            }

            Console.Write($"\nВыберите номер события (1-{events.Count}): ");

            if (int.TryParse(Console.ReadLine(), out int choice) && choice >= 1 && choice <= events.Count)
            {
                string selectedEvent = events[choice - 1];
                ProcessEvent(selectedEvent);
            }
            else
            {
                Console.WriteLine("Неверный номер события!");
            }
        }
        public void EnterCustomEvent()
        {
            Console.Write("\nВведите свое событие: ");
            string customEvent = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(customEvent))
            {
                ProcessEvent(customEvent);

                if (!events.Contains(customEvent))
                {
                    events.Add(customEvent);
                    Console.WriteLine($"Событие добавлено в список под номером {events.Count}");
                }
            }
            else
            {
                Console.WriteLine("Событие не может быть пустым!");
            }
        }
        public void ProcessEvent(string eventName)
        {
            Console.WriteLine($"\n=== РЕАКЦИИ НА: {eventName} ===");

            bool foundReaction = false;
            foreach (var person in people)
            {
                if (person.IsInterestedIn(eventName))
                {
                    person.ReactToEvent(eventName);
                    foundReaction = true;
                }
            }
            if (!foundReaction)
            {
                Console.WriteLine("Никто не проявил интереса к этому событию");
            }
        }
        public void ShowPeopleInfo()
        {
            Console.WriteLine("\n=== ЛЮДИ И ИХ УВЛЕЧЕНИЯ ===");
            foreach (var person in people)
            {
                Console.WriteLine(person.GetInfo());
            }
        }
    }
}
