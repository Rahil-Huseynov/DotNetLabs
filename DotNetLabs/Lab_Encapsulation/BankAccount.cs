namespace Lab_Encapsulation;

// Demonstrates encapsulation: the internal balance is private and can only
// be changed through controlled methods that enforce business rules.
public class BankAccount
{
    private decimal _balance;          // hidden state
    private readonly string _owner;

    public BankAccount(string owner, decimal initialBalance = 0)
    {
        if (string.IsNullOrWhiteSpace(owner))
            throw new ArgumentException("Owner name is required.", nameof(owner));
        if (initialBalance < 0)
            throw new ArgumentException("Initial balance cannot be negative.", nameof(initialBalance));

        _owner = owner;
        _balance = initialBalance;
    }

    // Read-only access to the balance from the outside.
    public decimal Balance => _balance;

    public string Owner => _owner;

    // Returns a message describing the result of the operation.
    public string Deposit(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Deposit amount must be positive.", nameof(amount));

        _balance += amount;
        return $"Deposited {amount:C}. New balance: {_balance:C}";
    }

    public string Withdraw(decimal amount)
    {
        if (amount <= 0)
            throw new ArgumentException("Withdrawal amount must be positive.", nameof(amount));
        if (amount > _balance)
            return $"Withdrawal of {amount:C} denied. Insufficient funds.";

        _balance -= amount;
        return $"Withdrew {amount:C}. New balance: {_balance:C}";
    }
}
