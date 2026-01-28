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
        /// <summary>
        /// Initializes a new instance containing the newly activated theme.
        /// </summary>
        /// <param name="newTheme">The newly activated theme.</param>
        /// <exception cref="System.ArgumentNullException">Thrown if <paramref name="newTheme"/> is null.</exception>
        public ThemeChangedEventArgs(ITheme newTheme)
        {
            NewTheme = newTheme ?? throw new ArgumentNullException(nameof(newTheme));
        }
    }
}