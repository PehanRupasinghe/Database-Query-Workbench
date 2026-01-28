## ADDED Requirements

### Requirement: Display favorites in list view
The system SHALL display favorite queries in a list view with columns for name, tags, creation date, and last used date.

#### Scenario: Favorites list shows all entries on load
- **WHEN** user opens favorites panel
- **THEN** system displays all favorites ordered by LastUsedAt descending (most recently used first)

#### Scenario: Empty favorites state
- **WHEN** user opens favorites panel with no favorites
- **THEN** list view displays "No favorites yet. Add a query to favorites to see it here." message

#### Scenario: Favorite entry displays truncated tags
- **WHEN** favorite has more than 3 tags
- **THEN** list view shows first 3 tags followed by "+N more" indicator

### Requirement: Search favorites by name or tags
The system SHALL allow users to search favorites by name or tag content.

#### Scenario: Search by favorite name
- **WHEN** user types "sales report" in search box
- **THEN** list view shows only favorites where Name contains "sales report" (case-insensitive)

#### Scenario: Search by tag
- **WHEN** user types "#monthly" in search box (with # prefix)
- **THEN** list view shows favorites containing "monthly" in tags field

#### Scenario: Search without results
- **WHEN** user searches for text not found in any favorite
- **THEN** list view displays "No matching favorites found" message

#### Scenario: Clear search
- **WHEN** user clears search box
- **THEN** list view restores full favorites list

### Requirement: Sort favorites
The system SHALL allow users to sort favorites by clicking column headers.

#### Scenario: Sort by name A-Z
- **WHEN** user clicks name column header
- **THEN** favorites display alphabetically by name ascending

#### Scenario: Sort by last used descending
- **WHEN** user clicks "Last Used" column header
- **THEN** most recently used favorites appear first, unused favorites (null LastUsedAt) appear last

#### Scenario: Sort by creation date newest first
- **WHEN** user clicks "Created" column header and sorts descending
- **THEN** favorites with most recent CreatedAt timestamps appear first

#### Scenario: Sort indicator visible
- **WHEN** favorites are sorted by column
- **THEN** column header displays arrow indicating sort direction

### Requirement: Load favorite to editor
The system SHALL populate query editor with favorite content when user activates a favorite.

#### Scenario: Double-click loads favorite
- **WHEN** user double-clicks favorite entry
- **THEN** query editor is populated with favorite's query text and connection string (if stored)

#### Scenario: Enter key loads favorite
- **WHEN** user selects favorite and presses Enter
- **THEN** favorite loads to editor same as double-click

#### Scenario: Confirm before replacing unsaved query
- **WHEN** user loads favorite while editor contains modified unsaved query
- **THEN** system shows confirmation "Current query will be replaced. Continue?" before loading

#### Scenario: LastUsedAt timestamp updated on load
- **WHEN** user loads any favorite to editor
- **THEN** favorite's LastUsedAt property updates to current timestamp

### Requirement: Edit favorite properties
The system SHALL allow users to edit favorite name, tags, and query text in-place.

#### Scenario: Rename favorite inline
- **WHEN** user clicks favorite name and it enters edit mode
- **THEN** user can type new name and press Enter to save or Esc to cancel

#### Scenario: Edit tags inline
- **WHEN** user clicks tags cell and enters edit mode
- **THEN** user can modify comma-separated tags and save with Enter

#### Scenario: Edit query text in dialog
- **WHEN** user selects "Edit Query" from context menu
- **THEN** system opens modal dialog with multi-line text editor showing favorite's query text

#### Scenario: Validation prevents empty name
- **WHEN** user tries to save favorite with empty name
- **THEN** system shows validation error and reverts to previous name

### Requirement: Create new favorite from UI
The system SHALL provide button to create new empty favorite with prompt for name and query text.

#### Scenario: New favorite button opens dialog
- **WHEN** user clicks "New Favorite" button in toolbar
- **THEN** system shows dialog with fields: Name, Query Text, Tags, Connection String (optional)

#### Scenario: Save new favorite with validation
- **WHEN** user fills Name and Query Text and clicks Save
- **THEN** system creates favorite with current timestamp for CreatedAt and null LastUsedAt

#### Scenario: Cancel new favorite
- **WHEN** user clicks Cancel in new favorite dialog
- **THEN** dialog closes without creating favorite

### Requirement: Delete favorites
The system SHALL allow users to delete selected favorites with confirmation.

#### Scenario: Delete single favorite
- **WHEN** user right-clicks favorite and selects "Delete"
- **THEN** system shows confirmation "Delete favorite '<name>'?" and removes if confirmed

#### Scenario: Delete multiple favorites
- **WHEN** user selects multiple favorites (Ctrl+Click) and presses Delete key
- **THEN** system shows confirmation "Delete N favorites?" and removes all if confirmed

#### Scenario: Update history links on delete
- **WHEN** user deletes favorite that was created from history entry
- **THEN** linked history entry's IsFavorite flag is set to false

### Requirement: Organize favorites with tags
The system SHALL provide tag management UI for filtering and organizing favorites.

#### Scenario: Tag filter dropdown
- **WHEN** user clicks tag filter dropdown
- **THEN** system shows list of all unique tags across favorites with usage count

#### Scenario: Filter by single tag
- **WHEN** user selects tag from filter dropdown
- **THEN** list view shows only favorites containing selected tag

#### Scenario: Filter by multiple tags
- **WHEN** user selects multiple tags from filter
- **THEN** list view shows favorites containing ANY of selected tags (OR logic)

#### Scenario: Clear tag filter
- **WHEN** user clicks "Clear Filters"
- **THEN** list view shows all favorites

### Requirement: Context menu actions
The system SHALL provide right-click context menu with actions on favorites.

#### Scenario: Context menu on favorite
- **WHEN** user right-clicks favorite entry
- **THEN** menu displays: "Load to Editor", "Edit", "Copy Query Text", "Export as SQL", "Delete"

#### Scenario: Copy query text to clipboard
- **WHEN** user selects "Copy Query Text"
- **THEN** favorite's query text is copied to system clipboard

#### Scenario: Export as SQL file
- **WHEN** user selects "Export as SQL"
- **THEN** system prompts for save location and creates .sql file with query text and metadata comments

### Requirement: Drag-and-drop to editor
The system SHALL allow users to drag favorite entries and drop them into query editor.

#### Scenario: Drag favorite to editor replaces content
- **WHEN** user drags favorite from list and drops on query editor
- **THEN** editor content is replaced with favorite's query text (with confirmation if unsaved changes exist)

#### Scenario: Drag favorite to editor appends with modifier key
- **WHEN** user drags favorite while holding Ctrl key and drops on editor
- **THEN** favorite's query text is appended to current editor content with newline separator

### Requirement: Keyboard shortcuts for favorites panel
The system SHALL support keyboard navigation and actions in favorites panel.

#### Scenario: Arrow keys navigate list
- **WHEN** user presses Up/Down arrow keys
- **THEN** selection moves to previous/next favorite in list

#### Scenario: F2 renames selected favorite
- **WHEN** user selects favorite and presses F2
- **THEN** favorite name enters edit mode for inline renaming

#### Scenario: Ctrl+F focuses search box
- **WHEN** user presses Ctrl+F while favorites panel has focus
- **THEN** search text box receives focus for quick searching

#### Scenario: Delete key removes favorite
- **WHEN** user selects favorite and presses Delete key
- **THEN** system prompts for confirmation and deletes if confirmed

### Requirement: Refresh favorites view
The system SHALL automatically refresh favorites list when favorites are added or modified through other UI paths.

#### Scenario: Auto-refresh on add from history
- **WHEN** user adds history entry to favorites while favorites panel is visible
- **THEN** new favorite appears in list immediately

#### Scenario: Manual refresh button
- **WHEN** user clicks refresh button in favorites toolbar
- **THEN** system reloads favorites from disk and updates list view

### Requirement: Export all favorites
The system SHALL allow users to export all favorites as single ZIP archive containing individual SQL files.

#### Scenario: Export all as ZIP
- **WHEN** user clicks "Export All" button
- **THEN** system creates ZIP file containing one .sql file per favorite named by favorite name (sanitized for filesystem)

#### Scenario: Export preserves folder structure by tags
- **WHEN** user exports favorites with tags
- **THEN** ZIP contains folders named by tags with favorites organized into tag folders

### Requirement: Import favorites from file
The system SHALL allow users to import favorites from JSON file to bulk-add favorites.

#### Scenario: Import from valid JSON
- **WHEN** user selects "Import" and chooses valid favorites.json file
- **THEN** system adds all favorites from file, assigning new GUIDs to avoid conflicts

#### Scenario: Import with duplicate names
- **WHEN** imported favorites have names matching existing favorites
- **THEN** system appends "(imported)" suffix to imported favorite names

#### Scenario: Import validation error
- **WHEN** user imports file with invalid JSON or missing required fields
- **THEN** system shows error message "Import failed: Invalid file format" and does not modify existing favorites
