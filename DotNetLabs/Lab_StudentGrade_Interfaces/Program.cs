namespace Lab_StudentGrade_Interfaces;

// Contract: anything that can be graded must provide these members.
public interface IGradeable
{
    string Name { get; }
    void AddGrade(int grade);
    double GetAverage();
    char GetLetterGrade();
}

// A student that fulfils the IGradeable contract.
public class Student : IGradeable
{
    private readonly List<int> _grades = new();

    public string Name { get; }

    public Student(string name)
    {
        Name = name;
    }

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
}

// A course can also be gradeable (average of its students), proving the
// interface can be implemented by unrelated types.
public class Course : IGradeable
{
    private readonly List<Student> _students = new();

    public string Name { get; }

    public Course(string name)
    {
        Name = name;
    }

    public void Enroll(Student student) => _students.Add(student);

    // Not really used for a course, but required by the contract.
    public void AddGrade(int grade) =>
        throw new NotSupportedException("Add grades to students, not the course.");

    public double GetAverage() =>
        _students.Count == 0 ? 0 : _students.Average(s => s.GetAverage());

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
}

public static class Program
{
    // Works with ANY IGradeable, regardless of its concrete type.
    private static void PrintReport(IGradeable item) =>
        Console.WriteLine($"{item.Name,-12} | Average: {item.GetAverage():F1} | Grade: {item.GetLetterGrade()}");

    public static void Main()
    {
        Console.WriteLine("=== Student Grade (Interfaces) Demo ===\n");

        var alice = new Student("Alice");
        alice.AddGrade(95);
        alice.AddGrade(88);
        alice.AddGrade(76);

        var bob = new Student("Bob");
        bob.AddGrade(60);
        bob.AddGrade(72);

        var course = new Course("Math 101");
        course.Enroll(alice);
        course.Enroll(bob);

        // All three are treated through the same interface.
        var gradeables = new List<IGradeable> { alice, bob, course };
        foreach (var g in gradeables)
            PrintReport(g);
    }
}
