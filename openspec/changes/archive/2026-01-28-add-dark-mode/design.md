## Context

The Database Query Workbench is a .NET 8 Windows Forms application that provides ODBC query execution capabilities. The application currently has two main forms (`FrmMain`, `FrmOdbcQueryRunner`) and uses standard WinForms controls including DataGridView, RichTextBox, and various input controls.

**Current State:**
- No theming system exists
- Hard-coded default system colors used throughout
- No user preference storage mechanism
- Windows Forms targeting .NET 8 with nullable reference types enabled

**Constraints:**
- Must maintain .NET 8 compatibility (no .NET 9+ features like `Application.IsDarkModeEnabled`)
- Must work within WinForms framework limitations
- Cannot use system-provided dark mode detection (pre-.NET 9)
- Need to maintain existing functionality without breaking changes

**Stakeholders:**
- End users experiencing eye strain during extended query sessions
- Developers maintaining the application

## Goals / Non-Goals

**Goals:**
- Implement a reusable theme system that can be extended to future forms
- Provide instant theme switching without application restart
- Persist user theme preference across sessions
- Ensure WCAG AA accessibility compliance for text contrast
- Support both light and dark themes with appropriate syntax highlighting
- Minimize impact on existing code structure

**Non-Goals:**
- Automatic OS-level theme detection (requires .NET 9+)
- Multiple theme variants beyond light/dark (e.g., high contrast, custom colors)
- Theme customization/color picker UI
- Third-party theming libraries or dependencies
- Animated theme transitions

## Decisions

### Decision 1: Theme Manager Pattern with Static Access

**Choice:** Implement a static `ThemeManager` class with singleton-like behavior.

**Rationale:**
- WinForms doesn't have a built-in dependency injection container
- Static access allows any form to access theme without passing references
- Centralized state management for theme switching
- Event-based notification pattern works well with WinForms

**Alternatives Considered:**
- **DI Container (e.g., Microsoft.Extensions.DependencyInjection):** Rejected as overkill for a simple WinForms app; adds complexity and dependency
- **Form-level theme management:** Rejected; would require theme logic duplication across forms
- **Base form inheritance:** Rejected; forces all forms to inherit from custom base, breaks existing form hierarchy

### Decision 2: Application Settings for Persistence

**Choice:** Use `Properties.Settings.Default` (.NET application settings) to store theme preference.

**Rationale:**
- Built-in to .NET, no additional dependencies
- Automatic serialization/deserialization
- Stores in user-specific AppData folder
- Survives application updates
- Type-safe with designer support

**Alternatives Considered:**
- **JSON configuration file:** Rejected; requires manual serialization, error handling, file I/O complexity
- **Registry:** Rejected; Windows-only, requires elevated permissions, not recommended for user preferences
- **SQLite/database:** Rejected; massive overkill for a single setting

### Decision 3: Color Palette as Static Properties

**Choice:** Define theme colors as static readonly properties in `ThemeColors` classes (one for light, one for dark).

**Rationale:**
- Compile-time safety
- Easy intellisense discovery
- Centralized color definitions
- No runtime overhead
- Clear naming convention (e.g., `DarkTheme.FormBackground`, `LightTheme.TextPrimary`)

**Alternatives Considered:**
- **Dictionary/enum-based lookup:** Rejected; loses type safety, requires string keys, more error-prone
- **Resource files (.resx):** Rejected; harder to maintain, no compile-time checking
- **Configuration file:** Rejected; should be hard-coded for consistency

### Decision 4: Recursive Control Painting via Extension Method

**Choice:** Create an extension method `ApplyTheme(this Control control, ITheme theme)` that recursively applies theme to control and all children.

**Rationale:**
- Clean, reusable API
- Can be called from form's `OnLoad` or theme change event
- Handles nested controls automatically
- Can special-case control types (e.g., DataGridView, RichTextBox)

**Alternatives Considered:**
- **Manual control-by-control theming:** Rejected; tedious, error-prone, hard to maintain
- **Custom renderer classes:** Rejected; complex, requires deep WinForms knowledge
- **Override OnPaint for every control:** Rejected; massive code duplication

### Decision 5: Toggle Button in Main Form's Menu Strip

**Choice:** Add a "Toggle Theme" menu item to `FrmMain`'s menu bar (or add MenuStrip if none exists).

**Rationale:**
- Discoverable location
- Consistent with application conventions
- Supports keyboard shortcuts (Alt+T or similar)
- Doesn't clutter toolbar
- Can show current theme in text (e.g., "Switch to Dark Mode")

**Alternatives Considered:**
- **Toolbar button:** Rejected; takes up valuable toolbar space, less discoverable
- **Settings dialog:** Rejected; too many clicks, not instant
- **System tray icon:** Rejected; not visible enough, unexpected location

### Decision 6: Syntax Highlighting Color Scheme

**Choice:** Use Visual Studio Code Dark+ color scheme for dark theme syntax highlighting in query editor.

**Rationale:**
- Industry-standard, familiar to developers
- Colors already optimized for dark backgrounds
- Well-tested contrast ratios
- Specific colors: Keywords (#569CD6), Strings (#CE9178), Comments (#6A9955), Numbers (#B5CEA8)

**Alternatives Considered:**
- **Custom color scheme:** Rejected; requires color theory expertise, accessibility testing
- **High contrast colors:** Rejected; too jarring, not aesthetically pleasing

### Decision 7: Theme Application Strategy

**Choice:** Apply theme on form load AND subscribe to `ThemeManager.ThemeChanged` event for runtime switching.

**Implementation Pattern:**
```csharp
public partial class MyForm : Form
{
    public MyForm()
    {
        InitializeComponent();
        ThemeManager.ThemeChanged += OnThemeChanged;
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);
        this.ApplyTheme(ThemeManager.CurrentTheme);
    }

    private void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
    {
        this.ApplyTheme(e.NewTheme);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            ThemeManager.ThemeChanged -= OnThemeChanged;
        }
        base.Dispose(disposing);
    }
}
```

**Rationale:**
- Ensures theme applied on first display
- Allows runtime switching for already-open forms
- Proper cleanup via unsubscribe in Dispose
- Follows WinForms lifecycle patterns

## Risks / Trade-offs

**[Risk]** Existing forms created dynamically at runtime won't auto-theme until explicitly updated.  
**Mitigation:** Document theming pattern in code comments, create a code snippet/template for new forms.

**[Risk]** Third-party controls or custom-drawn controls may not respect theme colors.  
**Mitigation:** Add special-case logic in `ApplyTheme` extension method for common control types; document manual theming requirements for custom controls.

**[Risk]** Theme switching while a modal dialog is open may not update the dialog.  
**Mitigation:** Acceptable trade-off; dialogs are typically short-lived. Document that theme applies on form load.

**[Risk]** Performance impact when applying theme to forms with hundreds of controls.  
**Mitigation:** Theme application is one-time per form load; recursive approach is fast enough for typical forms (<100ms). Measure if issues arise.

**[Risk]** Users may accidentally toggle theme and not know how to revert.  
**Mitigation:** Menu item text shows current action (e.g., "Switch to Dark Mode" vs "Switch to Light Mode"); theme persists, so consistent experience.

**[Risk]** DataGridView has many color properties (grid lines, headers, selection, alternating rows) that need coordinated theming.  
**Mitigation:** Create dedicated `ApplyDataGridViewTheme()` helper method with all color properties set consistently.

**[Trade-off]** Not using OS-level dark mode detection (requires .NET 9+).  
**Impact:** User must manually toggle; doesn't auto-match OS theme. Acceptable for .NET 8 constraint.

**[Trade-off]** Static ThemeManager limits testability.  
**Impact:** Theme logic harder to unit test; acceptable given WinForms app with minimal test coverage. Could wrap in interface if needed.

## Architecture Overview

```
???????????????????????????????????????????????????????????????
?                      Application Entry                       ?
?  Program.cs: Load saved theme preference from settings      ?
?              Initialize ThemeManager with saved theme        ?
???????????????????????????????????????????????????????????????
                     ?
                     ?
???????????????????????????????????????????????????????????????
?                      ThemeManager (static)                   ?
?  - CurrentTheme: ITheme { get; }                            ?
?  - ThemeChanged: event EventHandler<ThemeChangedEventArgs>  ?
?  - SetTheme(ThemeType): void                                ?
?  - Raises ThemeChanged event on theme switch                ?
???????????????????????????????????????????????????????????????
             ?                                ?
             ?                                ?
???????????????????????????      ???????????????????????????
?  ITheme Interface       ?      ?  Properties.Settings    ?
?  - FormBackground       ?      ?  - UserTheme: string    ?
?  - TextPrimary          ?      ?  - Save/Load           ?
?  - ButtonBackground     ?      ???????????????????????????
?  - (20+ color props)    ?
???????????????????????????
           ?
           ????????????????????????????????????
           ?                                  ?
???????????????????????          ???????????????????????
?  LightTheme         ?          ?  DarkTheme          ?
?  - FormBackground:  ?          ?  - FormBackground:  ?
?    Control          ?          ?    #1E1E1E          ?
?  - TextPrimary:     ?          ?  - TextPrimary:     ?
?    ControlText      ?          ?    #CCCCCC          ?
?  - (implements      ?          ?  - (implements      ?
?    ITheme)          ?          ?    ITheme)          ?
???????????????????????          ???????????????????????
           ?                                  ?
           ????????????????????????????????????
                          ?
???????????????????????????????????????????????????????????????
?              ThemeExtensions (static class)                  ?
?  - ApplyTheme(this Control, ITheme): void                   ?
?    * Recursively sets BackColor, ForeColor, etc.            ?
?    * Special cases: DataGridView, RichTextBox, MenuStrip   ?
?  - ApplyDataGridViewTheme(DataGridView, ITheme): void      ?
?  - ApplySyntaxHighlighting(RichTextBox, ITheme): void      ?
???????????????????????????????????????????????????????????????
                     ?
                     ?
???????????????????????????????????????????????????????????????
?                    Forms (FrmMain, etc.)                     ?
?  - Subscribe to ThemeManager.ThemeChanged in constructor    ?
?  - Call this.ApplyTheme(ThemeManager.CurrentTheme) OnLoad   ?
?  - Unsubscribe in Dispose                                   ?
?  - FrmMain: Add MenuStrip item "Toggle Theme"               ?
???????????????????????????????????????????????????????????????
```

## Implementation Components

### 1. Core Theme Infrastructure (`Theming/` folder)

**ITheme.cs:**
```csharp
public interface ITheme
{
    string Name { get; }
    
    // Form/Container colors
    Color FormBackground { get; }
    Color ControlBackground { get; }
    Color TextPrimary { get; }
    Color TextSecondary { get; }
    Color TextDisabled { get; }
    
    // Control-specific
    Color ButtonBackground { get; }
    Color ButtonForeground { get; }
    Color BorderColor { get; }
    Color FocusColor { get; }
    Color SelectionBackground { get; }
    
    // DataGridView
    Color GridBackground { get; }
    Color GridHeaderBackground { get; }
    Color GridAlternateRowBackground { get; }
    Color GridLineColor { get; }
    
    // Syntax highlighting
    Color SyntaxKeyword { get; }
    Color SyntaxString { get; }
    Color SyntaxComment { get; }
    Color SyntaxNumber { get; }
    
    // Status colors
    Color SuccessColor { get; }
    Color WarningColor { get; }
    Color ErrorColor { get; }
}
```

**ThemeManager.cs:**
- Static class with singleton-like pattern
- Holds current theme instance
- Exposes `ThemeChanged` event
- `SetTheme(ThemeType)` method updates theme and raises event
- Loads saved preference from `Properties.Settings.Default.UserTheme`

**LightTheme.cs / DarkTheme.cs:**
- Implement `ITheme`
- Define all color values as properties
- Light theme uses `SystemColors` where appropriate
- Dark theme uses hard-coded hex values (VS Code Dark+ palette)

### 2. Theme Application (`Theming/ThemeExtensions.cs`)

**Extension methods:**
- `ApplyTheme(this Control control, ITheme theme)`: Main entry point, recursively applies theme
- `ApplyDataGridViewTheme(this DataGridView dgv, ITheme theme)`: Sets all DataGridView color properties
- `ApplySyntaxHighlighting(this RichTextBox rtb, ITheme theme)`: Applies syntax colors (may need custom implementation)

**Logic:**
- Type-check each control and apply appropriate colors
- Recurse through `control.Controls` collection
- Special handling for: DataGridView, MenuStrip, ToolStrip, StatusStrip, RichTextBox

### 3. Settings Integration

**Properties/Settings.settings:**
- Add `UserTheme` setting (type: `string`, scope: User, default: `"Light"`)

**Program.cs modification:**
```csharp
static void Main()
{
    ApplicationConfiguration.Initialize();
    
    // Initialize theme from saved preference
    string savedTheme = Properties.Settings.Default.UserTheme ?? "Light";
    ThemeType themeType = Enum.TryParse<ThemeType>(savedTheme, out var parsed) 
        ? parsed 
        : ThemeType.Light;
    ThemeManager.SetTheme(themeType);
    
    Application.Run(new FrmMain());
}
```

### 4. UI Toggle (FrmMain modifications)

**Add MenuStrip to FrmMain.Designer.cs:**
- MenuStrip with File/View/Tools structure (if not exists)
- "View" menu with "Toggle Theme" item (or keyboard shortcut)

**FrmMain.cs event handler:**
```csharp
private void toggleThemeMenuItem_Click(object? sender, EventArgs e)
{
    ThemeType newTheme = ThemeManager.CurrentTheme.Name == "Light" 
        ? ThemeType.Dark 
        : ThemeType.Light;
    
    ThemeManager.SetTheme(newTheme);
    
    // Save preference
    Properties.Settings.Default.UserTheme = newTheme.ToString();
    Properties.Settings.Default.Save();
}
```

### 5. Form Integration Pattern

**Each form needs:**
1. Subscribe to `ThemeChanged` in constructor
2. Apply theme in `OnLoad`
3. Unsubscribe in `Dispose`

**Code template added to both `FrmMain` and `FrmOdbcQueryRunner`.**

## Migration Plan

### Phase 1: Core Infrastructure (No UI Changes)
1. Create `Theming/` folder structure
2. Implement `ITheme`, `LightTheme`, `DarkTheme`
3. Implement `ThemeManager` with event system
4. Implement `ThemeExtensions` with `ApplyTheme` method
5. Add `UserTheme` setting to Properties.Settings
6. **Validation:** Unit tests for ThemeManager, themes load correctly

### Phase 2: Application Integration
1. Modify `Program.cs` to load saved theme on startup
2. Update `FrmMain` to apply theme on load and subscribe to changes
3. Update `FrmOdbcQueryRunner` to apply theme on load and subscribe to changes
4. **Validation:** Manual testing - verify forms apply light theme on load

### Phase 3: UI Toggle
1. Add MenuStrip to `FrmMain` with "Toggle Theme" menu item
2. Implement toggle click handler with theme switching
3. Update menu item text to show "Switch to Dark/Light Mode"
4. Add keyboard shortcut (e.g., Ctrl+T)
5. **Validation:** Toggle theme, verify all open forms update immediately

### Phase 4: Syntax Highlighting (Optional Enhancement)
1. Implement custom syntax highlighting for RichTextBox query editor
2. Apply theme-aware colors to SQL keywords, strings, comments, numbers
3. **Validation:** Load sample query, toggle theme, verify colors update

### Rollback Strategy
- Changes are additive (no existing functionality modified)
- If issues arise: revert `Program.cs` theme initialization, app runs without theming
- Theme files can be excluded from build without breaking application
- Settings default to "Light" if corrupted/missing

## Open Questions

1. **Query editor syntax highlighting:** Should we implement real-time syntax highlighting, or just apply static colors? Real-time requires parsing SQL, which is complex.
   - **Recommendation:** Start with static styling (all text same color), add syntax highlighting in future iteration if users request it.

2. **Theme for modal dialogs:** Should we theme standard MessageBox dialogs?
   - **Recommendation:** No - MessageBox is system-provided and hard to customize. Use custom forms for important dialogs.

3. **Performance testing:** Need to measure theme application performance on forms with 100+ controls.
   - **Recommendation:** Add performance logging during development, optimize if >200ms.

4. **Future themes:** Should architecture support more than 2 themes (e.g., high contrast, solarized)?
   - **Recommendation:** Current design supports it (just add more ITheme implementations), but not in scope for v1.
