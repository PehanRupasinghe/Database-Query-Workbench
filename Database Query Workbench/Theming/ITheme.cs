using System.Drawing;

namespace DatabaseQueryWorkbench.Theming
{
    /// <summary>
    /// Defines the contract for a theme with color properties for all UI elements.
    /// </summary>
    public interface ITheme
    {
        /// <summary>
        /// Gets the name of the theme (e.g., "Light", "Dark").
        /// </summary>
        string Name { get; }

        // Form and Container Colors
        
        /// <summary>
        /// Background color for forms and main containers.
        /// </summary>
        Color FormBackground { get; }

        /// <summary>
        /// Background color for standard controls (TextBox, ListBox, etc.).
        /// </summary>
        Color ControlBackground { get; }

        /// <summary>
        /// Primary text color for labels and content.
        /// </summary>
        Color TextPrimary { get; }

        /// <summary>
        /// Secondary text color for less prominent labels.
        /// </summary>
        Color TextSecondary { get; }

        /// <summary>
        /// Text color for disabled controls.
        /// </summary>
        Color TextDisabled { get; }

        // Control-Specific Colors

        /// <summary>
        /// Background color for buttons.
        /// </summary>
        Color ButtonBackground { get; }

        /// <summary>
        /// Text color for buttons.
        /// </summary>
        Color ButtonForeground { get; }

        /// <summary>
        /// Color for control borders.
        /// </summary>
        Color BorderColor { get; }

        /// <summary>
        /// Color for focus indicators (e.g., focused textbox border).
        /// </summary>
        Color FocusColor { get; }

        /// <summary>
        /// Background color for selected text and items.
        /// </summary>
        Color SelectionBackground { get; }

        /// <summary>
        /// Text color for selected items.
        /// </summary>
        Color SelectionForeground { get; }

        // DataGridView Colors

        /// <summary>
        /// Background color for DataGridView cells.
        /// </summary>
        Color GridBackground { get; }

        /// <summary>
        /// Background color for DataGridView column headers.
        /// </summary>
        Color GridHeaderBackground { get; }

        /// <summary>
        /// Text color for DataGridView headers.
        /// </summary>
        Color GridHeaderForeground { get; }

        /// <summary>
        /// Background color for alternating rows in DataGridView.
        /// </summary>
        Color GridAlternateRowBackground { get; }

        /// <summary>
        /// Color for grid lines in DataGridView.
        /// </summary>
        Color GridLineColor { get; }

        // Syntax Highlighting Colors

        /// <summary>
        /// Color for SQL keywords (SELECT, FROM, WHERE, etc.).
        /// </summary>
        Color SyntaxKeyword { get; }

        /// <summary>
        /// Color for string literals.
        /// </summary>
        Color SyntaxString { get; }

        /// <summary>
        /// Color for comments.
        /// </summary>
        Color SyntaxComment { get; }

        /// <summary>
        /// Color for numeric literals.
        /// </summary>
        Color SyntaxNumber { get; }

        // Status Colors

        /// <summary>
        /// Color for success indicators.
        /// </summary>
        Color SuccessColor { get; }

        /// <summary>
        /// Color for warning indicators.
        /// </summary>
        Color WarningColor { get; }

        /// <summary>
        /// Color for error indicators.
        /// </summary>
        Color ErrorColor { get; }
    }
}
