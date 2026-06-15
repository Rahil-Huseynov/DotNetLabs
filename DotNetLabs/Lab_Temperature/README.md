# Lab: Temperature

A C# console application that converts temperatures between Celsius, Fahrenheit, and Kelvin.

## Goal

Build a `Temperature` class that:

- Stores the value internally in Celsius.
- Exposes `Fahrenheit` and `Kelvin` as properties that convert automatically.
- Allows setting the temperature in any unit.
- Rejects values below absolute zero (-273.15 C).

## Concepts Covered

- Properties with both `get` and `set` conversions
- Keeping a single source of truth (Celsius) and computing the rest
- Validation against a physical limit (absolute zero)
- Formatting numbers with `:F2`

## How to Run

```bash
cd Lab_Temperature
dotnet run
```

## Expected Output

```
=== Temperature Converter Demo ===

From 25 Celsius:
  Celsius    : 25.00 C
  Fahrenheit : 77.00 F
  Kelvin     : 298.15 K

After setting to 212 Fahrenheit:
  Celsius    : 100.00 C
  Kelvin     : 373.15 K

Validation worked: Temperature cannot be below absolute zero (-273.15 C). (Parameter 'value')
```
