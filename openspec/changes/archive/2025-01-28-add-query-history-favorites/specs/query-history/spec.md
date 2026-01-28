## ADDED Requirements

### Requirement: Automatic query capture
The system SHALL automatically capture every query execution attempt with complete metadata including query text, connection string, timestamp, execution time, and status.

#### Scenario: Successful query execution captured
- **WHEN** user executes a query that completes successfully
- **THEN** system creates a history entry with status "Success", execution time in milliseconds, query text, sanitized connection string, and current timestamp

#### Scenario: Failed query execution captured
- **WHEN** user executes a query that fails with an error
- **THEN** system creates a history entry with status "Error", error message, execution time, query text, sanitized connection string, and current timestamp

#### Scenario: Cancelled query execution captured
- **WHEN** user cancels a query execution in progress
- **THEN** system creates a history entry with status "Cancelled", partial execution time, query text, sanitized connection string, and current timestamp

### Requirement: Connection string sanitization
The system SHALL remove all password-related information from connection strings before storing them in history.

#### Scenario: Connection string with PWD keyword
- **WHEN** system stores a connection string containing "PWD=secret123"
- **THEN** history entry contains connection string with PWD keyword and value removed

#### Scenario: Connection string with Password keyword
- **WHEN** system stores a connection string containing "Password=mypassword"
- **THEN** history entry contains connection string with Password keyword and value removed

#### Scenario: Connection string with multiple sensitive keywords
- **WHEN** system stores a connection string containing both "Pwd" and "Password" keywords
- **THEN** history entry contains connection string with all password-related keywords removed

### Requirement: History persistence
The system SHALL persist query history entries to local storage in JSON format and load them on application startup.

#### Scenario: History saved on new entry
- **WHEN** system adds a new history entry
- **THEN** history file is updated with the new entry in JSON format at %APPDATA%\DatabaseQueryWorkbench\Data\history.json

#### Scenario: History loaded on startup
- **WHEN** application starts
- **THEN** system loads all history entries from history.json file if it exists

#### Scenario: Missing history file on startup
- **WHEN** application starts and history.json file does not exist
- **THEN** system initializes with empty history and creates directory structure

#### Scenario: Corrupted history file on startup
- **WHEN** application starts and history.json file contains invalid JSON
- **THEN** system backs up corrupted file as history.json.bak, logs error, and initializes with empty history

### Requirement: History retention policy
The system SHALL automatically remove history entries older than the configured retention period on application startup.

#### Scenario: Pruning old entries on startup with 30-day retention
- **WHEN** application starts with HistoryRetentionDays setting of 30
- **THEN** system removes all history entries with ExecutedAt timestamp older than 30 days ago

#### Scenario: Retention policy disabled
- **WHEN** application starts with HistoryRetentionDays setting of 0
- **THEN** system does not remove any history entries regardless of age

#### Scenario: Pruning preserves favorited entries
- **WHEN** system prunes old history entries
- **THEN** entries marked as IsFavorite=true are retained regardless of age

### Requirement: History retrieval
The system SHALL provide methods to retrieve history entries with optional filtering by date range.

#### Scenario: Retrieve all history entries
- **WHEN** caller requests history with no filters
- **THEN** system returns all history entries ordered by ExecutedAt descending (newest first)

#### Scenario: Retrieve history since specific date
- **WHEN** caller requests history since 7 days ago
- **THEN** system returns only entries with ExecutedAt within the last 7 days, ordered descending

### Requirement: Query text truncation
The system SHALL truncate query text longer than 100,000 characters before storing in history to prevent excessive file size.

#### Scenario: Normal query length stored completely
- **WHEN** system stores a query with 500 characters
- **THEN** entire query text is saved in history entry without modification

#### Scenario: Very long query truncated
- **WHEN** system stores a query with 150,000 characters
- **THEN** history entry contains first 100,000 characters plus truncation indicator "[...truncated]"

#### Scenario: Truncated query indicator in metadata
- **WHEN** system truncates a query
- **THEN** history entry includes IsTruncated flag set to true
