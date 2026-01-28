## ADDED Requirements

### Requirement: Display history in list view
The system SHALL display query history entries in a sortable list view with columns for timestamp, query preview, connection, execution time, and status.

#### Scenario: History list shows all entries on load
- **WHEN** user opens history panel
- **THEN** system displays all history entries in list view ordered by timestamp descending (newest first)

#### Scenario: History entry displays truncated query text
- **WHEN** history entry query text exceeds 100 characters
- **THEN** list view displays first 100 characters followed by "..." in query preview column

#### Scenario: Status column displays colored indicators
- **WHEN** history list is displayed
- **THEN** Success entries show green indicator, Error entries show red indicator, and Cancelled entries show yellow indicator

#### Scenario: Empty history state
- **WHEN** user opens history panel with no entries
- **THEN** list view displays "No query history yet. Execute a query to see it here." message

### Requirement: Filter history by date range
The system SHALL allow users to filter history entries by selecting predefined or custom date ranges.

#### Scenario: Filter by "Last 7 Days"
- **WHEN** user selects "Last 7 Days" filter
- **THEN** list view shows only entries with ExecutedAt within 7 days from current date

#### Scenario: Filter by "Today"
- **WHEN** user selects "Today" filter
- **THEN** list view shows only entries executed today (since midnight)

#### Scenario: Filter by custom date range
- **WHEN** user selects "Custom Range" and inputs start date 2024-01-01 and end date 2024-01-31
- **THEN** list view shows entries with ExecutedAt between selected dates inclusive

#### Scenario: Clear date filter
- **WHEN** user clicks "Clear Filter"
- **THEN** list view displays all history entries regardless of date

### Requirement: Filter history by status
The system SHALL allow users to filter history entries by execution status.

#### Scenario: Show only successful queries
- **WHEN** user checks "Success" status filter
- **THEN** list view displays only entries with Status = Success

#### Scenario: Show only errors
- **WHEN** user checks "Error" status filter
- **THEN** list view displays only entries with Status = Error and shows error messages in tooltip on hover

#### Scenario: Multiple status filters
- **WHEN** user checks both "Success" and "Cancelled" filters
- **THEN** list view shows entries matching ANY selected status (OR logic)

### Requirement: Search history by text
The system SHALL allow users to search history entries by query text content.

#### Scenario: Search finds matching query text
- **WHEN** user types "SELECT * FROM users" in search box
- **THEN** list view filters to show only entries where query text contains the search term (case-insensitive)

#### Scenario: Search with no results
- **WHEN** user searches for text that doesn't exist in any history entry
- **THEN** list view displays "No matching history entries found" message

#### Scenario: Clear search
- **WHEN** user clears search box
- **THEN** list view restores full history list with active filters applied

### Requirement: Sort history columns
The system SHALL allow users to sort history by clicking column headers.

#### Scenario: Sort by timestamp ascending
- **WHEN** user clicks timestamp column header once
- **THEN** history entries display oldest first

#### Scenario: Sort by execution time descending
- **WHEN** user clicks execution time column header
- **THEN** entries with longest execution times appear first

#### Scenario: Sort indicator visible
- **WHEN** list is sorted by any column
- **THEN** column header displays up/down arrow indicator showing sort direction

### Requirement: Load history entry to editor
The system SHALL populate the query editor with selected history entry when user double-clicks or presses Enter.

#### Scenario: Double-click loads query
- **WHEN** user double-clicks history entry
- **THEN** query editor text is replaced with history entry query text and connection string field is populated

#### Scenario: Load confirms if editor has unsaved changes
- **WHEN** user loads history entry while editor contains modified unsaved query
- **THEN** system shows confirmation dialog "Current query will be replaced. Continue?" before loading

#### Scenario: Keyboard shortcut to load
- **WHEN** user selects history entry and presses Enter
- **THEN** entry loads into editor same as double-click behavior

### Requirement: View detailed history entry information
The system SHALL display full details of history entry in tooltip or detail pane on selection.

#### Scenario: Hover shows full query text
- **WHEN** user hovers mouse over history entry with truncated query
- **THEN** tooltip displays full untruncated query text

#### Scenario: Selection shows detail pane
- **WHEN** user single-clicks history entry
- **THEN** detail pane below list shows full query text, complete connection string, execution time, timestamp, and error message if Status = Error

#### Scenario: Error details displayed
- **WHEN** user selects history entry with Status = Error
- **THEN** detail pane displays full stack trace or error message in read-only text box

### Requirement: Delete history entries
The system SHALL allow users to delete selected history entries individually or in batch.

#### Scenario: Delete single entry
- **WHEN** user right-clicks history entry and selects "Delete"
- **THEN** entry is removed from list and history.json is updated

#### Scenario: Delete multiple selected entries
- **WHEN** user selects multiple entries (Ctrl+Click) and presses Delete key
- **THEN** all selected entries are removed with single confirmation dialog

#### Scenario: Delete all history
- **WHEN** user clicks "Clear All History" button
- **THEN** system shows confirmation "Delete all history entries? This cannot be undone." and removes all entries if confirmed

#### Scenario: Cannot delete favorited entries warning
- **WHEN** user attempts to delete history entry where IsFavorite = true
- **THEN** system shows warning "This entry is linked to a favorite. Remove from favorites first or delete will break the link."

### Requirement: Context menu actions
The system SHALL provide right-click context menu with common actions on history entries.

#### Scenario: Context menu on entry
- **WHEN** user right-clicks history entry
- **THEN** menu displays options: "Load to Editor", "Add to Favorites", "Copy Query Text", "Delete"

#### Scenario: Copy query text to clipboard
- **WHEN** user selects "Copy Query Text" from context menu
- **THEN** history entry's full query text is copied to system clipboard

#### Scenario: Add to favorites from context menu
- **WHEN** user selects "Add to Favorites" from history context menu
- **THEN** system prompts for favorite name and creates favorite from history entry

### Requirement: Refresh history view
The system SHALL automatically refresh history list when new queries are executed without requiring manual refresh.

#### Scenario: Auto-refresh on new execution
- **WHEN** user executes query while history panel is visible
- **THEN** new history entry appears at top of list immediately after execution completes

#### Scenario: Manual refresh button
- **WHEN** user clicks refresh button in history toolbar
- **THEN** system reloads history from disk and updates list view

### Requirement: Export history to CSV
The system SHALL allow users to export filtered history view to CSV file for external analysis.

#### Scenario: Export current filtered view
- **WHEN** user clicks "Export to CSV" with active filters
- **THEN** system saves CSV file containing only visible filtered entries with columns: Timestamp, Query, Connection, ExecutionTime, Status, ErrorMessage

#### Scenario: Export includes headers
- **WHEN** system exports history to CSV
- **THEN** first row contains column headers matching list view column names
