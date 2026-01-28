using System.Drawing;
using System.Windows.Forms;

namespace DatabaseQueryWorkbench.Theming
{
    /// <summary>
    /// Extension methods for applying themes to Windows Forms controls.
    /// </summary>
    public static class ThemeExtensions
    {
        /// <summary>
        /// Applies the specified theme to a control and all its children recursively.
        /// </summary>
        /// <param name="control">The control to theme.</param>
        /// <summary>
        /// Applies the specified theme to the given control and all of its child controls recursively.
        /// </summary>
        /// <param name="theme">The theme to apply.</param>
        public static void ApplyTheme(this Control control, ITheme theme)
        {
            if (control == null || theme == null)
                return;

            // Apply theme to this control
            ApplyThemeToControl(control, theme);

            // Recursively apply to all child controls
            foreach (Control child in control.Controls)
            {
                child.ApplyTheme(theme);
            }
        }

        /// <summary>
        /// Applies theme colors and control-specific styling to a single Windows Forms control instance.
        /// </summary>
        /// <param name="control">The control to style; its BackColor, ForeColor and any type-specific visual properties are modified in place.</param>
        /// <param name="theme">The theme supplying colors and styling values to apply to the control.</param>
        private static void ApplyThemeToControl(Control control, ITheme theme)
        {
            // Default colors for most controls
            control.BackColor = theme.FormBackground;
            control.ForeColor = theme.TextPrimary;

            // Special handling for specific control types
            // Note: Check more derived types before base types (StatusStrip before ToolStrip, etc.)
            switch (control)
            {
                case TextBox textBox:
                    textBox.BackColor = theme.ControlBackground;
                    textBox.ForeColor = theme.TextPrimary;
                    break;

                case RichTextBox richTextBox:
                    richTextBox.BackColor = theme.ControlBackground;
                    richTextBox.ForeColor = theme.TextPrimary;
                    break;

                case ListBox listBox:
                    listBox.BackColor = theme.ControlBackground;
                    listBox.ForeColor = theme.TextPrimary;
                    break;

                case ComboBox comboBox:
                    comboBox.BackColor = theme.ControlBackground;
                    comboBox.ForeColor = theme.TextPrimary;
                    break;

                case Button button:
                    button.BackColor = theme.ButtonBackground;
                    button.ForeColor = theme.ButtonForeground;
                    button.FlatStyle = FlatStyle.Standard;
                    break;

                case Label label:
                    label.BackColor = Color.Transparent;
                    label.ForeColor = theme.TextPrimary;
                    break;

                case DataGridView dataGridView:
                    dataGridView.ApplyDataGridViewTheme(theme);
                    break;

                case MenuStrip menuStrip:
                    menuStrip.ApplyMenuStripTheme(theme);
                    break;

                case StatusStrip statusStrip:
                    statusStrip.BackColor = theme.FormBackground;
                    statusStrip.ForeColor = theme.TextPrimary;
                    break;

                case ToolStrip toolStrip:
                    toolStrip.BackColor = theme.FormBackground;
                    toolStrip.ForeColor = theme.TextPrimary;
                    break;

                case Panel panel:
                    panel.BackColor = theme.FormBackground;
                    panel.ForeColor = theme.TextPrimary;
                    break;

                case GroupBox groupBox:
                    groupBox.BackColor = theme.FormBackground;
                    groupBox.ForeColor = theme.TextPrimary;
                    break;
            }
        }

        /// <summary>
        /// Applies the specified theme to a DataGridView control.
        /// </summary>
        /// <param name="dataGridView">The DataGridView to theme.</param>
        /// <summary>
        /// Apply theme colors and styles to a DataGridView, including background, grid lines, cell styles, alternating rows, column/row headers, and selection colors.
        /// </summary>
        /// <param name="dataGridView">The DataGridView to apply the theme to.</param>
        /// <param name="theme">Theme providing colors for grid background, grid lines, headers, text, and selection states.</param>
        public static void ApplyDataGridViewTheme(this DataGridView dataGridView, ITheme theme)
        {
            if (dataGridView == null || theme == null)
                return;

            // Main background
            dataGridView.BackgroundColor = theme.GridBackground;
            dataGridView.GridColor = theme.GridLineColor;

            // Default cell style
            dataGridView.DefaultCellStyle.BackColor = theme.GridBackground;
            dataGridView.DefaultCellStyle.ForeColor = theme.TextPrimary;
            dataGridView.DefaultCellStyle.SelectionBackColor = theme.SelectionBackground;
            dataGridView.DefaultCellStyle.SelectionForeColor = theme.SelectionForeground;

            // Alternating row style
            dataGridView.AlternatingRowsDefaultCellStyle.BackColor = theme.GridAlternateRowBackground;
            dataGridView.AlternatingRowsDefaultCellStyle.ForeColor = theme.TextPrimary;
            dataGridView.AlternatingRowsDefaultCellStyle.SelectionBackColor = theme.SelectionBackground;
            dataGridView.AlternatingRowsDefaultCellStyle.SelectionForeColor = theme.SelectionForeground;

            // Column header style
            dataGridView.ColumnHeadersDefaultCellStyle.BackColor = theme.GridHeaderBackground;
            dataGridView.ColumnHeadersDefaultCellStyle.ForeColor = theme.GridHeaderForeground;
            dataGridView.ColumnHeadersDefaultCellStyle.SelectionBackColor = theme.GridHeaderBackground;
            dataGridView.ColumnHeadersDefaultCellStyle.SelectionForeColor = theme.GridHeaderForeground;

            // Row header style
            dataGridView.RowHeadersDefaultCellStyle.BackColor = theme.GridHeaderBackground;
            dataGridView.RowHeadersDefaultCellStyle.ForeColor = theme.GridHeaderForeground;
            dataGridView.RowHeadersDefaultCellStyle.SelectionBackColor = theme.SelectionBackground;
            dataGridView.RowHeadersDefaultCellStyle.SelectionForeColor = theme.SelectionForeground;

            // Enable double buffering for smoother rendering
            dataGridView.DoubleBuffered(true);
        }

        /// <summary>
        /// Applies the specified theme to a MenuStrip control.
        /// </summary>
        /// <param name="menuStrip">The MenuStrip to theme.</param>
        /// <summary>
        /// Applies the given theme to the MenuStrip and all of its items, recursively styling dropdown items.
        /// </summary>
        /// <param name="menuStrip">The MenuStrip to style; no action is taken if null.</param>
        /// <param name="theme">The theme to apply.</param>
        public static void ApplyMenuStripTheme(this MenuStrip menuStrip, ITheme theme)
        {
            if (menuStrip == null || theme == null)
                return;

            menuStrip.BackColor = theme.FormBackground;
            menuStrip.ForeColor = theme.TextPrimary;

            // Apply to all menu items
            foreach (ToolStripItem item in menuStrip.Items)
            {
                ApplyMenuItemTheme(item, theme);
            }
        }

        /// <summary>
        /// Applies theme colors to a ToolStripItem and, if it is a menu item with a dropdown, to its dropdown and all descendant items.
        /// </summary>
        /// <param name="item">The menu item to style.</param>
        /// <param name="theme">The theme providing colors for background and foreground.</param>
        private static void ApplyMenuItemTheme(ToolStripItem item, ITheme theme)
        {
            item.BackColor = theme.FormBackground;
            item.ForeColor = theme.TextPrimary;

            // Apply to dropdown items recursively
            if (item is ToolStripMenuItem menuItem && menuItem.HasDropDownItems)
            {
                menuItem.DropDown.BackColor = theme.FormBackground;
                menuItem.DropDown.ForeColor = theme.TextPrimary;

                foreach (ToolStripItem dropDownItem in menuItem.DropDownItems)
                {
                    ApplyMenuItemTheme(dropDownItem, theme);
                }
            }
        }

        /// <summary>
        /// Enables or disables double buffering on the specified DataGridView.
        /// </summary>
        /// <param name="dgv">The DataGridView to modify.</param>
        /// <param name="setting">`true` to enable double buffering, `false` to disable it.</param>
        private static void DoubleBuffered(this DataGridView dgv, bool setting)
        {
            var dgvType = dgv.GetType();
            var pi = dgvType.GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            pi?.SetValue(dgv, setting, null);
        }
    }
}