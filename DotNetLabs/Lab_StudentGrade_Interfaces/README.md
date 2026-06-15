# Lab: Student Grade (Interfaces)

A C# console application that demonstrates **interfaces** using a student grading example.

## Goal

Define an `IGradeable` interface and implement it in two unrelated classes:

- `Student` — stores individual grades.
- `Course` — averages the grades of its enrolled students.

A single `PrintReport(IGradeable)` method then works with both, showing how an
interface decouples behavior from concrete types.

## Concepts Covered

- Declaring and implementing an `interface`
- Programming to an interface, not an implementation
- The same contract on unrelated classes
- `switch` expressions and LINQ `Average`

## How to Run

```bash
cd Lab_StudentGrade_Interfaces
dotnet run
```

## Expected Output

```
=== Student Grade (Interfaces) Demo ===

Alice        | Average: 86.3 | Grade: B
Bob          | Average: 66.0 | Grade: D
Math 101     | Average: 76.2 | Grade: C
```
