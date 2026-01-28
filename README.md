# Database Query Workbench (.NET 8, WinForms)

A lightweight, SSMS-style **ODBC** query client for Windows.  
Perfect for quick cross-database queries (SQL Server, IBM i / AS400, DB2, etc.) with **async execution**, **cancel**, **colored execution log**, **dark mode support**, **query history**, **favorites management**, and **image-aware result rendering** (shows real images when BLOBs are valid, otherwise "N bytes").

![screenshot](docs/images/screenshot-1.png)

## ✨ Features

### Core Query Execution
- ODBC connection string + **configurable timeout**
- **Execute (F5)** and **Cancel**
- **Dark Mode** - Toggle between light and dark themes with `Ctrl+T` (preference saved)
- **Colored** timestamped execution log
- Result grid:
  - Handles `SELECT` and **non-query** (rows affected)
  - Safe **BLOB** handling: show image preview if valid; else show byte size
  - Read-only, auto sizing, row count label
- Graceful error handling (no DataGridView popup storms)

### 🆕 Query History & Favorites
- **Automatic History Capture**: Every query execution is automatically saved with:
  - Timestamp, execution time, and status (Success/Error/Cancelled)
  - Sanitized connection string (passwords removed for security)
  - Full query text (up to 100KB)
- **Smart Filtering**: Filter history by:
  - Date range (Today, Last 7 Days, Last 30 Days)
  - Execution status (Success, Error, Cancelled)
  - Text search across queries and connections
- **Favorites Management**:
  - Save frequently-used queries with custom names
  - Organize with comma-separated tags
  - Track last used date for each favorite
  - Export favorites as SQL files
- **Quick Access**:
  - Double-click or press Enter to load queries into editor
  - Right-click context menus for common actions
  - Column sorting (click headers to sort)
  - Collapsible side panel to maximize workspace
- **Data Persistence**:
  - Stored locally in `%APPDATA%\DatabaseQueryWorkbench\Data\`
  - JSON format for easy backup and portability
  - Automatic cleanup (30-day retention by default)

### Keyboard Shortcuts
| Shortcut | Action |
|----------|--------|
| `F5` | Execute query |
| `Ctrl+L` | Clear execution log |
| `Ctrl+T` | Toggle theme (Light/Dark) |
| `Ctrl+H` | Toggle history/favorites panel |
| `Ctrl+R` | Refresh history and favorites lists |
| `F2` | Rename selected favorite |
| `Delete` | Delete selected history entry or favorite |
| `Enter` | Load selected query to editor |
| `Ctrl+C` | Copy query text (when list has focus) |

## Getting Started
### Prereqs
- Windows, .NET 8 SDK (to build)
- An ODBC driver for your target DB:
  - SQL Server: "ODBC Driver 17/18 for SQL Server"
  - IBM i / AS400: "IBM i Access ODBC Driver"
  - DB2 LUW: "IBM DB2 ODBC DRIVER"

### Build & Run
```bash
git clone https://github.com/PehanRupasinghe/Database-Query-Workbench.git
cd Database-Query-Workbench
dotnet restore
dotnet build -c Release
dotnet run -c Release
```

## Using Query History & Favorites

### Viewing Query History
1. **Toggle Panel**: Press `Ctrl+H` or click "Toggle History" button
2. **Browse History**: All executed queries appear in the History tab
3. **Filter Results**:
   - Use the date dropdown to filter by time range
   - Check/uncheck status boxes to filter by Success/Error/Cancelled
   - Type in the search box to find specific queries
4. **Load a Query**: Double-click any entry or select and press `Enter`

### Managing Favorites
1. **Save Current Query**: Click "Save as Favorite" button near the Execute button
2. **Save from History**: Right-click any history entry → "Add to Favorites..."
3. **Organize with Tags**: Add comma-separated tags when saving (e.g., "reporting,monthly,sales")
4. **Search Favorites**: Use the search box to filter by name or tags
5. **Export**: Right-click a favorite → "Export as SQL..." to save as a .sql file

### Context Menu Actions

**History Context Menu** (right-click):
- Load to Editor
- Add to Favorites...
- Copy Query Text
- Delete

**Favorites Context Menu** (right-click):
- Load to Editor
- Rename...
- Copy Query Text
- Export as SQL...
- Delete

## Configuration

### History Retention
By default, query history is kept for **30 days**. To change this:

1. Edit `HistoryRetentionDays` in application settings
2. Set to `0` to keep all history indefinitely
3. History cleanup runs on application startup

**Note**: Favorited queries in history are never automatically deleted.

### Storage Location
All data is stored locally at:
```
%APPDATA%\DatabaseQueryWorkbench\Data\
├── history.json       # Query execution history
└── favorites.json     # Saved favorite queries
```

**Backup**: Simply copy these JSON files to back up your history and favorites.

## Troubleshooting

### File Corruption Recovery
If history or favorites fail to load:

1. Check execution log for error messages
2. Corrupted files are automatically backed up with `.bak` extension
3. To reset:
   - Navigate to `%APPDATA%\DatabaseQueryWorkbench\Data\`
   - Delete `history.json` and/or `favorites.json`
   - Restart the application (new empty files will be created)

### Multiple Instances
Running multiple instances may cause file locking issues. The application will:
- Automatically retry file writes once with a 500ms delay
- Show error messages if conflicts persist
- Recommended: Run a single instance per user

### Large History Performance
If history becomes slow (10,000+ entries):
- Reduce `HistoryRetentionDays` setting
- Use date filters to view smaller subsets
- Consider clearing old history manually

### Connection String Security
For security, **passwords are automatically removed** from connection strings before storage. When loading from history/favorites:
- Connection string is populated without password
- Enter password manually if needed
- Or: Use Windows Authentication / trusted connections

## License
MIT License - see LICENSE file for details

## Contributing
Contributions welcome! Please open an issue or PR on GitHub.
