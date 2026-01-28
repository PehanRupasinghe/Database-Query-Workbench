using System.Drawing;

namespace DatabaseQueryWorkbench.Theming
{
    /// <summary>
    /// Dark theme implementation using VS Code Dark+ color palette.
    /// Optimized for reduced eye strain in low-light environments.
    /// </summary>
    public class DarkTheme : ITheme
    {
        public string Name => "Dark";

        // Form and Container Colors
        public Color FormBackground => Color.FromArgb(30, 30, 30);          // #1E1E1E
        public Color ControlBackground => Color.FromArgb(37, 37, 38);       // #252526
        public Color TextPrimary => Color.FromArgb(204, 204, 204);          // #CCCCCC
        public Color TextSecondary => Color.FromArgb(153, 153, 153);        // #999999
        public Color TextDisabled => Color.FromArgb(102, 102, 102);         // #666666

        // Control-Specific Colors
        public Color ButtonBackground => Color.FromArgb(62, 62, 66);        // #3E3E42
        public Color ButtonForeground => Color.FromArgb(204, 204, 204);     // #CCCCCC
        public Color BorderColor => Color.FromArgb(63, 63, 70);             // #3F3F46
        public Color FocusColor => Color.FromArgb(0, 122, 204);             // #007ACC - VS Code blue
        public Color SelectionBackground => Color.FromArgb(38, 79, 120);    // #264F78
        public Color SelectionForeground => Color.FromArgb(255, 255, 255);  // #FFFFFF

        // DataGridView Colors
        public Color GridBackground => Color.FromArgb(37, 37, 38);          // #252526
        public Color GridHeaderBackground => Color.FromArgb(45, 45, 48);    // #2D2D30
        public Color GridHeaderForeground => Color.FromArgb(204, 204, 204); // #CCCCCC
        public Color GridAlternateRowBackground => Color.FromArgb(42, 42, 45); // #2A2A2D - slightly lighter
        public Color GridLineColor => Color.FromArgb(63, 63, 70);           // #3F3F46

        // Syntax Highlighting Colors (VS Code Dark+ palette)
        public Color SyntaxKeyword => Color.FromArgb(86, 156, 214);         // #569CD6 - Blue (keywords)
        public Color SyntaxString => Color.FromArgb(206, 145, 120);         // #CE9178 - Orange (strings)
        public Color SyntaxComment => Color.FromArgb(106, 153, 85);         // #6A9955 - Green (comments)
        public Color SyntaxNumber => Color.FromArgb(181, 206, 168);         // #B5CEA8 - Light green (numbers)

        // Status Colors
        public Color SuccessColor => Color.FromArgb(78, 201, 176);          // #4EC9B0 - Teal
        public Color WarningColor => Color.FromArgb(204, 167, 0);           // #CCA700 - Yellow
        public Color ErrorColor => Color.FromArgb(244, 135, 113);           // #F48771 - Red
    }
}
