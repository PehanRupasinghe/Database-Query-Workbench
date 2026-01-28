using System;

namespace DatabaseQueryWorkbench.Models
{
    /// <summary>
    /// Represents a user-saved favorite query.
    /// </summary>
    public class FavoriteQuery
    {
        /// <summary>
        /// Unique identifier for this favorite.
        /// </summary>
        public Guid Id { get; init; } = Guid.NewGuid();

        /// <summary>
        /// User-defined name for this favorite.
        /// </summary>
        public string Name { get; set; } = string.Empty;

        /// <summary>
        /// The SQL query text.
        /// </summary>
        public string QueryText { get; set; } = string.Empty;

        /// <summary>
        /// Optional default connection string for this favorite.
        /// </summary>
        public string? ConnectionString { get; set; }

        /// <summary>
        /// Comma-separated tags for organization.
        /// </summary>
        public string? Tags { get; set; }

        /// <summary>
        /// Timestamp when the favorite was created.
        /// </summary>
        public DateTime CreatedAt { get; set; }

        /// <summary>
        /// Timestamp when the favorite was last loaded/used.
        /// </summary>
        public DateTime? LastUsedAt { get; set; }
    }
}
