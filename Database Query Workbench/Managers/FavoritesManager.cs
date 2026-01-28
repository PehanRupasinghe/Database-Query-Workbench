using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading;
using DatabaseQueryWorkbench.Models;

namespace DatabaseQueryWorkbench.Managers
{
    /// <summary>
    /// Manages favorite queries persistence and operations.
    /// </summary>
    public class FavoritesManager
    {
        private static readonly Lazy<FavoritesManager> _instance = new(() => new FavoritesManager());
        public static FavoritesManager Instance => _instance.Value;

        private List<FavoriteQuery> _favorites = new();
        private readonly string _filePath;
        private readonly string _dataDirectory;

        private FavoritesManager()
        {
            _dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "DatabaseQueryWorkbench",
                "Data"
            );
            _filePath = Path.Combine(_dataDirectory, "favorites.json");
        }

        /// <summary>
        /// Adds a new favorite with duplicate name handling.
        /// </summary>
        public void AddFavorite(FavoriteQuery favorite)
        {
            if (favorite == null) throw new ArgumentNullException(nameof(favorite));
            if (string.IsNullOrWhiteSpace(favorite.Name))
                throw new ArgumentException("Favorite name cannot be empty.", nameof(favorite));

            // Handle duplicate names
            if (_favorites.Any(f => f.Name.Equals(favorite.Name, StringComparison.OrdinalIgnoreCase)))
            {
                favorite.Name = $"{favorite.Name} ({DateTime.Now:yyyy-MM-dd HH:mm})";
            }

            _favorites.Add(favorite);
            Save();
        }

        /// <summary>
        /// Updates an existing favorite with validation.
        /// </summary>
        public void UpdateFavorite(FavoriteQuery favorite)
        {
            if (favorite == null) throw new ArgumentNullException(nameof(favorite));
            if (string.IsNullOrWhiteSpace(favorite.Name))
                throw new ArgumentException("Favorite name cannot be empty.", nameof(favorite));

            var existing = _favorites.FirstOrDefault(f => f.Id == favorite.Id);
            if (existing != null)
            {
                existing.Name = favorite.Name;
                existing.QueryText = favorite.QueryText;
                existing.ConnectionString = favorite.ConnectionString;
                existing.Tags = favorite.Tags;
                existing.LastUsedAt = favorite.LastUsedAt;
                Save();
            }
        }

        /// <summary>
        /// Deletes a favorite and updates linked history entries.
        /// </summary>
        public void DeleteFavorite(Guid id)
        {
            var favorite = _favorites.FirstOrDefault(f => f.Id == id);
            if (favorite != null)
            {
                _favorites.Remove(favorite);

                // Update linked history entries
                var history = QueryHistoryManager.Instance.GetEntries()
                    .Where(h => h.FavoriteId == id);

                foreach (var entry in history)
                {
                    entry.IsFavorite = false;
                    entry.FavoriteId = null;
                }

                Save();
            }
        }

        /// <summary>
        /// Gets all favorites sorted by last used date.
        /// </summary>
        public IEnumerable<FavoriteQuery> GetFavorites()
        {
            return _favorites
                .OrderByDescending(f => f.LastUsedAt ?? DateTime.MinValue)
                .ThenByDescending(f => f.CreatedAt);
        }

        /// <summary>
        /// Gets favorites filtered by tag (case-insensitive).
        /// </summary>
        public IEnumerable<FavoriteQuery> GetFavoritesByTag(string tag)
        {
            if (string.IsNullOrWhiteSpace(tag))
                return GetFavorites();

            return _favorites
                .Where(f => !string.IsNullOrWhiteSpace(f.Tags) &&
                           f.Tags.Split(',').Any(t => t.Trim().Equals(tag, StringComparison.OrdinalIgnoreCase)))
                .OrderByDescending(f => f.LastUsedAt ?? DateTime.MinValue);
        }

        /// <summary>
        /// Saves favorites to disk with file locking and backup.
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

                var json = JsonSerializer.Serialize(_favorites, new JsonSerializerOptions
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
            catch (IOException)
            {
                // Retry once after brief delay
                Thread.Sleep(500);
                try
                {
                    using (var stream = new FileStream(_filePath, FileMode.Create, FileAccess.Write, FileShare.None))
                    using (var writer = new StreamWriter(stream))
                    {
                        var json = JsonSerializer.Serialize(_favorites, new JsonSerializerOptions
                        {
                            WriteIndented = true
                        });
                        writer.Write(json);
                    }
                }
                catch (Exception retryEx)
                {
                    throw new InvalidOperationException(
                        "Failed to save favorites after retry. The file may be locked by another process.", retryEx);
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException("Failed to save favorites.", ex);
            }
        }

        /// <summary>
        /// Loads favorites from disk with corruption recovery.
        /// </summary>
        public void Load()
        {
            try
            {
                if (!File.Exists(_filePath))
                {
                    _favorites = new List<FavoriteQuery>();
                    EnsureDirectoryExists();
                    return;
                }

                var json = File.ReadAllText(_filePath);
                _favorites = JsonSerializer.Deserialize<List<FavoriteQuery>>(json) ?? new List<FavoriteQuery>();
            }
            catch (JsonException)
            {
                // Backup corrupted file
                if (File.Exists(_filePath))
                {
                    var backupPath = _filePath + ".bak";
                    File.Copy(_filePath, backupPath, overwrite: true);
                }

                _favorites = new List<FavoriteQuery>();
            }
            catch (Exception)
            {
                _favorites = new List<FavoriteQuery>();
            }
        }

        /// <summary>
        /// Exports a favorite to a SQL file with metadata comments.
        /// </summary>
        public void ExportToSqlFile(Guid id, string filePath)
        {
            var favorite = _favorites.FirstOrDefault(f => f.Id == id);
            if (favorite == null)
                throw new ArgumentException("Favorite not found.", nameof(id));

            var content = $@"-- Favorite: {favorite.Name}
-- Created: {favorite.CreatedAt:yyyy-MM-dd HH:mm:ss}
-- Tags: {favorite.Tags ?? "None"}
-- Connection: {favorite.ConnectionString ?? "Not specified"}
-- Last Used: {(favorite.LastUsedAt.HasValue ? favorite.LastUsedAt.Value.ToString("yyyy-MM-dd HH:mm:ss") : "Never")}

{favorite.QueryText}
";

            File.WriteAllText(filePath, content);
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
        /// Gets a favorite by ID.
        /// </summary>
        public FavoriteQuery? GetFavorite(Guid id)
        {
            return _favorites.FirstOrDefault(f => f.Id == id);
        }
    }
}
