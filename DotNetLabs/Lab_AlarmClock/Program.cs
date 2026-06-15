namespace Lab_AlarmClock;

internal static class Program
{
    // The entry point of the WinForms application.
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        Application.Run(new MainForm());
    }
}
