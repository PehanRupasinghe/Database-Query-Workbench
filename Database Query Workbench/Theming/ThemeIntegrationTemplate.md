# Theme Integration Template for New Forms

This template shows how to integrate the theming system into new Windows Forms.

## Quick Start

When creating a new form, follow these steps:

### 1. Add Using Statement

```csharp
using DatabaseQueryWorkbench.Theming;
```

### 2. Subscribe to Theme Changes in Constructor

```csharp
public MyNewForm()
{
    InitializeComponent();
    
    // Subscribe to theme changes
    ThemeManager.ThemeChanged += OnThemeChanged;
}
```

### 3. Apply Theme on Form Load

```csharp
private void MyNewForm_Load(object sender, EventArgs e)
{
    // Your existing load code...
    
    // Apply current theme on form load
    this.ApplyTheme(ThemeManager.CurrentTheme);
}
```

### 4. Add Theme Change Event Handler

```csharp
private void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
{
    // Update theme when it changes
    this.ApplyTheme(e.NewTheme);
}
```

### 5. Unsubscribe in Dispose (Designer File)

In your `MyNewForm.Designer.cs`, modify the existing `Dispose` method:

```csharp
protected override void Dispose(bool disposing)
{
    if (disposing)
    {
        // Unsubscribe from theme changes
        ThemeManager.ThemeChanged -= OnThemeChanged;
        
        if (components != null)
        {
            components.Dispose();
        }
    }
    base.Dispose(disposing);
}
```

## Complete Example

```csharp
using DatabaseQueryWorkbench.Theming;

namespace DatabaseQueryWorkbench
{
    public partial class MyNewForm : Form
    {
        public MyNewForm()
        {
            InitializeComponent();
            
            // Subscribe to theme changes
            ThemeManager.ThemeChanged += OnThemeChanged;
        }

        private void MyNewForm_Load(object sender, EventArgs e)
        {
            // Initialize your form...
            
            // Apply current theme on form load
            this.ApplyTheme(ThemeManager.CurrentTheme);
        }

        private void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
        {
            // Update theme when it changes
            this.ApplyTheme(e.NewTheme);
        }

        // Dispose is in MyNewForm.Designer.cs - see step 5 above
    }
}
```

## Special Cases

### DataGridView

DataGridView controls are automatically themed by the `ApplyTheme` extension method. If you need custom styling:

```csharp
// The extension method handles this automatically
this.ApplyTheme(ThemeManager.CurrentTheme);

// But you can also manually theme a DataGridView:
myDataGridView.ApplyDataGridViewTheme(ThemeManager.CurrentTheme);
```

### MenuStrip

MenuStrips are also automatically themed:

```csharp
// Automatic through ApplyTheme
this.ApplyTheme(ThemeManager.CurrentTheme);

// Or manually:
myMenuStrip.ApplyMenuStripTheme(ThemeManager.CurrentTheme);
```

### Custom Drawn Controls

For controls with custom painting logic, you may need to access theme colors directly:

```csharp
private void MyControl_Paint(object sender, PaintEventArgs e)
{
    var theme = ThemeManager.CurrentTheme;
    
    using (var brush = new SolidBrush(theme.FormBackground))
    {
        e.Graphics.FillRectangle(brush, ClientRectangle);
    }
    
    using (var pen = new Pen(theme.BorderColor))
    {
        e.Graphics.DrawRectangle(pen, ClientRectangle);
    }
}
```

## Accessing Theme Colors

All theme colors are available through `ThemeManager.CurrentTheme`:

```csharp
var theme = ThemeManager.CurrentTheme;

Color formBg = theme.FormBackground;
Color textColor = theme.TextPrimary;
Color buttonBg = theme.ButtonBackground;
Color gridBg = theme.GridBackground;
Color syntaxKeyword = theme.SyntaxKeyword;
Color successColor = theme.SuccessColor;
// ... and many more (see ITheme interface)
```

## Notes

- **Automatic Theming**: Most standard controls are automatically themed by the recursive `ApplyTheme` method
- **No Restart Required**: Theme changes apply instantly to all open forms
- **Persistence**: User's theme preference is automatically saved
- **Performance**: Theme application is fast (<100ms for typical forms)

## Testing Your Form

1. Run the application
2. Open your new form
3. Verify it uses the current theme
4. Press `Ctrl+T` to toggle theme
5. Verify your form updates immediately
6. Restart the application
7. Verify theme preference persists
