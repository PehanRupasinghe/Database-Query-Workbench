using System;

namespace DatabaseQueryWorkbench.Models
{
    /// <summary>
    /// Represents a single query execution entry in the history.
    /// </summary>
    public class QueryHistoryEntry
    {
        /// <summary>
        /// Unique identifier for this history entry.
        /// </summary>
        public Guid Id { get; init; } = Guid.NewGuid();

        /// <summary>
        /// The SQL query text that was executed.
        /// </summary>
        public string QueryText { get; set; } = string.Empty;

        /// <summary>
        /// The sanitized ODBC connection string (passwords removed).
        /// </summary>
        public string ConnectionString { get; set; } = string.Empty;

        /// <summary>
        /// Timestamp when the query was executed.
        /// </summary>
        public DateTime ExecutedAt { get; set; }

        /// <summary>
        /// Execution time in milliseconds.
        /// </summary>
        public int ExecutionTimeMs { get; set; }

        /// <summary>
        /// Execution status (Success, Error, Cancelled).
        /// </summary>
        public QueryStatus Status { get; set; }

        /// <summary>
        /// Error message if Status is Error.
        /// </summary>
        public string? ErrorMessage { get; set; }

        /// <summary>
        /// Whether this entry is linked to a favorite.
        /// </summary>
        public bool IsFavorite { get; set; }

        /// <summary>
        /// Whether the query text was truncated for storage.
        /// </summary>
        public bool IsTruncated { get; set; }

        /// <summary>
        /// Reference to the favorite GUID if IsFavorite is true.
        /// </summary>
        public Guid? FavoriteId { get; set; }
    }
}
