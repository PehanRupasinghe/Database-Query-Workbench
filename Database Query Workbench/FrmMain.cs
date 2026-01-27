namespace DatabaseQueryWorkbench
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
            
            // Subscribe to theme changes
            ThemeManager.OnThemeChanged += (s, e) => ApplyCurrentTheme();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            var frm = new FrmOdbcQueryRunner();
            frm.Show();
        }

        private void FrmMain_Load(object sender, EventArgs e)
        {
            // Apply initial theme
            ApplyCurrentTheme();
        }

        private void btnToggleTheme_Click(object sender, EventArgs e)
        {
            // Toggle the theme
            ThemeManager.CurrentTheme = ThemeManager.CurrentTheme == ThemeMode.Light 
                ? ThemeMode.Dark 
                : ThemeMode.Light;
            
            // Update button text
            UpdateThemeButtonText();
        }

        private void ApplyCurrentTheme()
        {
            ThemeManager.ApplyTheme(this);
            UpdateThemeButtonText();
        }

        private void UpdateThemeButtonText()
        {
            btnToggleTheme.Text = ThemeManager.CurrentTheme == ThemeMode.Light 
                ? "Switch to Dark Mode" 
                : "Switch to Light Mode";
        }
    }
}
