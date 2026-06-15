namespace Lab_PhoneGrid;

// A contact row that will be displayed in a grid (table).
public class PhoneEntry
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string PhoneNumber { get; set; }
    public string City { get; set; }

    public PhoneEntry(int id, string name, string phoneNumber, string city)
    {
        Id = id;
        Name = name;
        PhoneNumber = phoneNumber;
        City = city;
    }
}
