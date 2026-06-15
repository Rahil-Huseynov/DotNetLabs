# Lab: Phone Grid

A C# console application that displays a list of contacts as a formatted table (grid).

## Goal

Build a `PhoneGrid` class that stores `PhoneEntry` objects and renders them as an
aligned, bordered table in the console.

## Concepts Covered

- Modeling data with a class (`PhoneEntry`)
- Storing rows in a `List<T>`
- String formatting and alignment (`PadRight`)
- Building a reusable rendering method

## How to Run

```bash
cd Lab_PhoneGrid
dotnet run
```

## Expected Output

```
=== Phone Grid Demo ===

+------+------------------+----------------+--------------+
| ID   | Name             | Phone          | City         |
+------+------------------+----------------+--------------+
| 1    | Alice Johnson    | 555-0101       | London       |
| 2    | Bob Smith        | 555-0102       | Paris        |
| 3    | Charlie Brown    | 555-0103       | Berlin       |
+------+------------------+----------------+--------------+
```
