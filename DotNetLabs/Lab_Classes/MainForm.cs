namespace Lab_Classes;

// Graphical interface for the Classes lab.
// The user chooses a shape, enters its dimensions and the form creates the
// matching object and displays the calculated results.
public class MainForm : Form
{
    private readonly ComboBox _shapeBox = new()
    {
        DropDownStyle = ComboBoxStyle.DropDownList,
        Width = 160
    };

    private readonly NumericUpDown _value1 = new() { Minimum = 0, Maximum = 10000, DecimalPlaces = 2, Width = 120, Value = 5 };
    private readonly NumericUpDown _value2 = new() { Minimum = 0, Maximum = 10000, DecimalPlaces = 2, Width = 120, Value = 3 };
    private readonly Label _label1 = new() { Text = "Width:", AutoSize = true, Anchor = AnchorStyles.Left };
    private readonly Label _label2 = new() { Text = "Height:", AutoSize = true, Anchor = AnchorStyles.Left };

    private readonly Button _calculate = new() { Text = "Calculate", Width = 120, Height = 36 };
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
        Text = "Classes Demo";
        Width = 460;
        Height = 420;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        _shapeBox.Items.AddRange(new object[] { "Rectangle", "Circle" });
        _shapeBox.SelectedIndex = 0;
        _shapeBox.SelectedIndexChanged += (_, _) => UpdateLabels();

        Controls.Add(_output);
        Controls.Add(BuildInputPanel());

        _calculate.Click += OnCalculate;
        UpdateLabels();
    }

    private Panel BuildInputPanel()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 150, Padding = new Padding(16) };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 2,
            RowCount = 4,
            AutoSize = true
        };

        layout.Controls.Add(new Label { Text = "Shape:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(_shapeBox, 1, 0);
        layout.Controls.Add(_label1, 0, 1);
        layout.Controls.Add(_value1, 1, 1);
        layout.Controls.Add(_label2, 0, 2);
        layout.Controls.Add(_value2, 1, 2);
        layout.Controls.Add(_calculate, 1, 3);

        panel.Controls.Add(layout);
        return panel;
    }

    private void UpdateLabels()
    {
        bool isCircle = _shapeBox.SelectedItem?.ToString() == "Circle";
        _label1.Text = isCircle ? "Radius:" : "Width:";
        _label2.Visible = !isCircle;
        _value2.Visible = !isCircle;
    }

    private void OnCalculate(object? sender, EventArgs e)
    {
        if (_shapeBox.SelectedItem?.ToString() == "Circle")
        {
            var circle = new Circle((double)_value1.Value);
            _output.Text =
                $"{circle}\r\n" +
                $"Area          : {circle.GetArea():F2}\r\n" +
                $"Circumference : {circle.GetCircumference():F2}";
        }
        else
        {
            var rectangle = new Rectangle((double)_value1.Value, (double)_value2.Value);
            _output.Text =
                $"{rectangle}\r\n" +
                $"Area       : {rectangle.GetArea()}\r\n" +
                $"Perimeter  : {rectangle.GetPerimeter()}\r\n" +
                $"Is square? : {rectangle.IsSquare()}";
        }
    }
}
