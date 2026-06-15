namespace Lab_Classes;

// A basic class that models a rectangle.
// Demonstrates fields, a constructor, methods and a ToString override.
public class Rectangle
{
    public double Width { get; set; }
    public double Height { get; set; }

    public Rectangle(double width, double height)
    {
        Width = width;
        Height = height;
    }

    public double GetArea() => Width * Height;

    public double GetPerimeter() => 2 * (Width + Height);

    public bool IsSquare() => Width == Height;

    public override string ToString() =>
        $"Rectangle [Width={Width}, Height={Height}]";
}

// A second class to show that one program can contain several classes.
public class Circle
{
    public double Radius { get; set; }

    public Circle(double radius)
    {
        Radius = radius;
    }

    public double GetArea() => Math.PI * Radius * Radius;

    public double GetCircumference() => 2 * Math.PI * Radius;

    public override string ToString() => $"Circle [Radius={Radius}]";
}
