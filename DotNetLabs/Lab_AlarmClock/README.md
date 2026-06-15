# Lab: Alarm Clock

A C# console application that demonstrates basic class design by simulating an alarm clock.

## Goal

Build an `AlarmClock` class that:

- Stores a current time (hours and minutes).
- Stores a configurable alarm time that can be enabled or disabled.
- Advances minute by minute with a `Tick()` method (wrapping around at midnight).
- Rings when the current time equals the alarm time.

## Concepts Covered

- Class fields, properties, and constructors
- Input validation with exceptions
- Read-only computed properties (`CurrentTime`, `IsRinging`)
- Encapsulating state-changing behavior in methods

## How to Run

```bash
cd Lab_AlarmClock
dotnet run
```

## Expected Output

```
=== Alarm Clock Simulation ===

Start time : 07:58
Alarm set  : 08:00

Tick -> 07:58
Tick -> 07:59
Tick -> 08:00
>>> RING RING! Wake up! <<<
Tick -> 08:01
Tick -> 08:02

Simulation finished.
```
