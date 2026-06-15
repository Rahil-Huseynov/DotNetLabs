namespace Lab_Property;

// Demonstrates the different kinds of C# properties.
public class Person
{
    // Auto-implemented property.
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;

    // Property with a backing field and validation in the setter.
    private int _age;
    public int Age
    {
        get => _age;
        set
        {
            if (value < 0 || value > 150)
                throw new ArgumentOutOfRangeException(nameof(value), "Age must be between 0 and 150.");
            _age = value;
        }
    }

    // Read-only computed property (no backing storage).
    public string FullName => $"{FirstName} {LastName}";

    public bool IsAdult => _age >= 18;

    // Property with a private setter: readable from outside, writable only inside.
    public DateTime CreatedAt { get; private set; }

    public Person()
    {
        CreatedAt = DateTime.Now;
    }
}
