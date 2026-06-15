# Lab: Encapsulation (Hermetization)

A C# console application that demonstrates **encapsulation** (data hiding) using a `BankAccount` class.

## Goal

Protect the internal state of an object so it can only be changed through safe, validated operations:

- The balance field is `private` and cannot be modified directly from outside.
- Money can only move through `Deposit()` and `Withdraw()`, which enforce rules.
- The balance is exposed as a **read-only** property.

## Concepts Covered

- `private` fields vs. `public` members
- Read-only properties (`Balance`, `Owner`)
- Validation inside methods and constructors
- Protecting invariants (no negative balance, no overdraft)

## How to Run

```bash
cd Lab_Encapsulation
dotnet run
```

## Expected Output

```
=== Encapsulation Demo (Bank Account) ===

Owner  : Alice
Balance: $100.00

Deposited $50.00. New balance: $150.00
Withdrew $30.00. New balance: $120.00
Withdrawal of $500.00 denied. Insufficient funds.

Final balance: $120.00
```
