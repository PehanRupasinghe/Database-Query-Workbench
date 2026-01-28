## Context

Database Query Workbench is a lightweight WinForms ODBC query client targeting .NET 8 with dark mode support via a centralized `ThemeManager`. The main form (`FrmOdbcQueryRunner`) handles async query execution with cancellation, displays results in a DataGridView, and logs execution details in a colored text box. Currently, there is no persistence layer—all query text must be manually managed by users.

**Current Architecture:**
- Single-form design with `FrmOdbcQueryRunner` handling all query execution logic
- Theme system with `ThemeManager` and `ITheme` implementations (Light/Dark)
- Settings persistence via `Properties.Settings` (user preferences like theme)
- No existing storage for queries or execution history

**Constraints:**
- Must maintain WinForms .NET 8 compatibility
- Must integrate with existing theme system
- Must not disrupt current query execution workflow
- Must follow WinForms layout best practices (TableLayoutPanel, AutoSize containers)

## Goals / Non-Goals

**Goals:**
- Automatically capture all executed queries with metadata (timestamp, connection, execution time, success/error status)
- Enable users to save favorite queries with custom names and optional tags/folders
- Provide intuitive UI for browsing history and managing favorites
- Persist data locally in user's AppData with configurable retention (e.g., last 30 days for history)
- Support keyboard shortcuts and context menus for quick access
- Maintain theme consistency with new UI elements

**Non-Goals:**
- Cloud sync or multi-device support
- Query versioning or diff tracking
- Advanced query analytics or performance profiling beyond basic execution time
- Sharing favorites between users
- Full-text search in query results (only search in query text and metadata)

## Decisions

### 1. Persistence: JSON Files vs SQLite

**Decision:** Use **System.Text.Json** for file-based storage (two separate JSON files: `history.json` and `favorites.json`)

**Rationale:**
- Simpler implementation with no external dependencies (System.Text.Json is built-in to .NET 8)
- Expected data volume is small (hundreds to low thousands of entries)
- JSON is human-readable for debugging and manual editing if needed
- No need for complex querying (filtering/sorting done in-memory)
- Easier backup and portability (single file per feature)

**Alternatives Considered:**
- SQLite: Overkill for expected data size; adds complexity and dependency management
- XML: More verbose than JSON; no significant advantages for this use case

### 2. UI Layout: Docked Panels vs Separate Windows

**Decision:** Use **docked panels** within `FrmOdbcQueryRunner` with show/hide toggle (not separate modal dialogs)

**Rationale:**
- Keeps context visible (user can see current query while browsing history)
- Follows modern IDE patterns (e.g., VS Code's sidebar panels)
- Supports quick drag-to-editor workflow
- Better for keyboard-driven workflows (no window management)

**Layout Strategy:**
- Use `SplitContainer` to divide main form into: Left panel (history/favorites tabs) + Right panel (existing query/results area)
- Left panel uses `TabControl` with two tabs: "History" and "Favorites"
- Each tab contains a `ListView` (Details view) for displaying entries with columns
- Collapsible via keyboard shortcut or toolbar button (splitter distance = 0 to hide)

**Alternatives Considered:**
- Modal dialogs: Breaks workflow; requires switching contexts
- Separate dockable windows: More complex state management; WinForms limited docking support

### 3. Data Models

**QueryHistoryEntry:**
```csharp
public class QueryHistoryEntry
{
    public Guid Id { get; init; }
    public string QueryText { get; set; }
    public string ConnectionString { get; set; } // Store sanitized (no passwords)
    public DateTime ExecutedAt { get; set; }
    public int ExecutionTimeMs { get; set; }
    public QueryStatus Status { get; set; } // Success, Error, Cancelled
    public string? ErrorMessage { get; set; }
    public bool IsFavorite { get; set; } // Link to favorites
}
```

**FavoriteQuery:**
```csharp
public class FavoriteQuery
{
    public Guid Id { get; init; }
    public string Name { get; set; } // User-defined name
    public string QueryText { get; set; }
    public string? ConnectionString { get; set; } // Optional default connection
    public string? Tags { get; set; } // Comma-separated tags (future: folder support)
    public DateTime CreatedAt { get; set; }
    public DateTime? LastUsedAt { get; set; }
}
```

**Rationale:**
- Separate models for history vs favorites (different lifecycles and use cases)
- GUID identifiers for stable references when favoriting from history
- `IsFavorite` flag in history allows bidirectional navigation
- Connection strings sanitized before storage (remove passwords for security)

### 4. Manager Classes Architecture

**Decision:** Create two manager singletons: `QueryHistoryManager` and `FavoritesManager`

**Pattern:**
```csharp
public class QueryHistoryManager
{
    private static readonly Lazy<QueryHistoryManager> _instance = new(() => new());
    public static QueryHistoryManager Instance => _instance.Value;
    
    private List<QueryHistoryEntry> _history;
    private readonly string _filePath;
    
    public void AddEntry(QueryHistoryEntry entry);
    public IEnumerable<QueryHistoryEntry> GetEntries(DateTime? since = null);
    public void PruneOldEntries(int retentionDays);
    public void Save();
    public void Load();
}
```

**Rationale:**
- Singleton ensures single source of truth for in-memory data
- Lazy initialization for better startup performance
- Managers handle both persistence (save/load) and business logic (pruning, filtering)
- Auto-save on add/update operations; manual save not required by UI

**Alternatives Considered:**
- Static classes: Harder to test; no lifecycle control
- Dependency injection: Overkill for single-form application; adds unnecessary complexity

### 5. Connection String Security

**Decision:** Sanitize connection strings before storing (remove password-related keywords)

**Implementation:**
```csharp
private string SanitizeConnectionString(string connStr)
{
    var builder = new OdbcConnectionStringBuilder(connStr);
    // Remove sensitive keys
    builder.Remove("PWD");
    builder.Remove("Password");
    builder.Remove("Pwd");
    return builder.ConnectionString;
}
```

**Rationale:**
- Passwords should never be persisted in plain text
- Users can still identify connections by DSN/server/database
- Connection string can be manually edited before re-use if needed

### 6. Retention Policy

**Decision:** Default 30-day retention for history with configurable setting; no automatic deletion for favorites

**Implementation:**
- On application startup, call `QueryHistoryManager.Instance.PruneOldEntries(retentionDays)`
- Store `HistoryRetentionDays` in `Properties.Settings` (default = 30)
- UI option to adjust retention in future (not MVP)

**Rationale:**
- Prevents unbounded growth of history file
- 30 days balances usability (recent queries available) with storage (typical file size < 1 MB)
- Favorites are user-curated; automatic deletion would be destructive

### 7. Theme Integration

**Decision:** New UI controls subscribe to `ThemeManager.ThemeChanged` event and implement `ApplyTheme(ITheme)` extension method

**Pattern:**
```csharp
private void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
{
    historyListView.ApplyTheme(e.NewTheme);
    favoritesListView.ApplyTheme(e.NewTheme);
    // Apply to other new controls
}
```

**Rationale:**
- Consistent with existing theme architecture
- Minimal changes to existing `ThemeManager`
- ListView theme extensions handle BackColor, ForeColor, GridLines automatically

## Risks / Trade-offs

### JSON File Corruption
**Risk:** User manually edits JSON file and breaks formatting; application fails to load  
**Mitigation:** Wrap deserialization in try-catch; log error and start with empty history/favorites; backup old file as `.json.bak` before saving

### Large History File Performance
**Risk:** If retention policy disabled or set too high, JSON deserialization could be slow (> 10,000 entries)  
**Mitigation:** Document recommended retention limits; consider pagination in UI if file exceeds size threshold (future enhancement)

### Race Conditions on File Save
**Risk:** Multiple instances of application could corrupt JSON file if saving simultaneously  
**Mitigation:** Use file locking (FileShare.None on write); catch IOException and retry once with delay; document single-instance recommendation

### Connection String Sanitization Edge Cases
**Risk:** Obscure ODBC drivers may use non-standard password keywords  
**Mitigation:** Sanitize common keywords (PWD, Password, Pwd); document that custom keywords require manual removal; future enhancement: regex-based scrubbing

### ListView Performance with Large Datasets
**Risk:** ListView with 1000+ items may lag on scroll/sort  
**Mitigation:** Use virtual mode (`ListView.VirtualMode = true`) with `RetrieveVirtualItem` event; load visible items on-demand; implement in MVP if testing shows issues

### Disk Space Exhaustion
**Risk:** Very large queries (e.g., 10 MB strings) stored repeatedly  
**Mitigation:** Truncate stored query text to max 100 KB per entry; show "truncated" indicator in UI; full text available in editor on load

## Migration Plan

### Phase 1: Core Infrastructure (Non-UI)
1. Create data models (`QueryHistoryEntry`, `FavoriteQuery`)
2. Implement manager classes with JSON persistence
3. Add unit tests for serialization, pruning, sanitization
4. Integrate history capture in `btnV1Execute_Click` (after query execution completes)

### Phase 2: UI Implementation
1. Modify `FrmOdbcQueryRunner` layout: Add `SplitContainer` with left panel
2. Create `TabControl` with History/Favorites tabs
3. Populate `ListView` controls with data from managers
4. Wire up double-click to load query into editor
5. Add context menus (Add to Favorites, Remove from History)

### Phase 3: Keyboard & Polish
1. Implement keyboard shortcuts (Ctrl+H, Ctrl+Shift+F, etc.)
2. Apply theme support to new controls
3. Add toolbar buttons for show/hide panel
4. Test retention pruning on startup

### Rollback Strategy
- If critical bugs discovered post-release: Feature can be disabled via `Properties.Settings.EnableHistoryFeature` flag
- JSON files stored in separate directory (`%APPDATA%\DatabaseQueryWorkbench\Data\`) — can be manually deleted without affecting app
- No database schema migrations required; purely additive feature

## Open Questions

1. **Folders vs Tags for favorites organization:** MVP uses simple comma-separated tags; folder hierarchy deferred to future version pending user feedback
2. **Export functionality:** Should users be able to export favorites as .sql files? Not in MVP; gather user requests first
3. **Multi-instance handling:** Should app enforce single-instance or just warn on file conflicts? Decision: Allow multi-instance; document race condition risk
4. **Query parameter prompting:** If favorite query contains placeholders (e.g., `WHERE id = ?`), should app prompt for values? Not in MVP; user manually edits after loading
