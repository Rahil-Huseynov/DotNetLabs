# Lab: Student Grade (Inheritance)

A C# console application that demonstrates **inheritance** and **polymorphism** using a
student grading example.

## Goal

Build a class hierarchy:

- `Person` (base class) with a `Name` and a virtual `Describe()` method.
- `Student : Person` that stores grades and computes an average and a letter grade.
- `GraduateStudent : Student` that adds a research topic.

Then treat all of them as `Person` to show polymorphism.

## Concepts Covered

- Base and derived classes (`: base`)
- `virtual` and `override` methods
- Polymorphism through a `List<Person>`
- `switch` expressions for grade ranges

## How to Run

```bash
cd Lab_StudentGrade_Inheritance
dotnet run
```

## Expected Output

```
=== Student Grade (Inheritance) Demo ===

Student: Alice | Average: 86.3 | Grade: B
Student: Bob | Average: 88.0 | Grade: B | Research: Machine Learning
```
