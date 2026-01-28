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

                case TabControl tabControl:
                    tabControl.ApplyTabControlTheme(theme);
                    break;

                case SplitContainer splitContainer:
                    splitContainer.ApplySplitContainerTheme(theme);
                    break;
            }
        }

        /// <summary>
        /// Applies the specified theme to a DataGridView control.
        /// </summary>
        /// <param name="dataGridView">The DataGridView to theme.</param>
        /// <param name="theme">The theme to apply.</param>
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

        // Helper to enable double buffering via reflection
        private static void DoubleBuffered(this DataGridView dgv, bool setting)
        {
            var dgvType = dgv.GetType();
            var pi = dgvType.GetProperty("DoubleBuffered",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            pi?.SetValue(dgv, setting, null);
        }

        /// <summary>
        /// Applies the specified theme to a ListView control.
        /// </summary>
        /// <param name="listView">The ListView to theme.</param>
        /// <param name="theme">The theme to apply.</param>
        public static void ApplyListViewTheme(this ListView listView, ITheme theme)
        {
            if (listView == null || theme == null)
                return;

            listView.BackColor = theme.ControlBackground;
            listView.ForeColor = theme.TextPrimary;

            // Note: ListView doesn't have as much styling control as DataGridView
            // We can only set basic colors
        }

        /// <summary>
        /// Applies the specified theme to a TabControl.
        /// </summary>
        /// <param name="tabControl">The TabControl to theme.</param>
        /// <param name="theme">The theme to apply.</param>
        public static void ApplyTabControlTheme(this TabControl tabControl, ITheme theme)
        {
            if (tabControl == null || theme == null)
                return;

            tabControl.BackColor = theme.FormBackground;
            tabControl.ForeColor = theme.TextPrimary;

            foreach (TabPage tabPage in tabControl.TabPages)
            {
                tabPage.BackColor = theme.FormBackground;
                tabPage.ForeColor = theme.TextPrimary;
            }
        }

        /// <summary>
        /// Applies the specified theme to a SplitContainer.
        /// </summary>
        /// <param name="splitContainer">The SplitContainer to theme.</param>
        /// <param name="theme">The theme to apply.</param>
        public static void ApplySplitContainerTheme(this SplitContainer splitContainer, ITheme theme)
        {
            if (splitContainer == null || theme == null)
                return;

            splitContainer.BackColor = theme.FormBackground;
            splitContainer.Panel1.BackColor = theme.FormBackground;
            splitContainer.Panel2.BackColor = theme.FormBackground;
        }
    }
}
