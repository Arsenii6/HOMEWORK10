namespace Students
{
    public class Student
    {
        public string Name { get; set; }
        public string Group { get; set; }
        public int ParticipationCount { get; set; }

        public Student(string name, string group)
        {
            Name = name;
            Group = group;
            ParticipationCount = 0;
        }
        public override string ToString()
        {
            return $"{Name} ({Group}) - участвовал: {ParticipationCount} раз";
        }
    }
}
