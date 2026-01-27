using System;
using System.Drawing;
using System.Windows.Forms;

namespace DatabaseQueryWorkbench
{
    public enum ThemeMode
    {
        Light,
        Dark
    }

    public static class ThemeManager
    {
        private static ThemeMode _currentTheme = ThemeMode.Light;

        public static ThemeMode CurrentTheme
        {
            get => _currentTheme;
            set
            {
                _currentTheme = value;
                OnThemeChanged?.Invoke(null, EventArgs.Empty);
            }
        }

        public static event EventHandler? OnThemeChanged;

        // Light theme colors
        private static class LightTheme
        {
            public static readonly Color FormBackground = Color.White;
            public static readonly Color ControlBackground = Color.White;
            public static readonly Color TextColor = Color.Black;
            public static readonly Color GroupBoxBackground = Color.Transparent;
            public static readonly Color ButtonBackground = Color.FromArgb(31, 118, 189);
            public static readonly Color ButtonForeground = Color.White;
            public static readonly Color ButtonHover = Color.FromArgb(45, 66, 91);
            public static readonly Color DataGridBackground = Color.White;
            public static readonly Color DataGridHeaderBackground = Color.FromArgb(223, 232, 240);
            public static readonly Color DataGridHeaderForeground = Color.Black;
            public static readonly Color DataGridCellBackground = Color.White;
            public static readonly Color DataGridCellForeground = Color.Black;
            public static readonly Color DataGridSelection = Color.FromArgb(31, 118, 189);
            public static readonly Color DataGridSelectionForeground = Color.White;
            public static readonly Color DataGridGrid = Color.WhiteSmoke;
            public static readonly Color RichTextBoxBackground = Color.White;
            public static readonly Color RichTextBoxForeground = Color.Black;
            public static readonly Color ExecutionLogBackground = Color.FromArgb(34, 45, 50);
            public static readonly Color ExecutionLogForeground = Color.White;
            public static readonly Color LoadingBackground = Color.FromArgb(34, 45, 50);
        }

        // Dark theme colors
        private static class DarkTheme
        {
            public static readonly Color FormBackground = Color.FromArgb(30, 30, 30);
            public static readonly Color ControlBackground = Color.FromArgb(45, 45, 48);
            public static readonly Color TextColor = Color.FromArgb(241, 241, 241);
            public static readonly Color GroupBoxBackground = Color.Transparent;
            public static readonly Color ButtonBackground = Color.FromArgb(0, 122, 204);
            public static readonly Color ButtonForeground = Color.White;
            public static readonly Color ButtonHover = Color.FromArgb(28, 151, 234);
            public static readonly Color DataGridBackground = Color.FromArgb(37, 37, 38);
            public static readonly Color DataGridHeaderBackground = Color.FromArgb(51, 51, 55);
            public static readonly Color DataGridHeaderForeground = Color.FromArgb(241, 241, 241);
            public static readonly Color DataGridCellBackground = Color.FromArgb(37, 37, 38);
            public static readonly Color DataGridCellForeground = Color.FromArgb(241, 241, 241);
            public static readonly Color DataGridSelection = Color.FromArgb(0, 122, 204);
            public static readonly Color DataGridSelectionForeground = Color.White;
            public static readonly Color DataGridGrid = Color.FromArgb(51, 51, 55);
            public static readonly Color RichTextBoxBackground = Color.FromArgb(30, 30, 30);
            public static readonly Color RichTextBoxForeground = Color.FromArgb(241, 241, 241);
            public static readonly Color ExecutionLogBackground = Color.FromArgb(30, 30, 30);
            public static readonly Color ExecutionLogForeground = Color.FromArgb(241, 241, 241);
            public static readonly Color LoadingBackground = Color.FromArgb(45, 45, 48);
        }

        public static Color FormBackground => CurrentTheme == ThemeMode.Light ? LightTheme.FormBackground : DarkTheme.FormBackground;
        public static Color ControlBackground => CurrentTheme == ThemeMode.Light ? LightTheme.ControlBackground : DarkTheme.ControlBackground;
        public static Color TextColor => CurrentTheme == ThemeMode.Light ? LightTheme.TextColor : DarkTheme.TextColor;
        public static Color GroupBoxBackground => CurrentTheme == ThemeMode.Light ? LightTheme.GroupBoxBackground : DarkTheme.GroupBoxBackground;
        public static Color ButtonBackground => CurrentTheme == ThemeMode.Light ? LightTheme.ButtonBackground : DarkTheme.ButtonBackground;
        public static Color ButtonForeground => CurrentTheme == ThemeMode.Light ? LightTheme.ButtonForeground : DarkTheme.ButtonForeground;
        public static Color ButtonHover => CurrentTheme == ThemeMode.Light ? LightTheme.ButtonHover : DarkTheme.ButtonHover;
        public static Color DataGridBackground => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridBackground : DarkTheme.DataGridBackground;
        public static Color DataGridHeaderBackground => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridHeaderBackground : DarkTheme.DataGridHeaderBackground;
        public static Color DataGridHeaderForeground => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridHeaderForeground : DarkTheme.DataGridHeaderForeground;
        public static Color DataGridCellBackground => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridCellBackground : DarkTheme.DataGridCellBackground;
        public static Color DataGridCellForeground => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridCellForeground : DarkTheme.DataGridCellForeground;
        public static Color DataGridSelection => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridSelection : DarkTheme.DataGridSelection;
        public static Color DataGridSelectionForeground => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridSelectionForeground : DarkTheme.DataGridSelectionForeground;
        public static Color DataGridGrid => CurrentTheme == ThemeMode.Light ? LightTheme.DataGridGrid : DarkTheme.DataGridGrid;
        public static Color RichTextBoxBackground => CurrentTheme == ThemeMode.Light ? LightTheme.RichTextBoxBackground : DarkTheme.RichTextBoxBackground;
        public static Color RichTextBoxForeground => CurrentTheme == ThemeMode.Light ? LightTheme.RichTextBoxForeground : DarkTheme.RichTextBoxForeground;
        public static Color ExecutionLogBackground => CurrentTheme == ThemeMode.Light ? LightTheme.ExecutionLogBackground : DarkTheme.ExecutionLogBackground;
        public static Color ExecutionLogForeground => CurrentTheme == ThemeMode.Light ? LightTheme.ExecutionLogForeground : DarkTheme.ExecutionLogForeground;
        public static Color LoadingBackground => CurrentTheme == ThemeMode.Light ? LightTheme.LoadingBackground : DarkTheme.LoadingBackground;

        public static void ApplyTheme(Form form)
        {
            // Apply theme to the form
            form.BackColor = FormBackground;
            form.ForeColor = TextColor;

            // Apply theme to all controls recursively
            ApplyThemeToControls(form.Controls);
        }

        private static void ApplyThemeToControls(Control.ControlCollection controls)
        {
            foreach (Control control in controls)
            {
                // Handle specific control types
                if (control is Button button)
                {
                    button.BackColor = ButtonBackground;
                    button.ForeColor = ButtonForeground;
                    button.FlatAppearance.MouseOverBackColor = ButtonHover;
                }
                else if (control is GroupBox groupBox)
                {
                    groupBox.BackColor = GroupBoxBackground;
                    groupBox.ForeColor = TextColor;
                }
                else if (control is Label label)
                {
                    label.ForeColor = TextColor;
                    if (label.BackColor != Color.Transparent)
                    {
                        label.BackColor = ControlBackground;
                    }
                }
                else if (control is TextBox textBox && !textBox.ReadOnly)
                {
                    textBox.BackColor = ControlBackground;
                    textBox.ForeColor = TextColor;
                }
                else if (control is NumericUpDown numericUpDown)
                {
                    numericUpDown.BackColor = ControlBackground;
                    numericUpDown.ForeColor = TextColor;
                }
                else if (control is DataGridView dgv)
                {
                    ApplyThemeToDataGridView(dgv);
                }
                else if (control is RichTextBox rtb && rtb.Name == "txtExecutionLog")
                {
                    // Special handling for execution log - keep dark in light mode too
                    rtb.BackColor = ExecutionLogBackground;
                    rtb.ForeColor = ExecutionLogForeground;
                }
                else if (control is RichTextBox regularRichTextBox)
                {
                    // Regular rich text boxes (query editor)
                    regularRichTextBox.BackColor = RichTextBoxBackground;
                    regularRichTextBox.ForeColor = RichTextBoxForeground;
                }
                else if (control is PictureBox pictureBox)
                {
                    // Loading indicators background
                    pictureBox.BackColor = LoadingBackground;
                }
                else
                {
                    // Default for other controls
                    if (control.BackColor != Color.Transparent)
                    {
                        control.BackColor = ControlBackground;
                    }
                    control.ForeColor = TextColor;
                }

                // Recursively apply to child controls
                if (control.HasChildren)
                {
                    ApplyThemeToControls(control.Controls);
                }
            }
        }

        private static void ApplyThemeToDataGridView(DataGridView dgv)
        {
            dgv.BackgroundColor = DataGridBackground;
            dgv.GridColor = DataGridGrid;

            // Column headers
            dgv.ColumnHeadersDefaultCellStyle.BackColor = DataGridHeaderBackground;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = DataGridHeaderForeground;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = DataGridSelection;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = DataGridSelectionForeground;

            // Default cell style
            dgv.DefaultCellStyle.BackColor = DataGridCellBackground;
            dgv.DefaultCellStyle.ForeColor = DataGridCellForeground;
            dgv.DefaultCellStyle.SelectionBackColor = DataGridSelection;
            dgv.DefaultCellStyle.SelectionForeColor = DataGridSelectionForeground;

            // Row headers
            dgv.RowHeadersDefaultCellStyle.BackColor = DataGridHeaderBackground;
            dgv.RowHeadersDefaultCellStyle.ForeColor = DataGridHeaderForeground;
            dgv.RowHeadersDefaultCellStyle.SelectionBackColor = DataGridSelection;
            dgv.RowHeadersDefaultCellStyle.SelectionForeColor = DataGridSelectionForeground;

            // Rows default cell style
            dgv.RowsDefaultCellStyle.BackColor = DataGridCellBackground;
            dgv.RowsDefaultCellStyle.ForeColor = DataGridCellForeground;
            dgv.RowsDefaultCellStyle.SelectionBackColor = DataGridSelection;
            dgv.RowsDefaultCellStyle.SelectionForeColor = DataGridSelectionForeground;
        }

        // Get log colors that work well with current theme
        public static Color GetLogColor(string level)
        {
            if (CurrentTheme == ThemeMode.Dark)
            {
                return level.ToUpperInvariant() switch
                {
                    "INFO" => Color.FromArgb(78, 201, 176),      // Lighter green
                    "WARN" => Color.FromArgb(255, 215, 0),       // Gold
                    "ERROR" => Color.FromArgb(244, 71, 71),      // Lighter red
                    "DEBUG" => Color.FromArgb(86, 156, 214),     // Lighter blue
                    _ => ExecutionLogForeground
                };
            }
            else
            {
                return level.ToUpperInvariant() switch
                {
                    "INFO" => Color.LightGreen,
                    "WARN" => Color.Yellow,
                    "ERROR" => Color.OrangeRed,
                    "DEBUG" => Color.LightBlue,
                    _ => ExecutionLogForeground
                };
            }
        }
    }
}
