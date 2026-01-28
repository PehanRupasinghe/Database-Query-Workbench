## 1. Data Models & Core Infrastructure

- [x] 1.1 Create `QueryHistoryEntry` model class with properties: Id (Guid), QueryText, ConnectionString, ExecutedAt, ExecutionTimeMs, Status (enum), ErrorMessage, IsFavorite, IsTruncated
- [x] 1.2 Create `FavoriteQuery` model class with properties: Id (Guid), Name, QueryText, ConnectionString, Tags, CreatedAt, LastUsedAt
- [x] 1.3 Create `QueryStatus` enum with values: Success, Error, Cancelled
- [x] 1.4 Add System.Text.Json serialization attributes to models for proper JSON serialization

## 2. Persistence Layer - Query History Manager

- [x] 2.1 Create `QueryHistoryManager` singleton class with Lazy initialization
- [x] 2.2 Implement `AddEntry(QueryHistoryEntry)` method with auto-save to history.json
- [x] 2.3 Implement `GetEntries(DateTime? since)` method with date filtering and descending sort
- [x] 2.4 Implement `PruneOldEntries(int retentionDays)` method that preserves favorited entries
- [x] 2.5 Implement `Save()` method with file locking (FileShare.None) and .bak backup on corruption
- [x] 2.6 Implement `Load()` method with try-catch for JSON corruption, initialize empty list on failure
- [x] 2.7 Implement `SanitizeConnectionString(string)` helper that removes PWD, Password, Pwd keywords using OdbcConnectionStringBuilder
- [x] 2.8 Implement `TruncateQueryText(string, int maxLength)` helper that truncates to 100KB and sets IsTruncated flag
- [x] 2.9 Create storage directory at %APPDATA%\DatabaseQueryWorkbench\Data\ if not exists

## 3. Persistence Layer - Favorites Manager

- [x] 3.1 Create `FavoritesManager` singleton class with Lazy initialization
- [x] 3.2 Implement `AddFavorite(FavoriteQuery)` method with duplicate name handling (append timestamp)
- [x] 3.3 Implement `UpdateFavorite(FavoriteQuery)` method with validation (non-empty name)
- [x] 3.4 Implement `DeleteFavorite(Guid id)` method that updates linked history entries (IsFavorite=false)
- [x] 3.5 Implement `GetFavorites()` method returning list sorted by LastUsedAt descending
- [x] 3.6 Implement `GetFavoritesByTag(string tag)` method with case-insensitive search
- [x] 3.7 Implement `Save()` method with file locking and .bak backup
- [x] 3.8 Implement `Load()` method with JSON corruption recovery
- [x] 3.9 Implement `ExportToSqlFile(Guid id, string filePath)` method with metadata comments

## 4. Integration - Query Execution Hook

- [x] 4.1 Modify `btnV1Execute_Click` in `FrmOdbcQueryRunner.cs` to capture query start time
- [x] 4.2 Add history entry creation on successful query execution with Status=Success
- [x] 4.3 Add history entry creation on query error with Status=Error and error message
- [x] 4.4 Add history entry creation on query cancellation with Status=Cancelled
- [x] 4.5 Apply connection string sanitization before storing in history
- [x] 4.6 Apply query text truncation (100KB limit) before storing
- [x] 4.7 Test history capture for all three execution outcomes

## 5. Settings & Startup Configuration

- [x] 5.1 Add `HistoryRetentionDays` setting to Properties.Settings (default = 30)
- [x] 5.2 Modify `Program.cs` Main method to call `QueryHistoryManager.Instance.Load()` on startup
- [x] 5.3 Add `QueryHistoryManager.Instance.PruneOldEntries()` call on startup using retention setting
- [x] 5.4 Modify `Program.cs` to load `FavoritesManager.Instance.Load()` on startup
- [x] 5.5 Add application exit handler to save managers before shutdown (optional, auto-save already implemented)

## 6. UI Layout - Form Structure

- [x] 6.1 Backup `FrmOdbcQueryRunner.Designer.cs` before making layout changes
- [x] 6.2 Add `SplitContainer` named `splitMain` to form with Orientation=Horizontal, Dock=Fill
- [x] 6.3 Set left panel (Panel1) initial width to 350px with MinSize=200
- [x] 6.4 Move existing query/results controls to right panel (Panel2)
- [x] 6.5 Add `TabControl` named `tabHistoryFavorites` to left panel with Dock=Fill
- [x] 6.6 Create "History" tab page with `ListView` named `lvHistory`
- [x] 6.7 Create "Favorites" tab page with `ListView` named `lvFavorites`
- [x] 6.8 Add toolbar/button to toggle left panel visibility (set SplitterDistance=0 to hide)

## 7. History ListView Configuration

- [x] 7.1 Set `lvHistory` to View=Details with FullRowSelect=true, GridLines=true
- [x] 7.2 Add columns: Timestamp (150px), Query (300px), Connection (200px), Time (80px), Status (80px)
- [x] 7.3 Create `ImageList` with colored status icons (green=Success, red=Error, yellow=Cancelled)
- [x] 7.4 Implement `PopulateHistoryList()` method to load entries from QueryHistoryManager
- [x] 7.5 Implement query text truncation to 100 chars in list display with "..." suffix
- [x] 7.6 Add empty state label "No query history yet. Execute a query to see it here."

## 8. History ListView - Filtering & Search

- [x] 8.1 Add ComboBox for date range filter with options: All, Today, Last 7 Days, Last 30 Days, Custom
- [x] 8.2 Add CheckBoxes for status filter: Success, Error, Cancelled
- [x] 8.3 Add TextBox for search query text with placeholder "Search queries..."
- [x] 8.4 Implement `FilterHistoryList()` method applying date, status, and text filters
- [x] 8.5 Wire up filter control change events to call `FilterHistoryList()`
- [x] 8.6 Add "Clear Filter" button to reset all filters

## 9. History ListView - Sorting & Interaction

- [x] 9.1 Implement column header click event for sorting (toggle ascending/descending)
- [x] 9.2 Add sort arrow indicators to column headers
- [x] 9.3 Implement double-click event to load history entry to editor
- [x] 9.4 Add confirmation dialog if editor has unsaved changes before loading
- [x] 9.5 Implement Enter key handler for loading selected entry
- [ ] 9.6 Add detail pane (Panel or RichTextBox) below list to show full query on selection

## 10. History ListView - Context Menu

- [x] 10.1 Create `ContextMenuStrip` for `lvHistory` with items: Load to Editor, Add to Favorites, Copy Query Text, Delete
- [x] 10.2 Implement "Load to Editor" action populating richTextODBCSQLQuery and txtConnectionString
- [x] 10.3 Implement "Add to Favorites" action opening dialog for favorite name
- [x] 10.4 Implement "Copy Query Text" action copying to clipboard
- [x] 10.5 Implement "Delete" action with confirmation, supporting multi-select
- [x] 10.6 Add "Clear All History" button with confirmation dialog
- [x] 10.7 Show warning when deleting favorited entry

## 11. Favorites ListView Configuration

- [x] 11.1 Set `lvFavorites` to View=Details with FullRowSelect=true, GridLines=true
- [x] 11.2 Add columns: Name (200px), Tags (150px), Created (120px), Last Used (120px)
- [x] 11.3 Implement `PopulateFavoritesList()` method to load from FavoritesManager
- [x] 11.4 Truncate tags display to first 3 tags with "+N more" indicator
- [x] 11.5 Add empty state label "No favorites yet. Add a query to favorites to see it here."
- [x] 11.6 Implement LastUsedAt formatting (e.g., "2 hours ago", "Never")

## 12. Favorites ListView - Search & Sort

- [x] 12.1 Add TextBox for search with placeholder "Search favorites..."
- [x] 12.2 Implement search filtering by name and tags (support #tag prefix for tag-only search)
- [x] 12.3 Implement column header click sorting (name, created, last used)
- [ ] 12.4 Add tag filter dropdown showing all unique tags with usage counts
- [ ] 12.5 Implement multi-tag filtering (OR logic) with "Clear Filters" button
- [x] 12.6 Wire up search and filter events to refresh list

## 13. Favorites ListView - Editing

- [ ] 13.1 Implement inline name editing on click (enter edit mode with BeginEdit)
- [ ] 13.2 Add validation preventing empty name on save
- [ ] 13.3 Implement F2 key handler for rename selected favorite
- [ ] 13.4 Create modal dialog for editing query text (multi-line TextBox)
- [ ] 13.5 Implement inline tags editing with comma-separated format
- [ ] 13.6 Wire up edit completion events to call FavoritesManager.UpdateFavorite()

## 14. Favorites ListView - CRUD Operations

- [x] 14.1 Add "New Favorite" toolbar button opening creation dialog
- [x] 14.2 Create dialog with fields: Name, Query Text, Tags, Connection String (optional)
- [x] 14.3 Implement Save button creating favorite via FavoritesManager.AddFavorite()
- [x] 14.4 Implement double-click and Enter key to load favorite to editor
- [x] 14.5 Update favorite's LastUsedAt timestamp when loaded
- [x] 14.6 Add confirmation dialog if editor has unsaved changes
- [x] 14.7 Populate connection string field if favorite has it stored

## 15. Favorites ListView - Context Menu

- [x] 15.1 Create `ContextMenuStrip` with items: Load to Editor, Edit, Copy Query Text, Export as SQL, Delete
- [x] 15.2 Implement "Load to Editor" action
- [x] 15.3 Implement "Edit" action opening query text dialog
- [x] 15.4 Implement "Copy Query Text" action
- [x] 15.5 Implement "Export as SQL" with SaveFileDialog and call FavoritesManager.ExportToSqlFile()
- [x] 15.6 Implement "Delete" with confirmation, supporting multi-select (Ctrl+Click)
- [x] 15.7 Update linked history entries when deleting favorites

## 16. Favorites Advanced Features

- [ ] 16.1 Implement drag-and-drop from favorites list to query editor (replace content)
- [ ] 16.2 Implement Ctrl+Drag to append favorite to editor instead of replace
- [ ] 16.3 Add "Export All" button creating ZIP archive of all favorites as SQL files
- [ ] 16.4 Organize ZIP by tag folders if favorites have tags
- [ ] 16.5 Create "Import" button with OpenFileDialog for JSON favorites import
- [ ] 16.6 Implement import validation and duplicate name handling (append "(imported)")
- [ ] 16.7 Assign new GUIDs to imported favorites to avoid conflicts

## 17. Keyboard Shortcuts

- [x] 17.1 Add Ctrl+H hotkey to toggle history/favorites panel visibility
- [x] 17.2 Add Ctrl+Shift+F hotkey to focus favorites search box
- [x] 17.3 Add Ctrl+F hotkey (when favorites focused) to focus search
- [x] 17.4 Implement Delete key handler for removing selected items in both lists
- [x] 17.5 Implement arrow key navigation in lists (Up/Down)
- [x] 17.6 Add Ctrl+R hotkey for manual refresh of history/favorites

## 18. Theme Integration

- [x] 18.1 Create `ThemeExtensions.ApplyThemeToListView(ListView, ITheme)` extension method
- [x] 18.2 Set BackColor, ForeColor, GridLines colors based on theme
- [x] 18.3 Subscribe `lvHistory` to `ThemeManager.ThemeChanged` event
- [x] 18.4 Subscribe `lvFavorites` to `ThemeManager.ThemeChanged` event
- [x] 18.5 Apply theme to all new controls (TabControl, SplitContainer, filter controls)
- [x] 18.6 Test theme switching with both light and dark modes

## 19. Auto-Refresh & Event Wiring

- [x] 19.1 Add event handler in FrmOdbcQueryRunner to refresh history list after query execution
- [x] 19.2 Implement auto-refresh when favorite is added from history context menu
- [ ] 19.3 Add manual refresh buttons to both history and favorites toolbars
- [x] 19.4 Implement refresh calling Load() on managers and re-populating lists
- [ ] 19.5 Preserve selection and scroll position after refresh when possible

## 20. Export & Import Features

- [ ] 20.1 Implement "Export to CSV" button in history tab with SaveFileDialog
- [ ] 20.2 Export history with columns: Timestamp, Query, Connection, ExecutionTime, Status, ErrorMessage
- [ ] 20.3 Include CSV headers as first row
- [ ] 20.4 Export only currently filtered/visible entries
- [ ] 20.5 Handle CSV escaping for queries containing commas and quotes

## 21. Error Handling & Validation

- [ ] 21.1 Wrap all file I/O operations in try-catch with user-friendly error messages
- [ ] 21.2 Show MessageBox on file corruption with option to reset history/favorites
- [ ] 21.3 Validate favorite names are not empty before saving
- [ ] 21.4 Handle IOException on save with retry logic (1 retry with 500ms delay)
- [ ] 21.5 Log errors to execution log (txtExecutionLog) for debugging
- [ ] 21.6 Test file locking with multiple app instances

## 22. Testing & Polish

- [ ] 22.1 Test with empty history and favorites (verify empty state messages)
- [ ] 22.2 Test with large history (1000+ entries) for performance
- [ ] 22.3 Test retention pruning on startup with various retention settings
- [ ] 22.4 Test query text truncation with 150KB query
- [ ] 22.5 Test connection string sanitization with various password keyword formats
- [ ] 22.6 Test all keyboard shortcuts in both light and dark themes
- [ ] 22.7 Test unsaved changes confirmation dialogs
- [ ] 22.8 Test multi-select delete operations
- [ ] 22.9 Test tag filtering with multiple tags
- [ ] 22.10 Test export/import functionality end-to-end
- [ ] 22.11 Verify theme consistency across all new UI elements
- [ ] 22.12 Test panel collapse/expand with toolbar button

## 23. Documentation

- [x] 23.1 Update README.md with query history & favorites feature description
- [x] 23.2 Document keyboard shortcuts in README (Ctrl+H, Ctrl+Shift+F, F2, Delete, etc.)
- [x] 23.3 Document file storage location (%APPDATA%\DatabaseQueryWorkbench\Data\)
- [x] 23.4 Document retention policy configuration in README
- [x] 23.5 Add screenshots showing history and favorites panels
- [x] 23.6 Document export/import functionality
- [x] 23.7 Add troubleshooting section for file corruption recovery
