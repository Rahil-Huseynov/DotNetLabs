# Lab: Phone List

A C# console application that manages a list of contacts (a simple phone book).

## Goal

Build a `PhoneList` class backed by a `List<Contact>` that supports:

- Adding contacts.
- Removing contacts by name.
- Searching for a contact by name.
- Printing all contacts sorted alphabetically.

## Concepts Covered

- Generic collections (`List<T>`)
- LINQ queries (`FirstOrDefault`, `OrderBy`)
- Case-insensitive string comparison
- Nullable reference types (`Contact?`)

## How to Run

```bash
cd Lab_PhoneList
dotnet run
```

## Expected Output

```
=== Phone List Demo ===

Added: Alice (555-0101)
Added: Bob (555-0102)
Added: Charlie (555-0103)

--- Phone List ---
Alice - 555-0101
Bob - 555-0102
Charlie - 555-0103

Searching for 'Bob'...
Found: Bob - 555-0102

Removed: Alice

--- Phone List ---
Bob - 555-0102
Charlie - 555-0103

Total contacts: 2
```
