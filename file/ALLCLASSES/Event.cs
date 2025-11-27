using Students;
namespace Events
{
    public class Event
    {
        public string Name { get; set; }
        public DateTime Date { get; set; }
        public int StudentsPerGroup { get; set; }
        public List<Student> SelectedStudents { get; set; }

        public Event(string name, DateTime date, int studentsPerGroup)
        {
            Name = name;
            Date = date;
            StudentsPerGroup = studentsPerGroup;
            SelectedStudents = new List<Student>();
        }
        public override string ToString()
        {
            return $"{Date:dd.MM.yyyy} - {Name} (по {StudentsPerGroup} чел. с группы)";
        }
    }
}
