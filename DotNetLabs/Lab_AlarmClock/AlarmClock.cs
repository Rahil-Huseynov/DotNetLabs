namespace Lab_AlarmClock;

// A simple AlarmClock class that keeps a current time and an alarm time.
// The clock can "tick" forward minute by minute and rings when the
// current time matches the alarm time.
public class AlarmClock
{
    private int _hours;
    private int _minutes;

    public int AlarmHours { get; private set; }
    public int AlarmMinutes { get; private set; }
    public bool AlarmEnabled { get; private set; }

    public AlarmClock(int hours, int minutes)
    {
        SetTime(hours, minutes);
    }

    // Sets the current clock time with validation.
    public void SetTime(int hours, int minutes)
    {
        if (hours < 0 || hours > 23)
            throw new ArgumentOutOfRangeException(nameof(hours), "Hours must be between 0 and 23.");
        if (minutes < 0 || minutes > 59)
            throw new ArgumentOutOfRangeException(nameof(minutes), "Minutes must be between 0 and 59.");

        _hours = hours;
        _minutes = minutes;
    }

    // Configures and enables the alarm.
    public void SetAlarm(int hours, int minutes)
    {
        if (hours < 0 || hours > 23)
            throw new ArgumentOutOfRangeException(nameof(hours), "Hours must be between 0 and 23.");
        if (minutes < 0 || minutes > 59)
            throw new ArgumentOutOfRangeException(nameof(minutes), "Minutes must be between 0 and 59.");

        AlarmHours = hours;
        AlarmMinutes = minutes;
        AlarmEnabled = true;
    }

    public void DisableAlarm() => AlarmEnabled = false;

    // Advances the clock by one minute and wraps around at midnight.
    public void Tick()
    {
        _minutes++;
        if (_minutes >= 60)
        {
            _minutes = 0;
            _hours++;
            if (_hours >= 24)
                _hours = 0;
        }
    }

    public bool IsRinging =>
        AlarmEnabled && _hours == AlarmHours && _minutes == AlarmMinutes;

    public string CurrentTime => $"{_hours:D2}:{_minutes:D2}";
}
