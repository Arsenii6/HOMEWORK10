using Events;
using Students;

namespace EventManagers
{
    public class EventManager
    {
        private List<Student> allStudents;
        private List<Event> allEvents;
        private const string StudentsFile = "students.txt";
        private const string EventsFile = "events.txt";

        public EventManager()
        {
            allStudents = new List<Student>();
            allEvents = new List<Event>();
            LoadStudents();
            LoadEvents();
        }
        private void LoadStudents()
        {
            if (!File.Exists(StudentsFile))
            {
                CreateSampleStudents();
                return;
            }
            try
            {
                var lines = File.ReadAllLines(StudentsFile);
                foreach (var line in lines)
                {
                    var parts = line.Split(';');
                    if (parts.Length >= 2)
                    {
                        var student = new Student(parts[0].Trim(), parts[1].Trim());
                        if (parts.Length >= 3)
                        {
                            int participationCount;
                            if (int.TryParse(parts[2].Trim(), out participationCount))
                            {
                                student.ParticipationCount = participationCount;
                            }
                        }
                        allStudents.Add(student);
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки студентов: {ex.Message}");
            }
        }
        private void CreateSampleStudents()
        {
            allStudents.AddRange(new[]
            {
            new Student("Иванов Иван", "Группа 1"),
            new Student("Петров Петр", "Группа 1"),
            new Student("Сидоров Алексей", "Группа 1"),
            new Student("Кузнецова Мария", "Группа 1"),
            new Student("Смирнов Дмитрий", "Группа 1"),
            new Student("Васильева Анна", "Группа 2"),
            new Student("Николаев Сергей", "Группа 2"),
            new Student("Орлова Екатерина", "Группа 2"),
            new Student("Федоров Максим", "Группа 2"),
            new Student("Павлова Ольга", "Группа 2"),
            new Student("Алексеев Артем", "Группа 3"),
            new Student("Дмитриева Ирина", "Группа 3"),
            new Student("Семенов Виктор", "Группа 3"),
            new Student("Михайлова Наталья", "Группа 3"),
            new Student("Андреев Павел", "Группа 3")
        });
            SaveStudents();
        }
        private void SaveStudents()
        {
            try
            {
                var lines = allStudents.Select(s => $"{s.Name}; {s.Group}; {s.ParticipationCount}");
                File.WriteAllLines(StudentsFile, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения студентов: {ex.Message}");
            }
        }
        private void LoadEvents()
        {
            if (!File.Exists(EventsFile)) return;

            try
            {
                var lines = File.ReadAllLines(EventsFile);
                Event currentEvent = null;

                foreach (var line in lines)
                {
                    if (string.IsNullOrWhiteSpace(line)) continue;

                    if (!line.StartsWith("  - "))
                    {
                        var parts = line.Split(';');
                        if (parts.Length >= 3)
                        {
                            DateTime date;
                            if (DateTime.TryParse(parts[0].Trim(), out date))
                            {
                                int studentsPerGroup;
                                int.TryParse(parts[2].Trim(), out studentsPerGroup);
                                currentEvent = new Event(parts[1].Trim(), date, studentsPerGroup);
                                allEvents.Add(currentEvent);
                            }
                        }
                    }
                    else if (currentEvent != null)
                    {
                        var studentInfo = line.Substring(4).Trim();
                        var bracketIndex = studentInfo.LastIndexOf('(');
                        if (bracketIndex > 0)
                        {
                            var studentName = studentInfo.Substring(0, bracketIndex).Trim();
                            var group = studentInfo.Substring(bracketIndex + 1).TrimEnd(')');

                            var student = allStudents.FirstOrDefault(s =>
                                s.Name == studentName && s.Group == group);
                            if (student != null)
                            {
                                currentEvent.SelectedStudents.Add(student);
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка загрузки мероприятий: {ex.Message}");
            }
        }

        // Сохранение мероприятий в файл
        private void SaveEvents()
        {
            try
            {
                var lines = new List<string>();
                foreach (var eventObj in allEvents)
                {
                    lines.Add($"{eventObj.Date:dd.MM.yyyy}; {eventObj.Name}; {eventObj.StudentsPerGroup}");
                    foreach (var student in eventObj.SelectedStudents)
                    {
                        lines.Add($"  - {student.Name} ({student.Group})");
                    }
                    lines.Add(""); 
                }
                File.WriteAllLines(EventsFile, lines);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка сохранения мероприятий: {ex.Message}");
            }
        }
        public void ConductRaffle()
        {
            Console.WriteLine("\n=== СОЗДАНИЕ МЕРОПРИЯТИЯ ===");
            Console.Write("Название мероприятия: ");
            string name = Console.ReadLine();

            if (string.IsNullOrWhiteSpace(name))
            {
                Console.WriteLine("Название не может быть пустым!");
                return;
            }
            Console.Write("Дата мероприятия (дд.мм.гггг): ");
            DateTime date;
            while (!DateTime.TryParse(Console.ReadLine(), out date))
            {
                Console.Write("Неверный формат даты. Введите дд.мм.гггг: ");
            }
            Console.Write("Количество участников от каждой группы: ");
            int studentsPerGroup;
            while (!int.TryParse(Console.ReadLine(), out studentsPerGroup) || studentsPerGroup <= 0)
            {
                Console.Write("Неверное количество. Введите положительное число: ");
            }
            var groups = allStudents.Select(s => s.Group).Distinct().ToList();
            if (groups.Count < 2)
            {
                Console.WriteLine("Ошибка: для розыгрыша необходимо как минимум 2 группы!");
                return;
            }
            var newEvent = new Event(name, date, studentsPerGroup);
            SelectParticipants(newEvent, groups, studentsPerGroup);
            allEvents.Add(newEvent);
            SaveStudents();
            SaveEvents();

            Console.WriteLine("\n=== РЕЗУЛЬТАТЫ РОЗЫГРЫША ===");
            Console.WriteLine($"Мероприятие: {newEvent}");
            Console.WriteLine("Выбранные участники:");
            foreach (var student in newEvent.SelectedStudents)
            {
                Console.WriteLine($"  - {student.Name} ({student.Group})");
            }

            Console.WriteLine($"\nРезультаты сохранены в файл: {EventsFile}");
        }
        private void SelectParticipants(Event eventObj, List<string> groups, int studentsPerGroup)
        {
            var random = new Random();

            foreach (var group in groups)
            {
                var groupStudents = allStudents.Where(s => s.Group == group).ToList();
                var candidates = groupStudents
                    .OrderBy(s => s.ParticipationCount)
                    .ThenBy(s => random.Next())
                    .Take(studentsPerGroup)
                    .ToList();

                foreach (var student in candidates)
                {
                    eventObj.SelectedStudents.Add(student);
                    student.ParticipationCount++;
                }
            }
        }
        public void ShowAllStudents()
        {
            Console.WriteLine("\n=== ВСЕ СТУДЕНТЫ ===");
            foreach (var group in allStudents.GroupBy(s => s.Group).OrderBy(g => g.Key))
            {
                Console.WriteLine($"\n{group.Key}:");
                foreach (var student in group.OrderBy(s => s.Name))
                {
                    Console.WriteLine($"  {student}");
                }
            }
        }
        public void ShowEventHistory()
        {
            Console.WriteLine("\n=== ИСТОРИЯ МЕРОПРИЯТИЙ ===");
            if (allEvents.Count == 0)
            {
                Console.WriteLine("Мероприятий еще не было.");
                return;
            }
            foreach (var eventObj in allEvents.OrderByDescending(e => e.Date))
            {
                Console.WriteLine($"\n{eventObj}");
                Console.WriteLine("Участники:");
                foreach (var student in eventObj.SelectedStudents)
                {
                    Console.WriteLine($"  - {student.Name} ({student.Group})");
                }
            }
        }
    }

}
