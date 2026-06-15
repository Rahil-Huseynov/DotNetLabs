using System.ComponentModel;

namespace Lab_PhoneGrid;

// Graphical interface for the PhoneGrid lab.
// The phone entries are displayed in a real DataGridView (table) instead of
// a text-based grid. The user can add new rows through the input fields.
public class MainForm : Form
{
    private readonly BindingList<PhoneEntry> _entries = new();
    private readonly DataGridView _grid = new()
    {
        Dock = DockStyle.Fill,
        ReadOnly = true,
        AllowUserToAddRows = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect,
        BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None,
        RowHeadersVisible = false
    };

    private readonly TextBox _nameBox = new() { Width = 130 };
    private readonly TextBox _phoneBox = new() { Width = 110 };
    private readonly TextBox _cityBox = new() { Width = 110 };
    private readonly Button _addButton = new() { Text = "Add row", Width = 90, Height = 30 };

    private int _nextId = 1;

    public MainForm()
    {
        Text = "Phone Grid";
        Width = 640;
        Height = 460;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        _grid.DataSource = _entries;
        Controls.Add(_grid);
        Controls.Add(BuildInputPanel());

        _addButton.Click += OnAdd;

        Add("Alice Johnson", "555-0101", "London");
        Add("Bob Smith", "555-0102", "Paris");
        Add("Charlie Brown", "555-0103", "Berlin");
    }

    private Panel BuildInputPanel()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 60, Padding = new Padding(10) };
        var flow = new FlowLayoutPanel { Dock = DockStyle.Fill, FlowDirection = FlowDirection.LeftToRight };

        flow.Controls.Add(new Label { Text = "Name:", AutoSize = true, Margin = new Padding(0, 8, 4, 0) });
        flow.Controls.Add(_nameBox);
        flow.Controls.Add(new Label { Text = "Phone:", AutoSize = true, Margin = new Padding(8, 8, 4, 0) });
        flow.Controls.Add(_phoneBox);
        flow.Controls.Add(new Label { Text = "City:", AutoSize = true, Margin = new Padding(8, 8, 4, 0) });
        flow.Controls.Add(_cityBox);
        flow.Controls.Add(_addButton);

        panel.Controls.Add(flow);
        return panel;
    }

    private void Add(string name, string phone, string city) =>
        _entries.Add(new PhoneEntry(_nextId++, name, phone, city));

    private void OnAdd(object? sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(_nameBox.Text))
        {
            MessageBox.Show("Name is required.", "Add row", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        Add(_nameBox.Text.Trim(), _phoneBox.Text.Trim(), _cityBox.Text.Trim());
        _nameBox.Clear();
        _phoneBox.Clear();
        _cityBox.Clear();
    }
}
