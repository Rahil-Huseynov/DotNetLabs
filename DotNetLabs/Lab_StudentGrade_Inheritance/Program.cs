namespace Lab_StudentGrade_Inheritance;

// Base class shared by everyone at the school.
public class Person
{
    public string Name { get; set; }

    public Person(string name)
    {
        Name = name;
    }

    // Virtual so derived classes can provide their own description.
    public virtual string Describe() => $"Person: {Name}";
}

// Student inherits from Person and adds grades.
public class Student : Person
{
    private readonly List<int> _grades = new();

    public Student(string name) : base(name) { }

    public void AddGrade(int grade)
    {
        if (grade < 0 || grade > 100)
            throw new ArgumentOutOfRangeException(nameof(grade), "Grade must be between 0 and 100.");
        _grades.Add(grade);
    }

    public double GetAverage() =>
        _grades.Count == 0 ? 0 : _grades.Average();

    public char GetLetterGrade()
    {
        double avg = GetAverage();
        return avg switch
        {
            >= 90 => 'A',
            >= 80 => 'B',
            >= 70 => 'C',
            >= 60 => 'D',
            _ => 'F'
        };
    }

    // Override the base description.
    public override string Describe() =>
        $"Student: {Name} | Average: {GetAverage():F1} | Grade: {GetLetterGrade()}";
}

// GraduateStudent inherits from Student and adds a research topic.
public class GraduateStudent : Student
{
    public string ResearchTopic { get; set; }

    public GraduateStudent(string name, string researchTopic) : base(name)
    {
        ResearchTopic = researchTopic;
    }

    public override string Describe() =>
        base.Describe() + $" | Research: {ResearchTopic}";
}

public static class Program
{
    public static void Main()
    {
        Console.WriteLine("=== Student Grade (Inheritance) Demo ===\n");

        var student = new Student("Alice");
        student.AddGrade(95);
        student.AddGrade(88);
        student.AddGrade(76);

        var grad = new GraduateStudent("Bob", "Machine Learning");
        grad.AddGrade(91);
        grad.AddGrade(85);

        // Treat both as their base type Person -> polymorphism.
        var people = new List<Person> { student, grad };
        foreach (var person in people)
            Console.WriteLine(person.Describe());
    }
}
