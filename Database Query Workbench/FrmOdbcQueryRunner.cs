using System;
using System.Data;
using System.Data.Odbc;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using DatabaseQueryWorkbench.Managers;
using DatabaseQueryWorkbench.Models;
using DatabaseQueryWorkbench.Theming;

namespace DatabaseQueryWorkbench.Features.EBBSFilesUpload
{
    public partial class FrmOdbcQueryRunner : Form
    {
        private CancellationTokenSource? _cts;

        public FrmOdbcQueryRunner()
        {
            InitializeComponent();

            // Subscribe to theme changes
            ThemeManager.ThemeChanged += OnThemeChanged;

            // Wire up toggle button
            btnTogglePanel.Click += btnTogglePanel_Click;

            // Wire up ListView events
            lvHistory.DoubleClick += lvHistory_DoubleClick;
            lvFavorites.DoubleClick += lvFavorites_DoubleClick;
            lvHistory.ColumnClick += LvHistory_ColumnClick;
            lvFavorites.ColumnClick += LvFavorites_ColumnClick;

            // Create filter panels
            CreateHistoryFilterPanel();
            CreateFavoritesSearchPanel();

            // Create context menus
            CreateHistoryContextMenu();
            CreateFavoritesContextMenu();

            // Add "Save as Favorite" button near execute button
            var btnSaveFavorite = new Button
            {
                Text = "Save as Favorite",
                Location = new Point(138, 8),
                Size = new Size(120, 25),
                BackColor = Color.FromArgb(31, 118, 189),
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Cursor = Cursors.Hand
            };
            btnSaveFavorite.FlatAppearance.BorderSize = 0;
            btnSaveFavorite.FlatAppearance.MouseOverBackColor = Color.FromArgb(45, 66, 91);
            btnSaveFavorite.Click += BtnSaveFavorite_Click;
            this.Controls.Add(btnSaveFavorite);

            // Optional hotkeys
            KeyPreview = true;
            KeyDown += Form_KeyDown;
        }

        private void FrmOdbcQueryRunner_Load(object sender, EventArgs e)
        {
            // Hide loaders initially
            pBLoadingODBCSQLQuery.Visible = false;
            pBLoadingExecutionLog.Visible = false;
            pBLoadingRecordList.Visible = false;

            // Sample query (remove if not needed)
            if (string.IsNullOrWhiteSpace(richTextODBCSQLQuery.Text))
                richTextODBCSQLQuery.Text = "SELECT 1 AS One;";

            // Apply current theme on form load
            this.ApplyTheme(ThemeManager.CurrentTheme);

            // Apply theme to new controls
            splitMain.ApplySplitContainerTheme(ThemeManager.CurrentTheme);
            tabHistoryFavorites.ApplyTabControlTheme(ThemeManager.CurrentTheme);
            lvHistory.ApplyListViewTheme(ThemeManager.CurrentTheme);
            lvFavorites.ApplyListViewTheme(ThemeManager.CurrentTheme);

            // Populate history and favorites lists
            PopulateHistoryList();
            PopulateFavoritesList();
        }

        private void OnThemeChanged(object? sender, ThemeChangedEventArgs e)
        {
            // Update theme when it changes
            this.ApplyTheme(e.NewTheme);

            // Explicitly apply to new UI controls
            splitMain.ApplySplitContainerTheme(e.NewTheme);
            tabHistoryFavorites.ApplyTabControlTheme(e.NewTheme);
            lvHistory.ApplyListViewTheme(e.NewTheme);
            lvFavorites.ApplyListViewTheme(e.NewTheme);
        }

        private void Form_KeyDown(object? sender, KeyEventArgs e)
        {
            // F5: Execute query
            if (e.KeyCode == Keys.F5)
            {
                btnV1Execute.PerformClick();
                e.Handled = true;
                return;
            }

            // Ctrl+L: Clear log
            if (e.Control && e.KeyCode == Keys.L)
            {
                btnV1ClearLog.PerformClick();
                e.Handled = true;
                return;
            }

            // Ctrl+H: Toggle history/favorites panel
            if (e.Control && e.KeyCode == Keys.H)
            {
                btnTogglePanel.PerformClick();
                e.Handled = true;
                return;
            }

            // Ctrl+R: Refresh history and favorites lists
            if (e.Control && e.KeyCode == Keys.R)
            {
                PopulateHistoryList();
                PopulateFavoritesList();
                AppendLog("INFO", "History and favorites refreshed");
                e.Handled = true;
                return;
            }

            // Delete key: Delete selected history or favorite
            if (e.KeyCode == Keys.Delete)
            {
                if (tabHistoryFavorites.SelectedTab == tabPageHistory && lvHistory.SelectedItems.Count > 0)
                {
                    HistoryDelete_Click(sender, e);
                    e.Handled = true;
                }
                else if (tabHistoryFavorites.SelectedTab == tabPageFavorites && lvFavorites.SelectedItems.Count > 0)
                {
                    FavoritesDelete_Click(sender, e);
                    e.Handled = true;
                }
                return;
            }

            // F2: Rename favorite
            if (e.KeyCode == Keys.F2)
            {
                if (tabHistoryFavorites.SelectedTab == tabPageFavorites && lvFavorites.SelectedItems.Count > 0)
                {
                    FavoritesRename_Click(sender, e);
                    e.Handled = true;
                }
                return;
            }

            // Enter: Load selected item to editor
            if (e.KeyCode == Keys.Enter)
            {
                if (tabHistoryFavorites.SelectedTab == tabPageHistory && lvHistory.SelectedItems.Count > 0)
                {
                    lvHistory_DoubleClick(sender, e);
                    e.Handled = true;
                }
                else if (tabHistoryFavorites.SelectedTab == tabPageFavorites && lvFavorites.SelectedItems.Count > 0)
                {
                    lvFavorites_DoubleClick(sender, e);
                    e.Handled = true;
                }
                return;
            }

            // Ctrl+C: Copy query text (when ListView has focus)
            if (e.Control && e.KeyCode == Keys.C)
            {
                if (tabHistoryFavorites.SelectedTab == tabPageHistory && lvHistory.Focused && lvHistory.SelectedItems.Count > 0)
                {
                    HistoryCopyQuery_Click(sender, e);
                    e.Handled = true;
                }
                else if (tabHistoryFavorites.SelectedTab == tabPageFavorites && lvFavorites.Focused && lvFavorites.SelectedItems.Count > 0)
                {
                    FavoritesCopyQuery_Click(sender, e);
                    e.Handled = true;
                }
                return;
            }
        }

        private async void btnV1Execute_Click(object sender, EventArgs e)
        {
            // === Read inputs from your textboxes ===
            string connStr = (txtConnectionString?.Text ?? "").Trim();
            string sql = (richTextODBCSQLQuery?.Text ?? "").Trim();

            if (string.IsNullOrWhiteSpace(connStr))
            {
                AppendLog("WARN", "Connection string is empty.");
                return;
            }
            if (string.IsNullOrWhiteSpace(sql))
            {
                AppendLog("WARN", "Query is empty.");
                return;
            }

            int timeoutSec = 120;
            if (int.TryParse(txtTimeoutSec?.Text, out var parsed) && parsed > 0)
                timeoutSec = parsed;

            // UI state
            btnV1Execute.Enabled = false;
            btnV1Cancel.Enabled = true;
            pBLoadingODBCSQLQuery.Visible = true;
            pBLoadingExecutionLog.Visible = true;
            pBLoadingRecordList.Visible = true;

            dgvV1P2RecordList.DataSource = null;
            lblV1P2Records.Text = "0 : Records";

            _cts = new CancellationTokenSource();
            var sw = Stopwatch.StartNew();

            // Prepare history entry
            var historyEntry = new QueryHistoryEntry
            {
                QueryText = sql,
                ConnectionString = connStr,
                ExecutedAt = DateTime.Now,
                Status = QueryStatus.Success
            };

            try
            {
                AppendLog("INFO", "Opening ODBC connection...");
                using var conn = new OdbcConnection(connStr);
                await conn.OpenAsync(_cts.Token);

                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.CommandTimeout = timeoutSec;

                // Prefer reader (SELECT). If no result set, fall back to non-query.
                try
                {
                    using var reader = await cmd.ExecuteReaderAsync(_cts.Token);

                    if (!reader.HasRows && reader.FieldCount == 0)
                    {
                        // No result set → DDL/DML path
                        int affected = await ExecuteNonQueryFallback(connStr, sql, timeoutSec, _cts.Token);
                        sw.Stop();
                        historyEntry.ExecutionTimeMs = (int)sw.ElapsedMilliseconds;
                        historyEntry.Status = QueryStatus.Success;
                        QueryHistoryManager.Instance.AddEntry(historyEntry);
                        AppendLog("INFO", $"Non-query executed. Rows affected: {affected}. Elapsed: {sw.ElapsedMilliseconds} ms.");
                        return;
                    }

                    var dt = new DataTable();
                    dt.Load(reader); // first result set
                    BindResult(dt);
                    dgvV1P2RecordList.DataSource = dt;
                    lblV1P2Records.Text = $"{dt.Rows.Count:n0} : Records";

                    sw.Stop();
                    historyEntry.ExecutionTimeMs = (int)sw.ElapsedMilliseconds;
                    historyEntry.Status = QueryStatus.Success;
                    QueryHistoryManager.Instance.AddEntry(historyEntry);
                    AppendLog("INFO", $"Loaded {dt.Rows.Count:n0} row(s). Elapsed: {sw.ElapsedMilliseconds} ms.");
                }
                catch (OdbcException ex) when (IsNoResultSet(ex))
                {
                    // Some drivers throw when no result set
                    int affected = await ExecuteNonQueryFallback(connStr, sql, timeoutSec, _cts.Token);
                    sw.Stop();
                    historyEntry.ExecutionTimeMs = (int)sw.ElapsedMilliseconds;
                    historyEntry.Status = QueryStatus.Success;
                    QueryHistoryManager.Instance.AddEntry(historyEntry);
                    AppendLog("INFO", $"Non-query executed. Rows affected: {affected}. Elapsed: {sw.ElapsedMilliseconds} ms.");
                }
            }
            catch (OperationCanceledException)
            {
                sw.Stop();
                historyEntry.ExecutionTimeMs = (int)sw.ElapsedMilliseconds;
                historyEntry.Status = QueryStatus.Cancelled;
                QueryHistoryManager.Instance.AddEntry(historyEntry);
                AppendLog("WARN", $"Execution cancelled after {sw.ElapsedMilliseconds} ms.");
            }
            catch (Exception ex)
            {
                sw.Stop();
                historyEntry.ExecutionTimeMs = (int)sw.ElapsedMilliseconds;
                historyEntry.Status = QueryStatus.Error;
                historyEntry.ErrorMessage = ex.ToString();
                QueryHistoryManager.Instance.AddEntry(historyEntry);
                AppendLog("ERROR", ex.ToString());
            }
            finally
            {
                _cts?.Dispose();
                _cts = null;

                btnV1Execute.Enabled = true;
                btnV1Cancel.Enabled = false;
                pBLoadingODBCSQLQuery.Visible = false;
                pBLoadingExecutionLog.Visible = false;
                pBLoadingRecordList.Visible = false;

                // Refresh history list to show new entry
                PopulateHistoryList();
            }
        }

        private void btnV1Cancel_Click(object sender, EventArgs e)
        {
            _cts?.Cancel();
        }

        private void btnV1ClearLog_Click(object sender, EventArgs e)
        {
            txtExecutionLog.Clear();
        }

        private void btnTogglePanel_Click(object? sender, EventArgs e)
        {
            // Toggle panel visibility
            if (splitMain.Panel1Collapsed)
            {
                splitMain.Panel1Collapsed = false;
                btnTogglePanel.Text = "Hide History (Ctrl+H)";
            }
            else
            {
                splitMain.Panel1Collapsed = true;
                btnTogglePanel.Text = "Show History (Ctrl+H)";
            }
        }

        // ---- helpers ----
        private static async Task<int> ExecuteNonQueryFallback(string connStr, string sql, int timeoutSec, CancellationToken ct)
        {
            using var conn = new OdbcConnection(connStr);
            await conn.OpenAsync(ct);
            using var cmd = conn.CreateCommand();
            cmd.CommandText = sql;
            cmd.CommandTimeout = timeoutSec;
            return await cmd.ExecuteNonQueryAsync(ct);
        }

        private static bool IsNoResultSet(OdbcException ex)
        {
            var msg = (ex.Message ?? string.Empty).ToLowerInvariant();
            return msg.Contains("no results") ||
                   msg.Contains("no resultset") ||
                   msg.Contains("result set not generated");
        }

        private void AppendLog(string level, string message)
        {
            if (txtExecutionLog.InvokeRequired)
            {
                txtExecutionLog.BeginInvoke(new Action(() => AppendLog(level, message)));
                return;
            }

            Color color = Color.White;
            switch (level.ToUpperInvariant())
            {
                case "INFO":
                    color = Color.LightGreen;
                    break;
                case "WARN":
                    color = Color.Yellow;
                    break;
                case "ERROR":
                    color = Color.OrangeRed;
                    break;
                case "DEBUG":
                    color = Color.LightBlue;
                    break;
            }

            string line = $"{DateTime.Now:yyyy-MM-dd HH:mm:ss.fff} [{level}] {message}{Environment.NewLine}";

            // Move caret to end
            txtExecutionLog.SelectionStart = txtExecutionLog.TextLength;
            txtExecutionLog.SelectionLength = 0;

            // Apply color
            txtExecutionLog.SelectionColor = color;
            txtExecutionLog.AppendText(line);

            // Reset
            txtExecutionLog.SelectionColor = txtExecutionLog.ForeColor;
        }

        // --- Add to your form class ---
        private bool _gridEventsWired;

        private void BindResult(DataTable dt)
        {
            dgvV1P2RecordList.AutoGenerateColumns = false;
            dgvV1P2RecordList.Columns.Clear();

            foreach (DataColumn dc in dt.Columns)
            {
                DataGridViewColumn col;

                if (dc.DataType == typeof(byte[]))
                {
                    // We’ll convert byte[] -> Image at runtime (only if valid)
                    col = new DataGridViewImageColumn
                    {
                        HeaderText = dc.ColumnName,
                        DataPropertyName = dc.ColumnName,   // still bind to the byte[]
                        ImageLayout = DataGridViewImageCellLayout.Zoom
                    };
                }
                else
                {
                    col = new DataGridViewTextBoxColumn
                    {
                        HeaderText = dc.ColumnName,
                        DataPropertyName = dc.ColumnName
                    };
                }

                col.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
                dgvV1P2RecordList.Columns.Add(col);
            }

            dgvV1P2RecordList.DataSource = dt;
            lblV1P2Records.Text = $"{dt.Rows.Count:n0} : Records";

            if (!_gridEventsWired)
            {
                _gridEventsWired = true;

                // Suppress the default popup
                dgvV1P2RecordList.DataError += (s, e) => { e.ThrowException = false; };

                // Convert byte[] to preview image OR fallback text
                dgvV1P2RecordList.CellFormatting += (s, e) =>
                {
                    if (e.Value is byte[] bytes)
                    {
                        if (bytes.Length == 0)
                        {
                            // empty blob
                            e.Value = "(empty)";
                            e.FormattingApplied = true;
                            return;
                        }

                        // Try fast header check; only then attempt decode
                        if (IsLikelyImage(bytes) && TryDecodeThumbnail(bytes, 256, out var thumb))
                        {
                            e.Value = thumb;            // Image shown in ImageColumn
                            e.FormattingApplied = true;
                        }
                        else
                        {
                            // Not an image → show size text.
                            // If this is an ImageColumn, swap to text by painting cell value as string.
                            // Easiest approach: just set formatted value to size string; grid will render the string.
                            e.Value = $"{bytes.Length:n0} bytes";
                            e.FormattingApplied = true;
                        }
                    }
                };

                // Optional: double-click image to view full size
                dgvV1P2RecordList.CellDoubleClick += (s, e) =>
                {
                    if (e.RowIndex < 0 || e.ColumnIndex < 0) return;
                    if (dgvV1P2RecordList.Rows[e.RowIndex].DataBoundItem is DataRowView drv)
                    {
                        var dc = drv.Row.Table.Columns[e.ColumnIndex];
                        if (dc.DataType == typeof(byte[]) && drv.Row[e.ColumnIndex] is byte[] blob && blob.Length > 0)
                        {
                            if (TryDecodeImage(blob, out var img))
                            {
                                using (img)
                                using (var viewer = new Form { Text = dc.ColumnName, Width = 900, Height = 700, StartPosition = FormStartPosition.CenterParent })
                                {
                                    var pb = new PictureBox { Dock = DockStyle.Fill, SizeMode = PictureBoxSizeMode.Zoom, Image = (Image)img.Clone() };
                                    viewer.Controls.Add(pb);
                                    viewer.ShowDialog(this);
                                }
                            }
                        }
                    }
                };
            }
        }

        // ---- Helpers: image sniff & safe decode ----

        private static bool IsLikelyImage(byte[] b)
        {
            // PNG 89 50 4E 47
            if (b.Length > 8 && b[0] == 0x89 && b[1] == 0x50 && b[2] == 0x4E && b[3] == 0x47) return true;
            // JPEG FF D8
            if (b.Length > 3 && b[0] == 0xFF && b[1] == 0xD8) return true;
            // GIF 47 49 46
            if (b.Length > 3 && b[0] == 0x47 && b[1] == 0x49 && b[2] == 0x46) return true;
            // BMP 42 4D
            if (b.Length > 2 && b[0] == 0x42 && b[1] == 0x4D) return true;
            // TIFF (II*\0 or MM\0*)
            if (b.Length > 4 && ((b[0] == 0x49 && b[1] == 0x49 && b[2] == 0x2A && b[3] == 0x00) ||
                                 (b[0] == 0x4D && b[1] == 0x4D && b[2] == 0x00 && b[3] == 0x2A))) return true;
            // ICO 00 00 01 00
            if (b.Length > 4 && b[0] == 0x00 && b[1] == 0x00 && b[2] == 0x01 && b[3] == 0x00) return true;

            return false;
        }

        private static bool TryDecodeImage(byte[] bytes, out Image? image)
        {
            try
            {
                using var ms = new MemoryStream(bytes, writable: false);
                image = Image.FromStream(ms, useEmbeddedColorManagement: false, validateImageData: true);
                return true;
            }
            catch
            {
                image = null;
                return false;
            }
        }

        private static bool TryDecodeThumbnail(byte[] bytes, int maxEdge, out Image? thumb)
        {
            thumb = null;
            if (!TryDecodeImage(bytes, out var img) || img == null) return false;

            using (img)
            {
                // Scale down proportionally
                var ratio = Math.Max(img.Width, img.Height) / (double)maxEdge;
                var w = ratio > 1 ? (int)Math.Round(img.Width / ratio) : img.Width;
                var h = ratio > 1 ? (int)Math.Round(img.Height / ratio) : img.Height;

                var bmp = new Bitmap(w, h);
                using var g = Graphics.FromImage(bmp);
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.Clear(Color.Transparent);
                g.DrawImage(img, new Rectangle(0, 0, w, h));
                thumb = bmp;
                return true;
            }
        }

        // ---- History & Favorites UI Methods ----

        /// <summary>
        /// Populates the history ListView with entries from the manager.
        /// </summary>
        private void PopulateHistoryList()
        {
            lvHistory.Items.Clear();

            var entries = QueryHistoryManager.Instance.GetEntries().ToList();

            if (!entries.Any())
            {
                // Show empty state - we'll handle this with a label overlay or message
                return;
            }

            foreach (var entry in entries)
            {
                // Truncate query text to 100 characters
                string queryPreview = entry.QueryText.Length > 100
                    ? entry.QueryText.Substring(0, 100) + "..."
                    : entry.QueryText;

                // Replace newlines with spaces for display
                queryPreview = queryPreview.Replace("\r\n", " ").Replace("\n", " ");

                var item = new ListViewItem(entry.ExecutedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                item.SubItems.Add(queryPreview);
                item.SubItems.Add(entry.ConnectionString);
                item.SubItems.Add(entry.ExecutionTimeMs.ToString());
                item.SubItems.Add(entry.Status.ToString());

                // Set color based on status
                switch (entry.Status)
                {
                    case QueryStatus.Success:
                        item.ForeColor = Color.Green;
                        break;
                    case QueryStatus.Error:
                        item.ForeColor = Color.Red;
                        break;
                    case QueryStatus.Cancelled:
                        item.ForeColor = Color.Orange;
                        break;
                }

                // Store the entry in the Tag for later retrieval
                item.Tag = entry;

                lvHistory.Items.Add(item);
            }
        }

        /// <summary>
        /// Populates the favorites ListView with entries from the manager.
        /// </summary>
        private void PopulateFavoritesList()
        {
            lvFavorites.Items.Clear();

            var favorites = FavoritesManager.Instance.GetFavorites().ToList();

            if (!favorites.Any())
            {
                // Show empty state
                return;
            }

            foreach (var favorite in favorites)
            {
                var item = new ListViewItem(favorite.Name);
                
                // Truncate tags if more than 3
                string tagsDisplay = favorite.Tags ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(tagsDisplay))
                {
                    var tags = tagsDisplay.Split(',').Select(t => t.Trim()).ToArray();
                    if (tags.Length > 3)
                    {
                        tagsDisplay = string.Join(", ", tags.Take(3)) + $" +{tags.Length - 3} more";
                    }
                }

                item.SubItems.Add(tagsDisplay);
                item.SubItems.Add(favorite.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
                
                // Format last used date
                string lastUsed = favorite.LastUsedAt.HasValue
                    ? FormatRelativeTime(favorite.LastUsedAt.Value)
                    : "Never";
                item.SubItems.Add(lastUsed);

                // Store the favorite in the Tag
                item.Tag = favorite;

                lvFavorites.Items.Add(item);
            }
        }

        /// <summary>
        /// Formats a DateTime as relative time (e.g., "2 hours ago").
        /// </summary>
        private string FormatRelativeTime(DateTime dateTime)
        {
            var span = DateTime.Now - dateTime;

            if (span.TotalMinutes < 1)
                return "Just now";
            if (span.TotalMinutes < 60)
                return $"{(int)span.TotalMinutes} min ago";
            if (span.TotalHours < 24)
                return $"{(int)span.TotalHours} hours ago";
            if (span.TotalDays < 7)
                return $"{(int)span.TotalDays} days ago";
            if (span.TotalDays < 30)
                return $"{(int)(span.TotalDays / 7)} weeks ago";
            
            return dateTime.ToString("MMM dd, yyyy");
        }

        /// <summary>
        /// Loads the selected history entry into the query editor.
        /// </summary>
        private void lvHistory_DoubleClick(object? sender, EventArgs e)
        {
            if (lvHistory.SelectedItems.Count == 0)
                return;

            var selectedItem = lvHistory.SelectedItems[0];
            if (selectedItem.Tag is not QueryHistoryEntry entry)
                return;

            // Check if editor has unsaved changes (basic check - if text differs from empty/sample)
            if (!string.IsNullOrWhiteSpace(richTextODBCSQLQuery.Text) &&
                richTextODBCSQLQuery.Text != "SELECT 1 AS One;")
            {
                var result = MessageBox.Show(
                    "Current query will be replaced. Continue?",
                    "Confirm Load",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            // Load query and connection string
            richTextODBCSQLQuery.Text = entry.QueryText;
            txtConnectionString.Text = entry.ConnectionString;

            AppendLog("INFO", $"Loaded query from history: {entry.ExecutedAt:yyyy-MM-dd HH:mm:ss}");
        }

        /// <summary>
        /// Loads the selected favorite into the query editor.
        /// </summary>
        private void lvFavorites_DoubleClick(object? sender, EventArgs e)
        {
            if (lvFavorites.SelectedItems.Count == 0)
                return;

            var selectedItem = lvFavorites.SelectedItems[0];
            if (selectedItem.Tag is not FavoriteQuery favorite)
                return;

            // Check if editor has unsaved changes
            if (!string.IsNullOrWhiteSpace(richTextODBCSQLQuery.Text) &&
                richTextODBCSQLQuery.Text != "SELECT 1 AS One;")
            {
                var result = MessageBox.Show(
                    "Current query will be replaced. Continue?",
                    "Confirm Load",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question);

                if (result != DialogResult.Yes)
                    return;
            }

            // Load query
            richTextODBCSQLQuery.Text = favorite.QueryText;

            // Load connection string if available
            if (!string.IsNullOrWhiteSpace(favorite.ConnectionString))
            {
                txtConnectionString.Text = favorite.ConnectionString;
            }

            // Update LastUsedAt timestamp
            favorite.LastUsedAt = DateTime.Now;
            FavoritesManager.Instance.UpdateFavorite(favorite);

            // Refresh favorites list to update "Last Used" column
            PopulateFavoritesList();

            AppendLog("INFO", $"Loaded favorite: {favorite.Name}");
        }

        /// <summary>
        /// Creates the context menu for the history ListView.
        /// </summary>
        private void CreateHistoryContextMenu()
        {
            var contextMenu = new ContextMenuStrip();

            var loadItem = new ToolStripMenuItem("Load to Editor");
            loadItem.Click += (s, e) => lvHistory_DoubleClick(s, e);
            contextMenu.Items.Add(loadItem);

            var addToFavoritesItem = new ToolStripMenuItem("Add to Favorites...");
            addToFavoritesItem.Click += HistoryAddToFavorites_Click;
            contextMenu.Items.Add(addToFavoritesItem);

            contextMenu.Items.Add(new ToolStripSeparator());

            var copyQueryItem = new ToolStripMenuItem("Copy Query Text");
            copyQueryItem.Click += HistoryCopyQuery_Click;
            contextMenu.Items.Add(copyQueryItem);

            contextMenu.Items.Add(new ToolStripSeparator());

            var deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += HistoryDelete_Click;
            contextMenu.Items.Add(deleteItem);

            lvHistory.ContextMenuStrip = contextMenu;
        }

        /// <summary>
        /// Creates the context menu for the favorites ListView.
        /// </summary>
        private void CreateFavoritesContextMenu()
        {
            var contextMenu = new ContextMenuStrip();

            var loadItem = new ToolStripMenuItem("Load to Editor");
            loadItem.Click += (s, e) => lvFavorites_DoubleClick(s, e);
            contextMenu.Items.Add(loadItem);

            contextMenu.Items.Add(new ToolStripSeparator());

            var renameItem = new ToolStripMenuItem("Rename...");
            renameItem.Click += FavoritesRename_Click;
            contextMenu.Items.Add(renameItem);

            var copyQueryItem = new ToolStripMenuItem("Copy Query Text");
            copyQueryItem.Click += FavoritesCopyQuery_Click;
            contextMenu.Items.Add(copyQueryItem);

            var exportItem = new ToolStripMenuItem("Export as SQL...");
            exportItem.Click += FavoritesExport_Click;
            contextMenu.Items.Add(exportItem);

            contextMenu.Items.Add(new ToolStripSeparator());

            var deleteItem = new ToolStripMenuItem("Delete");
            deleteItem.Click += FavoritesDelete_Click;
            contextMenu.Items.Add(deleteItem);

            lvFavorites.ContextMenuStrip = contextMenu;
        }

        /// <summary>
        /// Creates filter controls for the history tab.
        /// </summary>
        private void CreateHistoryFilterPanel()
        {
            // Create filter panel
            var filterPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 35,
                Padding = new Padding(5)
            };

            // Date filter ComboBox
            var cmbDateFilter = new ComboBox
            {
                Left = 5,
                Top = 7,
                Width = 100,
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbDateFilter.Items.AddRange(new object[] { "All", "Today", "Last 7 Days", "Last 30 Days" });
            cmbDateFilter.SelectedIndex = 0;
            cmbDateFilter.SelectedIndexChanged += (s, e) => FilterHistoryList();
            cmbDateFilter.Tag = "DateFilter";

            // Status filter CheckBoxes
            var chkSuccess = new CheckBox
            {
                Text = "Success",
                Left = 115,
                Top = 9,
                Width = 75,
                Checked = true
            };
            chkSuccess.CheckedChanged += (s, e) => FilterHistoryList();
            chkSuccess.Tag = "StatusSuccess";

            var chkError = new CheckBox
            {
                Text = "Error",
                Left = 195,
                Top = 9,
                Width = 60,
                Checked = true
            };
            chkError.CheckedChanged += (s, e) => FilterHistoryList();
            chkError.Tag = "StatusError";

            var chkCancelled = new CheckBox
            {
                Text = "Cancelled",
                Left = 260,
                Top = 9,
                Width = 80,
                Checked = true
            };
            chkCancelled.CheckedChanged += (s, e) => FilterHistoryList();
            chkCancelled.Tag = "StatusCancelled";

            // Search TextBox
            var txtSearch = new TextBox
            {
                Left = 345,
                Top = 7,
                Width = 150,
                PlaceholderText = "Search queries..."
            };
            txtSearch.TextChanged += (s, e) => FilterHistoryList();
            txtSearch.Tag = "SearchText";

            // Clear filter button
            var btnClearFilter = new Button
            {
                Text = "Clear",
                Left = 500,
                Top = 5,
                Width = 50,
                Height = 23
            };
            btnClearFilter.Click += (s, e) =>
            {
                cmbDateFilter.SelectedIndex = 0;
                chkSuccess.Checked = true;
                chkError.Checked = true;
                chkCancelled.Checked = true;
                txtSearch.Clear();
            };

            filterPanel.Controls.AddRange(new Control[] 
            { 
                cmbDateFilter, chkSuccess, chkError, chkCancelled, txtSearch, btnClearFilter 
            });

            // Add to history tab at top
            tabPageHistory.Controls.Add(filterPanel);
            filterPanel.BringToFront();
        }

        /// <summary>
        /// Creates search controls for the favorites tab.
        /// </summary>
        private void CreateFavoritesSearchPanel()
        {
            // Create search panel
            var searchPanel = new Panel
            {
                Dock = DockStyle.Top,
                Height = 35,
                Padding = new Padding(5)
            };

            // Search TextBox
            var txtSearch = new TextBox
            {
                Left = 5,
                Top = 7,
                Width = 200,
                PlaceholderText = "Search favorites..."
            };
            txtSearch.TextChanged += (s, e) => FilterFavoritesList();
            txtSearch.Tag = "FavSearchText";

            // Tag filter label
            var lblTags = new Label
            {
                Text = "Tags:",
                Left = 215,
                Top = 10,
                Width = 35
            };

            // Tag filter TextBox
            var txtTagFilter = new TextBox
            {
                Left = 255,
                Top = 7,
                Width = 150,
                PlaceholderText = "Filter by tags..."
            };
            txtTagFilter.TextChanged += (s, e) => FilterFavoritesList();
            txtTagFilter.Tag = "TagFilter";

            // Clear filter button
            var btnClearFilter = new Button
            {
                Text = "Clear",
                Left = 410,
                Top = 5,
                Width = 50,
                Height = 23
            };
            btnClearFilter.Click += (s, e) =>
            {
                txtSearch.Clear();
                txtTagFilter.Clear();
            };

            searchPanel.Controls.AddRange(new Control[] 
            { 
                txtSearch, lblTags, txtTagFilter, btnClearFilter 
            });

            // Add to favorites tab at top
            tabPageFavorites.Controls.Add(searchPanel);
            searchPanel.BringToFront();
        }

        /// <summary>
        /// Filters the history list based on current filter settings.
        /// </summary>
        private void FilterHistoryList()
        {
            // Find filter controls
            var dateFilterCombo = FindControlByTag(tabPageHistory, "DateFilter") as ComboBox;
            var successCheck = FindControlByTag(tabPageHistory, "StatusSuccess") as CheckBox;
            var errorCheck = FindControlByTag(tabPageHistory, "StatusError") as CheckBox;
            var cancelledCheck = FindControlByTag(tabPageHistory, "StatusCancelled") as CheckBox;
            var searchText = FindControlByTag(tabPageHistory, "SearchText") as TextBox;

            if (dateFilterCombo == null || successCheck == null || errorCheck == null || 
                cancelledCheck == null || searchText == null)
            {
                PopulateHistoryList(); // Fallback to unfiltered
                return;
            }

            // Get all entries
            var entries = QueryHistoryManager.Instance.GetEntries().ToList();

            // Apply date filter
            DateTime? sinceDate = dateFilterCombo.SelectedItem?.ToString() switch
            {
                "Today" => DateTime.Today,
                "Last 7 Days" => DateTime.Now.AddDays(-7),
                "Last 30 Days" => DateTime.Now.AddDays(-30),
                _ => null
            };

            if (sinceDate.HasValue)
            {
                entries = entries.Where(e => e.ExecutedAt >= sinceDate.Value).ToList();
            }

            // Apply status filter
            var allowedStatuses = new List<QueryStatus>();
            if (successCheck.Checked) allowedStatuses.Add(QueryStatus.Success);
            if (errorCheck.Checked) allowedStatuses.Add(QueryStatus.Error);
            if (cancelledCheck.Checked) allowedStatuses.Add(QueryStatus.Cancelled);

            entries = entries.Where(e => allowedStatuses.Contains(e.Status)).ToList();

            // Apply text search
            var searchTerm = searchText.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                entries = entries.Where(e => 
                    e.QueryText.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    e.ConnectionString.Contains(searchTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            // Populate with filtered entries
            PopulateHistoryListFiltered(entries);
        }

        /// <summary>
        /// Filters the favorites list based on search criteria.
        /// </summary>
        private void FilterFavoritesList()
        {
            // Find filter controls
            var searchText = FindControlByTag(tabPageFavorites, "FavSearchText") as TextBox;
            var tagFilter = FindControlByTag(tabPageFavorites, "TagFilter") as TextBox;

            if (searchText == null || tagFilter == null)
            {
                PopulateFavoritesList(); // Fallback to unfiltered
                return;
            }

            // Get all favorites
            var favorites = FavoritesManager.Instance.GetFavorites().ToList();

            // Apply name search
            var searchTerm = searchText.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                favorites = favorites.Where(f => 
                    f.Name.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ||
                    (f.QueryText?.Contains(searchTerm, StringComparison.OrdinalIgnoreCase) ?? false)
                ).ToList();
            }

            // Apply tag filter
            var tagTerm = tagFilter.Text?.Trim();
            if (!string.IsNullOrWhiteSpace(tagTerm))
            {
                favorites = favorites.Where(f => 
                    !string.IsNullOrWhiteSpace(f.Tags) &&
                    f.Tags.Contains(tagTerm, StringComparison.OrdinalIgnoreCase)
                ).ToList();
            }

            // Populate with filtered favorites
            PopulateFavoritesListFiltered(favorites);
        }

        /// <summary>
        /// Helper to find a control by its Tag property.
        /// </summary>
        private Control? FindControlByTag(Control parent, string tag)
        {
            foreach (Control control in parent.Controls)
            {
                if (control.Tag?.ToString() == tag)
                    return control;

                var found = FindControlByTag(control, tag);
                if (found != null)
                    return found;
            }
            return null;
        }

        /// <summary>
        /// Populates history list with filtered entries.
        /// </summary>
        private void PopulateHistoryListFiltered(List<QueryHistoryEntry> entries)
        {
            lvHistory.Items.Clear();

            if (!entries.Any())
            {
                return;
            }

            foreach (var entry in entries.OrderByDescending(e => e.ExecutedAt))
            {
                // Truncate query text to 100 characters
                string queryPreview = entry.QueryText.Length > 100
                    ? entry.QueryText.Substring(0, 100) + "..."
                    : entry.QueryText;

                // Replace newlines with spaces for display
                queryPreview = queryPreview.Replace("\r\n", " ").Replace("\n", " ");

                var item = new ListViewItem(entry.ExecutedAt.ToString("yyyy-MM-dd HH:mm:ss"));
                item.SubItems.Add(queryPreview);
                item.SubItems.Add(entry.ConnectionString);
                item.SubItems.Add(entry.ExecutionTimeMs.ToString());
                item.SubItems.Add(entry.Status.ToString());

                // Set color based on status
                switch (entry.Status)
                {
                    case QueryStatus.Success:
                        item.ForeColor = Color.Green;
                        break;
                    case QueryStatus.Error:
                        item.ForeColor = Color.Red;
                        break;
                    case QueryStatus.Cancelled:
                        item.ForeColor = Color.Orange;
                        break;
                }

                item.Tag = entry;
                lvHistory.Items.Add(item);
            }
        }

        /// <summary>
        /// Populates favorites list with filtered entries.
        /// </summary>
        private void PopulateFavoritesListFiltered(List<FavoriteQuery> favorites)
        {
            lvFavorites.Items.Clear();

            if (!favorites.Any())
            {
                return;
            }

            foreach (var favorite in favorites)
            {
                var item = new ListViewItem(favorite.Name);
                
                // Truncate tags if more than 3
                string tagsDisplay = favorite.Tags ?? string.Empty;
                if (!string.IsNullOrWhiteSpace(tagsDisplay))
                {
                    var tags = tagsDisplay.Split(',').Select(t => t.Trim()).ToArray();
                    if (tags.Length > 3)
                    {
                        tagsDisplay = string.Join(", ", tags.Take(3)) + $" +{tags.Length - 3} more";
                    }
                }

                item.SubItems.Add(tagsDisplay);
                item.SubItems.Add(favorite.CreatedAt.ToString("yyyy-MM-dd HH:mm"));
                
                // Format last used date
                string lastUsed = favorite.LastUsedAt.HasValue
                    ? FormatRelativeTime(favorite.LastUsedAt.Value)
                    : "Never";
                item.SubItems.Add(lastUsed);

                item.Tag = favorite;
                lvFavorites.Items.Add(item);
            }
        }

        // History context menu handlers
        private void HistoryAddToFavorites_Click(object? sender, EventArgs e)
        {
            if (lvHistory.SelectedItems.Count == 0)
                return;

            var entry = lvHistory.SelectedItems[0].Tag as QueryHistoryEntry;
            if (entry == null)
                return;

            // Prompt for favorite name
            var name = PromptForInput("Add to Favorites", "Enter a name for this favorite:", 
                entry.QueryText.Length > 50 ? entry.QueryText.Substring(0, 50) : entry.QueryText);

            if (string.IsNullOrWhiteSpace(name))
                return;

            // Create favorite
            var favorite = new FavoriteQuery
            {
                Name = name,
                QueryText = entry.QueryText,
                ConnectionString = entry.ConnectionString,
                CreatedAt = DateTime.Now
            };

            FavoritesManager.Instance.AddFavorite(favorite);

            // Update history entry
            entry.IsFavorite = true;
            entry.FavoriteId = favorite.Id;

            // Refresh lists
            PopulateFavoritesList();

            AppendLog("INFO", $"Added to favorites: {name}");
            MessageBox.Show($"Query added to favorites as '{name}'", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void HistoryCopyQuery_Click(object? sender, EventArgs e)
        {
            if (lvHistory.SelectedItems.Count == 0)
                return;

            var entry = lvHistory.SelectedItems[0].Tag as QueryHistoryEntry;
            if (entry == null)
                return;

            Clipboard.SetText(entry.QueryText);
            AppendLog("INFO", "Query text copied to clipboard");
        }

        private void HistoryDelete_Click(object? sender, EventArgs e)
        {
            if (lvHistory.SelectedItems.Count == 0)
                return;

            var entry = lvHistory.SelectedItems[0].Tag as QueryHistoryEntry;
            if (entry == null)
                return;

            if (entry.IsFavorite)
            {
                MessageBox.Show(
                    "This entry is linked to a favorite. Remove from favorites first or delete will break the link.",
                    "Warning",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
            }

            var result = MessageBox.Show(
                "Delete this history entry?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                QueryHistoryManager.Instance.DeleteEntry(entry.Id);
                PopulateHistoryList();
                AppendLog("INFO", "History entry deleted");
            }
        }

        // Favorites context menu handlers
        private void FavoritesRename_Click(object? sender, EventArgs e)
        {
            if (lvFavorites.SelectedItems.Count == 0)
                return;

            var favorite = lvFavorites.SelectedItems[0].Tag as FavoriteQuery;
            if (favorite == null)
                return;

            var newName = PromptForInput("Rename Favorite", "Enter new name:", favorite.Name);

            if (string.IsNullOrWhiteSpace(newName))
            {
                MessageBox.Show("Name cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            favorite.Name = newName;
            FavoritesManager.Instance.UpdateFavorite(favorite);
            PopulateFavoritesList();

            AppendLog("INFO", $"Renamed favorite to: {newName}");
        }

        private void FavoritesCopyQuery_Click(object? sender, EventArgs e)
        {
            if (lvFavorites.SelectedItems.Count == 0)
                return;

            var favorite = lvFavorites.SelectedItems[0].Tag as FavoriteQuery;
            if (favorite == null)
                return;

            Clipboard.SetText(favorite.QueryText);
            AppendLog("INFO", "Query text copied to clipboard");
        }

        private void FavoritesExport_Click(object? sender, EventArgs e)
        {
            if (lvFavorites.SelectedItems.Count == 0)
                return;

            var favorite = lvFavorites.SelectedItems[0].Tag as FavoriteQuery;
            if (favorite == null)
                return;

            using var saveDialog = new SaveFileDialog
            {
                Filter = "SQL Files (*.sql)|*.sql|All Files (*.*)|*.*",
                FileName = favorite.Name + ".sql",
                Title = "Export Favorite as SQL"
            };

            if (saveDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    FavoritesManager.Instance.ExportToSqlFile(favorite.Id, saveDialog.FileName);
                    AppendLog("INFO", $"Exported favorite to: {saveDialog.FileName}");
                    MessageBox.Show("Favorite exported successfully!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    AppendLog("ERROR", $"Failed to export favorite: {ex.Message}");
                    MessageBox.Show($"Failed to export: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void FavoritesDelete_Click(object? sender, EventArgs e)
        {
            if (lvFavorites.SelectedItems.Count == 0)
                return;

            var favorite = lvFavorites.SelectedItems[0].Tag as FavoriteQuery;
            if (favorite == null)
                return;

            var result = MessageBox.Show(
                $"Delete favorite '{favorite.Name}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                FavoritesManager.Instance.DeleteFavorite(favorite.Id);
                PopulateFavoritesList();
                PopulateHistoryList(); // Refresh history to update linked entries
                AppendLog("INFO", $"Deleted favorite: {favorite.Name}");
            }
        }

        /// <summary>
        /// Simple input prompt dialog.
        /// </summary>
        private string PromptForInput(string title, string promptText, string defaultValue = "")
        {
            Form prompt = new Form
            {
                Width = 400,
                Height = 150,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                Text = title,
                StartPosition = FormStartPosition.CenterParent,
                MaximizeBox = false,
                MinimizeBox = false
            };

            Label textLabel = new Label { Left = 20, Top = 20, Width = 350, Text = promptText };
            TextBox textBox = new TextBox { Left = 20, Top = 45, Width = 350, Text = defaultValue };
            Button confirmButton = new Button { Text = "OK", Left = 220, Width = 75, Top = 75, DialogResult = DialogResult.OK };
            Button cancelButton = new Button { Text = "Cancel", Left = 300, Width = 75, Top = 75, DialogResult = DialogResult.Cancel };

            confirmButton.Click += (s, e) => { prompt.Close(); };
            cancelButton.Click += (s, e) => { prompt.Close(); };

            prompt.Controls.Add(textLabel);
            prompt.Controls.Add(textBox);
            prompt.Controls.Add(confirmButton);
            prompt.Controls.Add(cancelButton);
            prompt.AcceptButton = confirmButton;
            prompt.CancelButton = cancelButton;

            return prompt.ShowDialog() == DialogResult.OK ? textBox.Text : string.Empty;
        }

        /// <summary>
        /// Saves the current query in the editor as a favorite.
        /// </summary>
        private void BtnSaveFavorite_Click(object? sender, EventArgs e)
        {
            string currentQuery = richTextODBCSQLQuery?.Text?.Trim() ?? string.Empty;

            if (string.IsNullOrWhiteSpace(currentQuery))
            {
                MessageBox.Show("No query to save. Please enter a query first.", "Cannot Save", 
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // Prompt for favorite name
            var name = PromptForInput("Save as Favorite", "Enter a name for this favorite:", 
                currentQuery.Length > 50 ? currentQuery.Substring(0, 50) : currentQuery);

            if (string.IsNullOrWhiteSpace(name))
                return;

            // Optionally prompt for tags
            var tags = PromptForInput("Add Tags (Optional)", "Enter tags separated by commas:", "");

            // Create favorite
            var favorite = new FavoriteQuery
            {
                Name = name,
                QueryText = currentQuery,
                ConnectionString = txtConnectionString?.Text?.Trim(),
                Tags = string.IsNullOrWhiteSpace(tags) ? null : tags,
                CreatedAt = DateTime.Now
            };

            FavoritesManager.Instance.AddFavorite(favorite);
            PopulateFavoritesList();

            AppendLog("INFO", $"Saved as favorite: {name}");
            MessageBox.Show($"Query saved as favorite '{name}'", "Success", 
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        // Column sorting
        private int _historyColumnSort = 0;
        private SortOrder _historySortOrder = SortOrder.Descending;
        private int _favoritesColumnSort = 0;
        private SortOrder _favoritesSortOrder = SortOrder.Descending;

        private void LvHistory_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            // Toggle sort order if same column, otherwise default to ascending
            if (e.Column == _historyColumnSort)
            {
                _historySortOrder = _historySortOrder == SortOrder.Ascending 
                    ? SortOrder.Descending 
                    : SortOrder.Ascending;
            }
            else
            {
                _historyColumnSort = e.Column;
                _historySortOrder = SortOrder.Ascending;
            }

            lvHistory.ListViewItemSorter = new ListViewItemComparer(e.Column, _historySortOrder);
            lvHistory.Sort();
        }

        private void LvFavorites_ColumnClick(object? sender, ColumnClickEventArgs e)
        {
            // Toggle sort order if same column, otherwise default to ascending
            if (e.Column == _favoritesColumnSort)
            {
                _favoritesSortOrder = _favoritesSortOrder == SortOrder.Ascending 
                    ? SortOrder.Descending 
                    : SortOrder.Ascending;
            }
            else
            {
                _favoritesColumnSort = e.Column;
                _favoritesSortOrder = SortOrder.Ascending;
            }

            lvFavorites.ListViewItemSorter = new ListViewItemComparer(e.Column, _favoritesSortOrder);
            lvFavorites.Sort();
        }

        /// <summary>
        /// Comparer for sorting ListView items.
        /// </summary>
        private class ListViewItemComparer : System.Collections.IComparer
        {
            private readonly int _column;
            private readonly SortOrder _sortOrder;

            public ListViewItemComparer(int column, SortOrder sortOrder)
            {
                _column = column;
                _sortOrder = sortOrder;
            }

            public int Compare(object? x, object? y)
            {
                if (x is not ListViewItem itemX || y is not ListViewItem itemY)
                    return 0;

                string strX = _column < itemX.SubItems.Count ? itemX.SubItems[_column].Text : string.Empty;
                string strY = _column < itemY.SubItems.Count ? itemY.SubItems[_column].Text : string.Empty;

                int result;

                // Try numeric comparison first (for time columns)
                if (int.TryParse(strX, out int numX) && int.TryParse(strY, out int numY))
                {
                    result = numX.CompareTo(numY);
                }
                // Try date comparison
                else if (DateTime.TryParse(strX, out DateTime dateX) && DateTime.TryParse(strY, out DateTime dateY))
                {
                    result = dateX.CompareTo(dateY);
                }
                // Default string comparison
                else
                {
                    result = string.Compare(strX, strY, StringComparison.OrdinalIgnoreCase);
                }

                return _sortOrder == SortOrder.Descending ? -result : result;
            }
        }
    }
}
