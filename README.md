# Database Query Workbench (.NET 8, WinForms)

A lightweight, SSMS-style **ODBC** query client for Windows.  
Perfect for quick cross-database queries (SQL Server, IBM i / AS400, DB2, etc.) with **async execution**, **cancel**, **colored execution log**, and **image-aware result rendering** (shows real images when BLOBs are valid, otherwise “N bytes”).

![screenshot](docs/images/screenshot-1.png)

## ✨ Features
- **Light & Dark Mode**: Toggle between light and dark themes to reduce eye strain and match your preference
- ODBC connection string + **configurable timeout**
- **Execute (F5)** and **Cancel**
- **Colored** timestamped execution log (theme-aware colors)
- Result grid:
  - Handles `SELECT` and **non-query** (rows affected)
  - Safe **BLOB** handling: show image preview if valid; else show byte size
  - Read-only, auto sizing, row count label
- Graceful error handling (no DataGridView popup storms)
- Keyboard: F5 (run), Ctrl+L (clear log)

## Getting Started
### Prereqs
- Windows, .NET 8 SDK (to build)
- An ODBC driver for your target DB:
  - SQL Server: “ODBC Driver 17/18 for SQL Server”
  - IBM i / AS400: “IBM i Access ODBC Driver”
  - DB2 LUW: “IBM DB2 ODBC DRIVER”

### Build & Run
```bash
git clone https://github.com/<you>/DatabaseQueryWorkbench.git
cd DatabaseQueryWorkbench/src/DatabaseQueryWorkbench
dotnet restore
dotnet build -c Release
dotnet run -c Release
```

## 🎨 Theme Customization
The application supports both **Light** and **Dark** modes to reduce eye strain and match your system preferences.

### Switching Themes
1. Launch the application
2. Click the **"Switch to Dark Mode"** or **"Switch to Light Mode"** button on the main window
3. All open query windows will automatically update to the new theme

### Theme Details
- **Light Mode**: Default bright theme with a white background, ideal for well-lit environments
- **Dark Mode**: Dark theme with muted colors, designed to reduce eye strain in low-light conditions

Both themes feature:
- Carefully selected colors for optimal readability
- Theme-aware syntax highlighting in the execution log (INFO, WARN, ERROR, DEBUG messages)
- Consistent styling across all UI elements (query editor, result grid, buttons, and controls)

The theme preference applies immediately to all open windows and persists for the current session.
