## ADDED Requirements

### Requirement: Create favorite from current query
The system SHALL allow users to save the current query in the editor as a favorite with a user-specified name.

#### Scenario: Save current query as favorite with custom name
- **WHEN** user triggers "Add to Favorites" action and provides name "Monthly Sales Report"
- **THEN** system creates favorite entry with given name, current query text, current connection string, and current timestamp

#### Scenario: Save favorite without providing connection string
- **WHEN** user saves favorite without specifying a connection string
- **THEN** system stores favorite with null connection string (user must select connection when loading)

#### Scenario: Duplicate favorite name
- **WHEN** user saves favorite with name that already exists
- **THEN** system appends timestamp suffix to name (e.g., "Report" becomes "Report (2024-01-15 14:30)")

### Requirement: Create favorite from history entry
The system SHALL allow users to promote a history entry to a favorite with optional name customization.

#### Scenario: Add history entry to favorites with default name
- **WHEN** user selects "Add to Favorites" on history entry without specifying name
- **THEN** system creates favorite using first 50 characters of query text as default name

#### Scenario: Add history entry to favorites with custom name
- **WHEN** user selects "Add to Favorites" on history entry and provides custom name
- **THEN** system creates favorite with custom name, query text, and connection string from history entry

#### Scenario: Bidirectional link between history and favorite
- **WHEN** user creates favorite from history entry
- **THEN** original history entry IsFavorite flag is set to true and history stores favorite GUID reference

### Requirement: Tag management
The system SHALL allow users to assign comma-separated tags to favorites for organization and filtering.

#### Scenario: Add tags to favorite
- **WHEN** user edits favorite and sets tags to "reporting,sales,monthly"
- **THEN** system stores tags as comma-separated string in favorite entry

#### Scenario: Search favorites by tag
- **WHEN** user filters favorites by tag "sales"
- **THEN** system returns all favorites containing "sales" in their tags field (case-insensitive)

#### Scenario: Multiple tag filtering
- **WHEN** user filters favorites with multiple tags "sales,monthly"
- **THEN** system returns favorites containing ANY of the specified tags (OR logic)

### Requirement: Rename favorite
The system SHALL allow users to rename existing favorites while preserving all other metadata.

#### Scenario: Rename favorite successfully
- **WHEN** user renames favorite from "Old Name" to "New Name"
- **THEN** favorite Name property is updated, LastModifiedAt timestamp is updated, and ID remains unchanged

#### Scenario: Rename to empty string prevented
- **WHEN** user attempts to rename favorite to empty or whitespace-only string
- **THEN** system rejects rename and shows validation error "Name cannot be empty"

### Requirement: Delete favorite
The system SHALL allow users to permanently remove favorites from storage.

#### Scenario: Delete single favorite
- **WHEN** user selects "Delete" on favorite entry
- **THEN** system removes favorite from favorites.json and updates any linked history entries to set IsFavorite=false

#### Scenario: Delete multiple favorites
- **WHEN** user selects multiple favorites and triggers batch delete
- **THEN** system removes all selected favorites and updates linked history entries

### Requirement: Load favorite to editor
The system SHALL populate the query editor and optionally the connection string field with favorite content when user loads a favorite.

#### Scenario: Load favorite with connection string
- **WHEN** user double-clicks favorite that has connection string stored
- **THEN** system populates query editor with query text and connection string field with stored connection

#### Scenario: Load favorite without connection string
- **WHEN** user loads favorite with null connection string
- **THEN** system populates only query editor, leaving connection string field unchanged

#### Scenario: Update LastUsedAt on load
- **WHEN** user loads any favorite
- **THEN** system updates favorite's LastUsedAt timestamp to current time

### Requirement: Favorites persistence
The system SHALL persist favorites to local storage in JSON format and load them on application startup.

#### Scenario: Favorites saved after modification
- **WHEN** user creates, updates, or deletes a favorite
- **THEN** favorites.json file is updated with all current favorites

#### Scenario: Favorites loaded on startup
- **WHEN** application starts
- **THEN** system loads all favorites from favorites.json ordered by LastUsedAt descending

#### Scenario: Corrupted favorites file recovery
- **WHEN** application starts and favorites.json contains invalid JSON
- **THEN** system backs up file as favorites.json.bak, logs error, and initializes with empty favorites list

### Requirement: Export favorite as SQL file
The system SHALL allow users to export individual favorites as .sql text files for external use.

#### Scenario: Export favorite to file
- **WHEN** user selects "Export as SQL" on favorite
- **THEN** system prompts for save location and creates .sql file containing query text with comment header including favorite name and tags

#### Scenario: Export with metadata comments
- **WHEN** system exports favorite as SQL file
- **THEN** file begins with SQL comments containing favorite name, creation date, tags, and connection info (if present)

### Requirement: Sort favorites
The system SHALL allow users to sort favorites by name, creation date, or last used date.

#### Scenario: Sort by name ascending
- **WHEN** user selects sort by name A-Z
- **THEN** favorites list displays entries alphabetically by Name property

#### Scenario: Sort by last used descending
- **WHEN** user selects sort by "Most Recently Used"
- **THEN** favorites with most recent LastUsedAt timestamps appear first, null LastUsedAt entries appear last

#### Scenario: Sort by creation date descending
- **WHEN** user selects sort by "Newest First"
- **THEN** favorites display with most recent CreatedAt timestamps first
