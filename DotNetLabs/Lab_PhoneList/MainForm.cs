namespace Lab_PhoneList;

// Graphical interface for the PhoneList lab.
// The user can add and remove contacts and search the list. The contacts are
// always shown sorted by name in the list box.
public class MainForm : Form
{
    private readonly PhoneList _phoneList = new();

    private readonly TextBox _nameBox = new() { Width = 150 };
    private readonly TextBox _phoneBox = new() { Width = 150 };
    private readonly TextBox _searchBox = new() { Width = 150 };

    private readonly Button _addButton = new() { Text = "Add", Width = 90, Height = 32 };
    private readonly Button _removeButton = new() { Text = "Remove selected", Width = 130, Height = 32 };
    private readonly Button _searchButton = new() { Text = "Search", Width = 90, Height = 32 };

    private readonly ListBox _list = new()
    {
        Dock = DockStyle.Fill,
        Font = new Font("Consolas", 11),
        BackColor = Color.FromArgb(248, 249, 250)
    };

    private readonly Label _countLabel = new()
    {
        Dock = DockStyle.Bottom,
        Height = 28,
        TextAlign = ContentAlignment.MiddleLeft,
        Padding = new Padding(8, 0, 0, 0),
        ForeColor = Color.Gray
    };

    public MainForm()
    {
        Text = "Phone List";
        Width = 520;
        Height = 480;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        Controls.Add(_list);
        Controls.Add(_countLabel);
        Controls.Add(BuildInputPanel());

        _addButton.Click += OnAdd;
        _removeButton.Click += OnRemove;
        _searchButton.Click += OnSearch;

        // Seed a few contacts so the list is not empty on startup.
        _phoneList.Add("Alice", "555-0101");
        _phoneList.Add("Bob", "555-0102");
        _phoneList.Add("Charlie", "555-0103");
        Refresh();
    }

    private Panel BuildInputPanel()
    {
        var panel = new Panel { Dock = DockStyle.Top, Height = 130, Padding = new Padding(12) };

        var layout = new TableLayoutPanel { Dock = DockStyle.Top, ColumnCount = 3, RowCount = 3, AutoSize = true };
        layout.Controls.Add(new Label { Text = "Name:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(_nameBox, 1, 0);
        layout.Controls.Add(_addButton, 2, 0);

        layout.Controls.Add(new Label { Text = "Phone:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(_phoneBox, 1, 1);
        layout.Controls.Add(_removeButton, 2, 1);

        layout.Controls.Add(new Label { Text = "Search:", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 2);
        layout.Controls.Add(_searchBox, 1, 2);
        layout.Controls.Add(_searchButton, 2, 2);

        panel.Controls.Add(layout);
        return panel;
    }

    private void OnAdd(object? sender, EventArgs e)
    {
        try
        {
            _phoneList.Add(_nameBox.Text.Trim(), _phoneBox.Text.Trim());
            _nameBox.Clear();
            _phoneBox.Clear();
            Refresh();
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message, "Invalid input", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void OnRemove(object? sender, EventArgs e)
    {
        if (_list.SelectedItem is null)
        {
            MessageBox.Show("Please select a contact first.", "Remove", MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        // The list item is formatted as "Name - Phone"; take the name part.
        string selected = _list.SelectedItem.ToString() ?? string.Empty;
        string name = selected.Split('-')[0].Trim();
        _phoneList.Remove(name);
        Refresh();
    }

    private void OnSearch(object? sender, EventArgs e)
    {
        var found = _phoneList.Search(_searchBox.Text.Trim());
        MessageBox.Show(
            found is not null ? $"Found: {found}" : "Contact not found.",
            "Search result",
            MessageBoxButtons.OK,
            found is not null ? MessageBoxIcon.Information : MessageBoxIcon.Warning);
    }

    private new void Refresh()
    {
        _list.Items.Clear();
        foreach (var contact in _phoneList.Contacts)
            _list.Items.Add(contact.ToString());

        _countLabel.Text = $"Total contacts: {_phoneList.Count}";
    }
}
