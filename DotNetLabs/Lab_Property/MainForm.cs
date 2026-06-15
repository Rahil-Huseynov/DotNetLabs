namespace Lab_Property;

// Graphical interface for the Properties lab.
// As the user fills in the fields, a Person object is built and its computed
// properties (FullName, IsAdult, CreatedAt) are displayed. The Age setter's
// validation is surfaced through a message box.
public class MainForm : Form
{
    private readonly TextBox _firstName = new() { Width = 160 };
    private readonly TextBox _lastName = new() { Width = 160 };
    private readonly NumericUpDown _age = new() { Minimum = 0, Maximum = 200, Width = 160, Value = 25 };
    private readonly Button _build = new() { Text = "Create person", Width = 160, Height = 36 };

    private readonly TextBox _output = new()
    {
        Multiline = true,
        ReadOnly = true,
        Dock = DockStyle.Fill,
        Font = new Font("Consolas", 11),
        ScrollBars = ScrollBars.Vertical,
        BackColor = Color.FromArgb(248, 249, 250)
    };

    public MainForm()
    {
        Text = "Properties Demo";
        Width = 460;
        Height = 420;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        _firstName.Text = "Alice";
        _lastName.Text = "Johnson";

        Controls.Add(_output);
        Controls.Add(BuildInputPanel());

        _build.Click += OnBuild;
    }

    private Panel BuildInputPanel()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 170, Padding = new Padding(16) };
        var layout = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 2, RowCount = 4, AutoSize = true };

        layout.Controls.Add(new Label { Text = "First name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(_firstName, 1, 0);
        layout.Controls.Add(new Label { Text = "Last name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(_lastName, 1, 1);
        layout.Controls.Add(new Label { Text = "Age:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        layout.Controls.Add(_age, 1, 2);
        layout.Controls.Add(_build, 1, 3);

        panel.Controls.Add(layout);
        return panel;
    }

    private void OnBuild(object? sender, EventArgs e)
    {
        try
        {
            var person = new Person
            {
                FirstName = _firstName.Text.Trim(),
                LastName = _lastName.Text.Trim(),
                Age = (int)_age.Value
            };

            _output.Text =
                $"Full name : {person.FullName}\r\n" +
                $"Age       : {person.Age}\r\n" +
                $"Is adult? : {person.IsAdult}\r\n" +
                $"Created   : {person.CreatedAt:yyyy-MM-dd HH:mm:ss}";
        }
        catch (ArgumentOutOfRangeException ex)
        {
            MessageBox.Show(ex.Message, "Validation error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
