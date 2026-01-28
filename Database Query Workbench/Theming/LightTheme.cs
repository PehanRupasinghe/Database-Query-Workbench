using System.Drawing;

namespace DatabaseQueryWorkbench.Theming
{
    /// <summary>
    /// Light theme implementation using system default colors.
    /// </summary>
    public class LightTheme : ITheme
    {
        public string Name => "Light";

        // Form and Container Colors
        public Color FormBackground => SystemColors.Control;
        public Color ControlBackground => SystemColors.Window;
        public Color TextPrimary => SystemColors.ControlText;
        public Color TextSecondary => SystemColors.GrayText;
        public Color TextDisabled => SystemColors.GrayText;

        // Control-Specific Colors
        public Color ButtonBackground => SystemColors.Control;
        public Color ButtonForeground => SystemColors.ControlText;
        public Color BorderColor => SystemColors.ControlDark;
        public Color FocusColor => SystemColors.Highlight;
        public Color SelectionBackground => SystemColors.Highlight;
        public Color SelectionForeground => SystemColors.HighlightText;

        // DataGridView Colors
        public Color GridBackground => SystemColors.Window;
        public Color GridHeaderBackground => SystemColors.Control;
        public Color GridHeaderForeground => SystemColors.ControlText;
        public Color GridAlternateRowBackground => Color.FromArgb(245, 245, 245);
        public Color GridLineColor => SystemColors.ControlDark;

        // Syntax Highlighting Colors (neutral for light theme)
        public Color SyntaxKeyword => Color.FromArgb(0, 0, 255);        // Blue
        public Color SyntaxString => Color.FromArgb(163, 21, 21);       // Dark red
        public Color SyntaxComment => Color.FromArgb(0, 128, 0);        // Green
        public Color SyntaxNumber => Color.FromArgb(9, 134, 88);        // Teal

        // Status Colors
        public Color SuccessColor => Color.FromArgb(0, 128, 0);         // Green
        public Color WarningColor => Color.FromArgb(255, 165, 0);       // Orange
        public Color ErrorColor => Color.FromArgb(255, 0, 0);           // Red
    }
}
