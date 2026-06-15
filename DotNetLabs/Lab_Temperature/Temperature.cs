namespace Lab_Temperature;

// Stores a temperature internally in Celsius and exposes conversions
// to Fahrenheit and Kelvin through properties.
public class Temperature
{
    private double _celsius;

    public double Celsius
    {
        get => _celsius;
        set
        {
            // Absolute zero is -273.15 C; nothing can be colder.
            if (value < -273.15)
                throw new ArgumentOutOfRangeException(nameof(value),
                    "Temperature cannot be below absolute zero (-273.15 C).");
            _celsius = value;
        }
    }

    // Conversions are computed from the Celsius value.
    public double Fahrenheit
    {
        get => _celsius * 9.0 / 5.0 + 32.0;
        set => Celsius = (value - 32.0) * 5.0 / 9.0;
    }

    public double Kelvin
    {
        get => _celsius + 273.15;
        set => Celsius = value - 273.15;
    }

    public Temperature(double celsius)
    {
        Celsius = celsius;
    }
}
