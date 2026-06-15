# .NET Lab Projects (C#)

A collection of small C# console applications, each in its own folder, covering core
object-oriented programming topics. Every lab is a standalone .NET 8 console project
with its own `.csproj`, `Program.cs`, and `README.md`.

## Labs

| # | Folder | Topic |
|---|--------|-------|
| 1 | `Lab_AlarmClock` | Class design, state, and behavior (alarm clock simulation) |
| 2 | `Lab_Classes` | Class basics: fields, constructors, methods |
| 3 | `Lab_Encapsulation` | Data hiding with private fields and validated methods |
| 4 | `Lab_PhoneGrid` | Rendering data as a formatted table/grid |
| 5 | `Lab_PhoneList` | Managing contacts with `List<T>` and LINQ |
| 6 | `Lab_Property` | The different kinds of C# properties |
| 7 | `Lab_StudentGrade_Inheritance` | Inheritance and polymorphism |
| 8 | `Lab_StudentGrade_Interfaces` | Interfaces and programming to a contract |
| 9 | `Lab_Temperature` | Property-based unit conversion (C / F / K) |

## Requirements

- [.NET SDK 8.0](https://dotnet.microsoft.com/download) or later.

Check your installation:

```bash
dotnet --version
```

## How to Run a Lab

Each lab is independent. Move into its folder and run it:

```bash
cd Lab_AlarmClock
dotnet run
```

Repeat for any other lab by replacing the folder name.

## Project Structure

```
DotNetLabs/
├── Lab_AlarmClock/
│   ├── Lab_AlarmClock.csproj
│   ├── Program.cs
│   └── README.md
├── Lab_Classes/
├── Lab_Encapsulation/
├── Lab_PhoneGrid/
├── Lab_PhoneList/
├── Lab_Property/
├── Lab_StudentGrade_Inheritance/
├── Lab_StudentGrade_Interfaces/
└── Lab_Temperature/
```

Each lab's own `README.md` explains its goal, the concepts it covers, and the expected output.
