## Why

Users frequently execute the same queries or need to re-run previous queries for troubleshooting or routine operations. Currently, there's no way to save, recall, or organize frequently-used queries, forcing users to manually store queries externally or retype them. Adding query history and favorites will significantly improve productivity by enabling quick access to past queries and marking important ones for easy retrieval.

## What Changes

- **Query History**: Automatically capture and display executed queries with timestamps, connection strings, execution status (success/error), and execution time
- **Favorites Management**: Allow users to star/favorite queries from history or save current query as favorite with optional custom names/tags
- **History UI**: Add a dockable/collapsible panel showing chronological query history with filtering (by date, status, connection)
- **Favorites UI**: Add a panel showing starred queries with search, rename, organize (folders/tags), and load-to-editor functionality
- **Persistence**: Store history and favorites in local JSON/SQLite file with configurable retention period for history (e.g., last 30 days)
- **Keyboard Shortcuts**: Add hotkeys for quick access (e.g., Ctrl+H for history, Ctrl+Shift+F for favorites)
- **Context Menu**: Right-click query in editor to "Add to Favorites" or view related history entries

## Capabilities

### New Capabilities
- `query-history`: Automatic capture, storage, and retrieval of executed queries with metadata (timestamp, connection, execution time, status)
- `favorites-management`: User-controlled saving, organizing, naming, and loading of favorite queries
- `history-ui`: Visual interface for browsing, filtering, searching, and interacting with query history
- `favorites-ui`: Visual interface for managing, organizing, and loading favorite queries

### Modified Capabilities
<!-- No existing capabilities are being modified at the requirements level -->

## Impact

**Affected Code:**
- `FrmOdbcQueryRunner.cs`: Add history/favorites panels, wire up UI events, integrate persistence layer
- New classes: `QueryHistoryManager`, `FavoritesManager`, `QueryHistoryEntry`, `FavoriteQuery` models
- New persistence layer: JSON serialization or SQLite database for storage

**UI Changes:**
- Add new panels/controls to main form (likely docked left or bottom)
- Add buttons/menu items for history and favorites management
- Update theme support to include new UI elements

**Dependencies:**
- Possibly add NuGet package for JSON serialization (System.Text.Json or Newtonsoft.Json) or SQLite (System.Data.SQLite)
- Storage location: User's AppData folder for persistence files

**User Experience:**
- Non-breaking: All existing functionality remains unchanged
- Additive: New optional features that enhance but don't alter core query execution
