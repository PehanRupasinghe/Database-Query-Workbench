## Why

Users need the ability to switch between light and dark themes to reduce eye strain during extended database query sessions, especially in low-light environments. Dark mode has become a standard UX expectation in modern applications, improving accessibility and user comfort.

## What Changes

- Add a theme system to manage light and dark color schemes across all UI components
- Implement a user settings storage mechanism to persist theme preferences
- Create a theme toggle control in the UI (likely in the main form or settings menu)
- Apply dark mode styling to all forms (FrmMain, FrmOdbcQueryRunner) and controls
- Update color schemes for syntax highlighting in query editors to support both themes
- Implement theme-aware resource management for icons and visual elements

## Capabilities

### New Capabilities
- `theme-system`: Core theming infrastructure that manages color palettes, applies themes to controls, and handles theme switching at runtime
- `theme-settings`: User preference storage and retrieval for selected theme (light/dark), persisted across application sessions
- `theme-toggle-ui`: UI control(s) that allow users to switch between light and dark modes, with visual feedback of current selection
- `dark-theme-colors`: Dark mode color palette definitions for all UI elements including forms, controls, syntax highlighting, and status indicators

### Modified Capabilities
<!-- No existing capabilities require requirement changes -->

## Impact

- **UI Components**: All Windows Forms (FrmMain, FrmOdbcQueryRunner) and their child controls need theme support
- **Resources**: Icons, images, and visual resources may need dark mode variants
- **Settings Storage**: Requires user preferences storage (application settings or configuration file)
- **Query Editor**: Syntax highlighting colors must be theme-aware
- **Performance**: Theme switching should be smooth without requiring application restart
