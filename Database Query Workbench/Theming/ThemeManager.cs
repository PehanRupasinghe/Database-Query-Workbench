using System;

namespace DatabaseQueryWorkbench.Theming
{
    /// <summary>
    /// Centralized theme manager that controls the application's active theme.
    /// Provides theme switching capabilities and notifies subscribers of theme changes.
    /// </summary>
    public static class ThemeManager
    {
        private static ITheme _currentTheme = new LightTheme();

        /// <summary>
        /// Gets the currently active theme.
        /// </summary>
        public static ITheme CurrentTheme => _currentTheme;

        /// <summary>
        /// Event raised when the active theme changes.
        /// </summary>
        public static event EventHandler<ThemeChangedEventArgs>? ThemeChanged;

        /// <summary>
        /// Sets the active theme and notifies all subscribers.
        /// </summary>
        /// <param name="themeType">The type of theme to activate.</param>
        public static void SetTheme(ThemeType themeType)
        {
            ITheme newTheme = themeType switch
            {
                ThemeType.Light => new LightTheme(),
                ThemeType.Dark => new DarkTheme(),
                _ => throw new ArgumentOutOfRangeException(nameof(themeType), $"Unknown theme type: {themeType}")
            };

            _currentTheme = newTheme;
            ThemeChanged?.Invoke(null, new ThemeChangedEventArgs(newTheme));
        }
    }
}
