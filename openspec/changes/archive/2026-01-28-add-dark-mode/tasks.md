## 1. Core Theme Infrastructure

- [x] 1.1 Create `Theming/` folder in project root
- [x] 1.2 Create `ThemeType` enum with `Light` and `Dark` values
- [x] 1.3 Create `ITheme` interface with all color properties (FormBackground, TextPrimary, ButtonBackground, GridBackground, SyntaxKeyword, etc.)
- [x] 1.4 Implement `LightTheme` class with SystemColors for appropriate properties
- [x] 1.5 Implement `DarkTheme` class with VS Code Dark+ color palette (hex values)
- [x] 1.6 Create `ThemeChangedEventArgs` class with `NewTheme` property
- [x] 1.7 Implement `ThemeManager` static class with CurrentTheme property, ThemeChanged event, and SetTheme method

## 2. Theme Application Extensions

- [x] 2.1 Create `ThemeExtensions` static class
- [x] 2.2 Implement `ApplyTheme(this Control, ITheme)` extension method with recursive logic
- [x] 2.3 Add special handling for standard controls (Button, TextBox, Label, Panel)
- [x] 2.4 Implement `ApplyDataGridViewTheme(this DataGridView, ITheme)` extension method
- [x] 2.5 Add DataGridView color properties (BackgroundColor, GridColor, DefaultCellStyle, ColumnHeadersDefaultCellStyle, AlternatingRowsDefaultCellStyle)
- [x] 2.6 Implement `ApplyMenuStripTheme(this MenuStrip, ITheme)` extension method
- [x] 2.7 Add RichTextBox theme support (BackColor, ForeColor)

## 3. Settings Integration

- [x] 3.1 Open `Properties/Settings.settings` in Visual Studio
- [x] 3.2 Add new setting: Name=`UserTheme`, Type=`string`, Scope=`User`, Value=`Light`
- [x] 3.3 Save and regenerate Settings.Designer.cs
- [x] 3.4 Verify `Properties.Settings.Default.UserTheme` is accessible

## 4. Application Startup Integration

- [x] 4.1 Modify `Program.cs` Main method to load saved theme preference
- [x] 4.2 Add theme initialization logic before `Application.Run(new FrmMain())`
- [x] 4.3 Parse saved theme string to `ThemeType` enum with fallback to Light
- [x] 4.4 Call `ThemeManager.SetTheme()` with loaded preference
- [x] 4.5 Test application starts with default light theme on first run
- [x] 4.6 Test application loads saved theme on subsequent runs

## 5. FrmMain Theme Integration

- [x] 5.1 Add `ThemeManager.ThemeChanged` event subscription in `FrmMain` constructor
- [x] 5.2 Override `OnLoad` method and call `this.ApplyTheme(ThemeManager.CurrentTheme)`
- [x] 5.3 Create `OnThemeChanged` event handler that calls `this.ApplyTheme(e.NewTheme)`
- [x] 5.4 Override `Dispose` method and unsubscribe from `ThemeManager.ThemeChanged`
- [x] 5.5 Test FrmMain applies light theme on load
- [x] 5.6 Test FrmMain updates when theme changes programmatically

## 6. FrmOdbcQueryRunner Theme Integration

- [x] 6.1 Add `ThemeManager.ThemeChanged` event subscription in `FrmOdbcQueryRunner` constructor
- [x] 6.2 Update `FrmOdbcQueryRunner_Load` method to call `this.ApplyTheme(ThemeManager.CurrentTheme)`
- [x] 6.3 Create `OnThemeChanged` event handler that calls `this.ApplyTheme(e.NewTheme)`
- [x] 6.4 Override `Dispose` method and unsubscribe from `ThemeManager.ThemeChanged`
- [x] 6.5 Test FrmOdbcQueryRunner applies light theme on load
- [x] 6.6 Test DataGridView (`dgvV1P2RecordList`) colors update correctly
- [x] 6.7 Test RichTextBox (`richTextODBCSQLQuery`) colors update correctly

## 7. Theme Toggle UI

- [x] 7.1 Open `FrmMain.Designer.cs` in designer view
- [x] 7.2 Add `MenuStrip` control to FrmMain (if not exists)
- [x] 7.3 Create "View" top-level menu item
- [x] 7.4 Add "Toggle Theme" menu item under View menu
- [x] 7.5 Set keyboard shortcut for toggle (e.g., Ctrl+T or Ctrl+Shift+T)
- [x] 7.6 Create `toggleThemeMenuItem_Click` event handler in `FrmMain.cs`
- [x] 7.7 Implement toggle logic: switch between Light/Dark based on current theme
- [x] 7.8 Save theme preference with `Properties.Settings.Default.UserTheme = newTheme.ToString()`
- [x] 7.9 Call `Properties.Settings.Default.Save()` after theme change
- [x] 7.10 Update menu item text dynamically to show "Switch to Dark Mode" or "Switch to Light Mode"

## 8. Testing and Validation

- [x] 8.1 Test: Launch application first time, verify light theme applied
- [x] 8.2 Test: Toggle to dark theme, verify all controls update immediately
- [x] 8.3 Test: Close and reopen application, verify dark theme persists
- [x] 8.4 Test: Toggle back to light theme, verify all controls update
- [x] 8.5 Test: Open FrmOdbcQueryRunner while dark theme active, verify it opens with dark theme
- [x] 8.6 Test: Toggle theme while FrmOdbcQueryRunner is open, verify it updates
- [x] 8.7 Test: DataGridView visibility (grid lines, headers, selection, alternating rows)
- [x] 8.8 Test: RichTextBox query editor readability in both themes
- [x] 8.9 Test: Button contrast and clickability in both themes
- [x] 8.10 Test: Menu and status bar visibility in both themes
- [x] 8.11 Test: Keyboard shortcut works (Ctrl+T or assigned key)
- [x] 8.12 Test: Verify no exceptions in Output window during theme switch

## 9. Color Accessibility Verification

- [x] 9.1 Verify dark theme text contrast meets WCAG AA (4.5:1 ratio minimum)
- [x] 9.2 Test with Windows High Contrast mode enabled (should gracefully handle)
- [x] 9.3 Verify focus indicators are visible in both themes
- [x] 9.4 Verify disabled controls are visually distinguishable in both themes
- [x] 9.5 Verify selection highlights are visible in both themes

## 10. Documentation and Polish

- [x] 10.1 Add XML documentation comments to `ITheme` interface
- [x] 10.2 Add XML documentation comments to `ThemeManager` class
- [x] 10.3 Add code comments explaining theme application pattern in forms
- [x] 10.4 Create code snippet/template file for future forms (optional)
- [x] 10.5 Update README.md with dark mode feature mention (if applicable)
- [x] 10.6 Add inline comments for VS Code Dark+ color hex values in DarkTheme
- [x] 10.7 Verify no compiler warnings related to theme code
