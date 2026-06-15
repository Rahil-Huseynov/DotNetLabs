namespace Lab_AlarmClock;

// Graphical interface for the AlarmClock lab.
// The user sets a start time and an alarm time, then starts a timer that
// ticks the clock forward once per second. When the alarm time is reached
// the form shows a ringing message.
public class MainForm : Form
{
    private readonly NumericUpDown _clockHours = new() { Minimum = 0, Maximum = 23, Width = 60 };
    private readonly NumericUpDown _clockMinutes = new() { Minimum = 0, Maximum = 59, Width = 60 };
    private readonly NumericUpDown _alarmHours = new() { Minimum = 0, Maximum = 23, Width = 60 };
    private readonly NumericUpDown _alarmMinutes = new() { Minimum = 0, Maximum = 59, Width = 60 };

    private readonly Label _display = new()
    {
        Text = "00:00",
        Font = new Font("Segoe UI", 48, FontStyle.Bold),
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Top,
        Height = 120,
        ForeColor = Color.FromArgb(33, 37, 41)
    };

    private readonly Label _status = new()
    {
        Text = "Idle",
        Font = new Font("Segoe UI", 12, FontStyle.Regular),
        TextAlign = ContentAlignment.MiddleCenter,
        Dock = DockStyle.Top,
        Height = 40,
        ForeColor = Color.Gray
    };

    private readonly Button _startButton = new() { Text = "Start", Width = 100, Height = 36 };
    private readonly Button _stopButton = new() { Text = "Stop", Width = 100, Height = 36, Enabled = false };

    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1000 };
    private AlarmClock? _clock;

    public MainForm()
    {
        Text = "Alarm Clock";
        Width = 480;
        Height = 460;
        StartPosition = FormStartPosition.CenterScreen;
        BackColor = Color.White;

        Controls.Add(BuildControlPanel());
        Controls.Add(_status);
        Controls.Add(_display);

        _clockHours.Value = 7;
        _clockMinutes.Value = 58;
        _alarmHours.Value = 8;
        _alarmMinutes.Value = 0;

        _startButton.Click += OnStart;
        _stopButton.Click += OnStop;
        _timer.Tick += OnTimerTick;
    }

    private Panel BuildControlPanel()
    {
        var panel = new Panel { Dock = DockStyle.Fill, Padding = new Padding(20) };

        var layout = new TableLayoutPanel
        {
            Dock = DockStyle.Top,
            ColumnCount = 3,
            RowCount = 3,
            AutoSize = true
        };

        layout.Controls.Add(new Label { Text = "Start time (h:m):", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 0);
        layout.Controls.Add(_clockHours, 1, 0);
        layout.Controls.Add(_clockMinutes, 2, 0);

        layout.Controls.Add(new Label { Text = "Alarm time (h:m):", AutoSize = true, Anchor = AnchorStyles.Left }, 0, 1);
        layout.Controls.Add(_alarmHours, 1, 1);
        layout.Controls.Add(_alarmMinutes, 2, 1);

        var buttons = new FlowLayoutPanel { AutoSize = true, Dock = DockStyle.Bottom };
        buttons.Controls.Add(_startButton);
        buttons.Controls.Add(_stopButton);

        panel.Controls.Add(buttons);
        panel.Controls.Add(layout);
        return panel;
    }

    private void OnStart(object? sender, EventArgs e)
    {
        _clock = new AlarmClock((int)_clockHours.Value, (int)_clockMinutes.Value);
        _clock.SetAlarm((int)_alarmHours.Value, (int)_alarmMinutes.Value);

        _display.Text = _clock.CurrentTime;
        _status.Text = $"Running... alarm at {_alarmHours.Value:00}:{_alarmMinutes.Value:00}";
        _status.ForeColor = Color.SeaGreen;

        _startButton.Enabled = false;
        _stopButton.Enabled = true;
        _timer.Start();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        if (_clock is null) return;

        _clock.Tick();
        _display.Text = _clock.CurrentTime;

        if (_clock.IsRinging)
        {
            _status.Text = "RING RING! Wake up!";
            _status.ForeColor = Color.OrangeRed;
            _clock.DisableAlarm();
            _timer.Stop();
            _startButton.Enabled = true;
            _stopButton.Enabled = false;
            MessageBox.Show("Wake up!", "Alarm", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
    }

    private void OnStop(object? sender, EventArgs e)
    {
        _timer.Stop();
        _status.Text = "Stopped";
        _status.ForeColor = Color.Gray;
        _startButton.Enabled = true;
        _stopButton.Enabled = false;
    }
}
