namespace Persons
{
    public class Person
    {
        public string Name { get; set; }
        public List<string> Hobbies { get; set; }
        public Person(string name, List<string> hobbies)
        {
            Name = name;
            Hobbies = hobbies;
        }
        public void ReactToEvent(string eventName)
        {
            string[] reactions = {
            $"Ура! {eventName} - ждал этого!",
            $"Отлично! {eventName} - мое увлечение!",
            $"Наконец-то {eventName}! Обязательно пойду!",
            $"Супер! {eventName} - именно то, что я хотел!",
            $"Отлично! {eventName} - не пропущу!"
        };
            Random random = new Random();
            Console.WriteLine($"{Name}: {reactions[random.Next(reactions.Length)]}");
        }
        public bool IsInterestedIn(string eventName)
        {
            return Hobbies.Any(hobby => eventName.ToLower().Contains(hobby.ToLower()));
        }
        public string GetInfo()
        {
            return $"{Name}: {string.Join(", ", Hobbies)}";
        }
    }
}
