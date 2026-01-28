using System;
using System.Collections.Generic;
using System.Data.Odbc;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using DatabaseQueryWorkbench.Models;

namespace DatabaseQueryWorkbench.Managers
{
    /// <summary>
    /// Manages query history persistence and retrieval.
    /// </summary>
    public class QueryHistoryManager
    {
        private static readonly Lazy<QueryHistoryManager> _instance = new(() => new QueryHistoryManager());
        public static QueryHistoryManager Instance => _instance.Value;

        private List<QueryHistoryEntry> _history = new();
        private readonly string _filePath;
        private readonly string _dataDirectory;
        private const int MaxQueryLength = 100_000; // 100KB

        private QueryHistoryManager()
        {
            _dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DatabaseQueryWorkbench",
                "Data"
            );
            _filePath = Path.Combine(_dataDirectory, "history.json");
        }

        /// <summary>
        /// Adds a new history entry and saves to disk.
        /// </summary>
        public void AddEntry(QueryHistoryEntry entry)
        {
            if (entry == null) throw new ArgumentNullException(nameof(entry));

            // Truncate query text if needed
            if (entry.QueryText.Length > MaxQueryLength)
            {
                entry.QueryText = entry.QueryText.Substring(0, MaxQueryLength) + "[...truncated]";
                entry.IsTruncated = true;
            }

            // Sanitize connection string
            entry.ConnectionString = SanitizeConnectionString(entry.ConnectionString);

            _history.Add(entry);
            Save();
        }

        /// <summary>
        /// Retrieves history entries with optional date filtering.
        /// </summary>
        public IEnumerable<QueryHistoryEntry> GetEntries(DateTime? since = null)
        {
            var query = _history.AsEnumerable();

            if (since.HasValue)
            {
                query = query.Where(e => e.ExecutedAt >= since.Value);
            }

            return query.OrderByDescending(e => e.ExecutedAt);
        }

        /// <summary>
        /// Removes history entries older than the specified retention period.
        /// Preserves entries marked as favorites.
        /// </summary>
        public void PruneOldEntries(int retentionDays)
        {
            if (retentionDays <= 0) return;

            var cutoffDate = DateTime.Now.AddDays(-retentionDays);
            var entriesToRemove = _history
                .Where(e => e.ExecutedAt < cutoffDate && !e.IsFavorite)
                .ToList();

            foreach (var entry in entriesToRemove)
            {
                _history.Remove(entry);
            }

            if (entriesToRemove.Any())
            {
                Save();
            }
        }

        /// <summary>
        /// Saves history to disk with file locking and backup.
        /// </summary>
        public void Save()
        {
            try
            {
                EnsureDirectoryExists();

                // Backup existing file
                if (File.Exists(_filePath))
                {
                    var backupPath = _filePath + ".bak";
                    File.Copy(_filePath, backupPath, overwrite: true);
                }

                var json = JsonSerializer.Serialize(_history, new JsonSerializerOptions
                {
                    WriteIndented = true
                });

                // Write with file locking
                using (var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                using (var writer = new StreamWriter(stream))
                {
                    writer.Write(json);
                }
            }
            catch (IOException ex)
            {
                // Retry once after brief delay
                Thread.Sleep(500);
                try
                {
                    using (var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                    using (var writer = new StreamWriter(stream))
                    {
                        var json = JsonSerializer.Serialize(_history, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                        writer.Write(json);
                    }
                }
                catch (Exception retryEx)
                {
                    throw new InvalidOperationException(
                        "Failed to save history after retry. The file may be locked by another process.", retryEx);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save query history.", ex);
            }
        }

        /// <summary>
        /// Loads history from disk with corruption recovery.
        /// </summary>
        public void Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    _history = new List<QueryHistoryEntry>();
                    EnsureDirectoryExists();
                    return;
                }

                var json = File.ReadAllText(_filePath);
                _history = JsonSerializer.Deserialize<List<QueryHistoryEntry>>(json) ?? new List<QueryHistoryEntry>();
            }
            catch (JsonException)
            {
                // Backup corrupted file
                if (File.Exists(_filePath))
                {
                    var backupPath = _filePath + ".bak";
                    File.Copy(_filePath, backupPath, overwrite: true);
                }

                _history = new List<QueryHistoryEntry>();
                // Log error would go here if logging system exists
            }
            catch (Exception)
            {
                _history = new List<QueryHistoryEntry>();
            }
        }

        /// <summary>
        /// Removes password-related keywords from connection string.
        /// </summary>
        private string SanitizeConnectionString(string connectionString)
        {
            if (string.IsNullOrWhiteSpace(connectionString))
                return string.Empty;

            try
            {
                var builder = new OdbcConnectionStringBuilder(connectionString);

                // Remove common password keywords
                builder.Remove("PWD");
                builder.Remove("Password");
                builder.Remove("Pwd");

                return builder.ConnectionString;
            }
            catch
            {
                // If parsing fails, return empty to be safe
                return string.Empty;
            }
        }

        /// <summary>
        /// Ensures the data directory exists.
        /// </summary>
        private void EnsureDirectoryExists()
        {
            if (!Directory.Exists(_dataDirectory))
            {
                Directory.CreateDirectory(_dataDirectory);
            }
        }

        /// <summary>
        /// Deletes a specific history entry.
        /// </summary>
        public void DeleteEntry(Guid id)
        {
            var entry = _history.FirstOrDefault(e => e.Id == id);
            if (entry != null)
            {
                _history.Remove(entry);
                Save();
            }
        }

        /// <summary>
        /// Clears all history entries.
        /// </summary>
        public void ClearAll()
        {
            _history.Clear();
            Save();
        }
    }
}
