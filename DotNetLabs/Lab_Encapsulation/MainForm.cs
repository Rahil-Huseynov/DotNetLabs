namespace Lab_Encapsulation;

// Graphical interface for the Encapsulation lab.
// The balance is held privately inside the BankAccount object; the form can
// only change it through the public Deposit and Withdraw methods.
public class MainForm : Form
{
    private BankAccount _account = new("Alice", 100m);

    private readonly Label _balanceLabel = new()
    {
        Font = new Font("Segoe UI", 28, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Top,
        Height = 90,
        ForeColor = Color.FromArgb(33, 37, 41)
    };

    private readonly NumericUpDown _amount = new()
    {
        Minimum = 0,
        Maximum = 100000,
        DecimalPlaces = 2,
        Width = 140,
        Value = 50
    };

    private readonly Button _deposit = new() { Text = "Deposit", Width = 100, Height = 36 };
    private readonly Button _withdraw = new() { Text = "Withdraw", Width = 100, Height = 36 };

    private readonly ListBox _log = new()
    {
        Dock = DockStyle.Fill,
        Font = new Font("Consolas", 10),
        BackColor = Color.FromArgb(248, 249, 250)
    };

    public MainForm()
    {
        Text = "Bank Account (Encapsulation)";
        Width = 460;
        Height = 440;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        Controls.Add(_log);
        Controls.Add(BuildControlPanel());
        Controls.Add(_balanceLabel);

        _deposit.Click += (_, _) => Run(() => _account.Deposit((decimal)_amount.Value));
        _withdraw.Click += (_, _) => Run(() => _account.Withdraw((decimal)_amount.Value));

        UpdateBalance();
        _log.Items.Add($"Account opened for {_account.Owner} with {_account.Balance:C}");
    }

    private Panel BuildControlPanel()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 70, Padding = new Padding(16) };

        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };
        flow.Controls.Add(new Label { Text = "Amount:", AutoSize = true, Margin = new Padding(0, 10, 8, 0) });
        flow.Controls.Add(_amount);
        flow.Controls.Add(_deposit);
        flow.Controls.Add(_withdraw);

        panel.Controls.Add(flow);
        return panel;
    }

    private void Run(Func<string> operation)
    {
        try
        {
            string message = operation();
            _log.Items.Add(message);
            _log.TopIndex = _log.Items.Count - 1;
            UpdateBalance();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void UpdateBalance() => _balanceLabel.Text = _account.Balance.ToString("C");
}
