namespace Lab_PhoneList;

// Represents a single contact entry.
public class Contact
{
    public string Name { get; set; }
    public string PhoneNumber { get; set; }

    public Contact(string name, string phoneNumber)
    {
        Name = name;
        PhoneNumber = phoneNumber;
    }

    public override string ToString() => $"{Name} - {PhoneNumber}";
}

// A phone book that manages a list of contacts.
public class PhoneList
{
    private readonly List<Contact> _contacts = new();

    public IReadOnlyList<Contact> Contacts =>
        _contacts.OrderBy(c => c.Name).ToList();

    public void Add(string name, string phoneNumber)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is required.", nameof(name));

        _contacts.Add(new Contact(name, phoneNumber));
    }

    public bool Remove(string name)
    {
        var contact = _contacts.FirstOrDefault(
            c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        if (contact is null)
            return false;

        _contacts.Remove(contact);
        return true;
    }

    public Contact? Search(string name) =>
        _contacts.FirstOrDefault(
            c => c.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

    public int Count => _contacts.Count;
}
