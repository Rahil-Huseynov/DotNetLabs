# Lab: Classes

A C# console application that introduces the fundamentals of classes and objects.

## Goal

Create two simple classes (`Rectangle` and `Circle`) and use them to:

- Store data in properties.
- Initialize objects through constructors.
- Calculate values with methods (area, perimeter, circumference).
- Override `ToString()` for readable output.

## Concepts Covered

- Defining classes and creating objects
- Constructors and auto-implemented properties
- Instance methods and expression-bodied members
- Overriding `ToString()`

## How to Run

```bash
cd Lab_Classes
dotnet run
```

## Expected Output

```
=== Classes Demo ===

Rectangle [Width=5, Height=3]
Area       : 15
Perimeter  : 16
Is square? : False

Rectangle [Width=4, Height=4]
Is square? : True

Circle [Radius=2.5]
Area          : 19.63
Circumference : 15.71
```
