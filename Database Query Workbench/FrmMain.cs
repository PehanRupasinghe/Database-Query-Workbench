using DatabaseQueryWorkbench.Features.EBBSFilesUpload;
using DatabaseQueryWorkbench.Theming;

namespace DatabaseQueryWorkbench
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            
            // Subscribe to theme changes
            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new FrmOdbcQueryRunner();
            frm.Show();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Apply current theme on form load
            this.ApplyTheme(ThemeManager.CurrentTheme);
            
            // Update menu text to reflect current theme
            UpdateToggleThemeMenuText();
        }

        private void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
        {
            // Update theme when it changes
            this.ApplyTheme(e.NewTheme);
            
            // Update menu text
            UpdateToggleThemeMenuText();
        }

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

        private void UpdateToggleThemeMenuText()
        {
            // Update menu item text to show the action (switch TO the other theme)
            toggleThemeToolStripMenuItem.Text = ThemeManager.CurrentTheme.Name == "Light"
                ? "Switch to &Dark Mode"
                : "Switch to &Light Mode";
        }
    }
}
