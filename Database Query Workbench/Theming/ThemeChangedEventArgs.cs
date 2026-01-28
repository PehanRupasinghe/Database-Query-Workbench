using System;

namespace DatabaseQueryWorkbench.Theming
{
    /// <summary>
    /// Event arguments for theme change events.
    /// </summary>
    public class ThemeChangedEventArgs : EventArgs
    {
        /// <summary>
        /// Gets the newly activated theme.
        /// </summary>
        public ITheme NewTheme { get; }

        /// <summary>
        /// Initializes a new instance of the <see cref="ThemeChangedEventArgs"/> class.
        /// </summary>
        /// <param name="newTheme">The newly activated theme.</param>
        public ThemeChangedEventArgs(ITheme newTheme)
        {
            NewTheme = newTheme ?? throw new ArgumentNullException(nameof(newTheme));
        }
    }
}
