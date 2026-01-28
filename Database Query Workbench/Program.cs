using DatabaseQueryWorkbench.Theming;

namespace DatabaseQueryWorkbench
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// <summary>
        /// Application entry point: initializes application configuration, applies the persisted user theme, and starts the main window.
        /// </summary>
        /// <remarks>
        /// Reads the saved theme from settings (defaults to "Light" if missing or invalid), sets that theme via ThemeManager, and then runs the main form.
        /// </remarks>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            // Initialize theme from saved preference
            string savedTheme = Properties.Settings.Default.UserTheme ?? "Light";
            ThemeType themeType = Enum.TryParse<ThemeType>(savedTheme, out var parsed)
                ? parsed
                : ThemeType.Light;
            ThemeManager.SetTheme(themeType);

            Application.Run(new FrmMain());
        }
    }
}