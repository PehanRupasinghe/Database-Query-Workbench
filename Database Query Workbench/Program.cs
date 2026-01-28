using DatabaseQueryWorkbench.Managers;
using DatabaseQueryWorkbench.Theming;

namespace DatabaseQueryWorkbench
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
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

            // Load query history and favorites
            QueryHistoryManager.Instance.Load();
            FavoritesManager.Instance.Load();

            // Prune old history entries based on retention setting
            int retentionDays = Properties.Settings.Default.HistoryRetentionDays;
            QueryHistoryManager.Instance.PruneOldEntries(retentionDays);

            Application.Run(new FrmMain());
        }
    }
}