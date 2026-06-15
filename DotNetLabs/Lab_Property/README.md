# Lab: Properties

A C# console application that demonstrates the different kinds of properties in C#.

## Goal

Build a `Person` class that uses every common property style:

- **Auto-implemented** properties (`FirstName`, `LastName`).
- A property with a **backing field and validation** (`Age`).
- **Read-only computed** properties (`FullName`, `IsAdult`).
- A property with a **private setter** (`CreatedAt`).

## Concepts Covered

- Auto-properties vs. full properties
- Validation logic inside a setter
- Expression-bodied (computed) properties
- Access modifiers on accessors (`private set`)

## How to Run

```bash
cd Lab_Property
dotnet run
```

## Expected Output

```
=== Properties Demo ===

Full name : Alice Johnson
Age       : 25
Is adult? : True
Created   : 2026-06-15 10:30:00

Validation worked: Age must be between 0 and 150. (Parameter 'value')
```

*(The `Created` timestamp will reflect the current date and time.)*
