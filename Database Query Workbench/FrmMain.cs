using DatabaseQueryWorkbench.Features.EBBSFilesUpload;
using DatabaseQueryWorkbench.Theming;

namespace DatabaseQueryWorkbench
{
    public partial class FrmMain : Form
    {
        /// <summary>
        /// Initializes the main form and registers to receive theme change notifications.
        /// </summary>
        public FrmMain()
        {
            InitializeComponent();
            
            // Subscribe to theme changes
            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        /// <summary>
        /// Opens a new non-modal ODBC query runner window.
        /// </summary>
        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new FrmOdbcQueryRunner();
            frm.Show();
        }

        /// <summary>
        /// Applies the current theme to the form and updates the theme toggle menu text after the form finishes loading.
        /// </summary>
        /// <param name="sender">The source of the load event.</param>
        /// <param name="e">Event data for the load event.</param>
        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Apply current theme on form load
            this.ApplyTheme(ThemeManager.CurrentTheme);
            
            // Update menu text to reflect current theme
            UpdateToggleThemeMenuText();
        }

        /// <summary>
        /// Handles theme change events by applying the new theme and refreshing the theme-toggle menu text.
        /// </summary>
        /// <param name="e">Event data containing the new theme to apply.</param>
        private void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
        {
            // Update theme when it changes
            this.ApplyTheme(e.NewTheme);
            
            // Update menu text
            UpdateToggleThemeMenuText();
        }

        /// <summary>
        /// Toggle the application's theme between Light and Dark and persist the chosen theme to user settings.
        /// </summary>
        private void toggleThemeToolStripMenuItem_Click(object? sender, EventArgs e)
        {
            // Toggle between Light and Dark themes
            ThemeType newTheme = ThemeManager.CurrentTheme.Name == "Light"
                ? ThemeType.Dark
                : ThemeType.Light;

            ThemeManager.SetTheme(newTheme);

            // Save preference
            Properties.Settings.Default.UserTheme = newTheme.ToString();
            Properties.Settings.Default.Save();
        }

        /// <summary>
        /// Updates the theme toggle menu item's text to indicate switching to the opposite theme (for example, "Switch to Dark Mode" or "Switch to Light Mode").
        /// </summary>
        private void UpdateToggleThemeMenuText()
        {
            // Update menu item text to show the action (switch TO the other theme)
            toggleThemeToolStripMenuItem.Text = ThemeManager.CurrentTheme.Name == "Light"
                ? "Switch to &Dark Mode"
                : "Switch to &Light Mode";
        }
    }
}