using DatabaseQueryWorkbench.Theming;

namespace DatabaseQueryWorkbench
{
    partial class FrmMain
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <summary>
        /// Releases resources used by the form and unsubscribes from theme change notifications.
        /// </summary>
        /// <param name="disposing">true to release managed resources and perform cleanup; false to release only unmanaged resources.</param>
        /// <remarks>
        /// When <paramref name="disposing"/> is true, this method unsubscribes the form from ThemeManager.ThemeChanged and disposes designer-managed components.
        /// </remarks>
        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                // Unsubscribe from theme changes
                ThemeManager.ThemeChanged -= OnThemeChanged;
                
                if (components != null)
                {
                    components.Dispose();
                }
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// <summary>
        /// Initializes and configures the FrmMain user interface: creates and arranges controls (button and menu strip), sets form properties (size, icon, border style, main menu), and wires control event handlers.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            button1 = new Button();
            menuStrip1 = new MenuStrip();
            viewToolStripMenuItem = new ToolStripMenuItem();
            toggleThemeToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 37);
            button1.Name = "button1";
            button1.Size = new Size(255, 63);
            button1.TabIndex = 0;
            button1.Text = "OPEN Odbc Query Runner";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { viewToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(289, 24);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // viewToolStripMenuItem
            // 
            viewToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { toggleThemeToolStripMenuItem });
            viewToolStripMenuItem.Name = "viewToolStripMenuItem";
            viewToolStripMenuItem.Size = new Size(44, 20);
            viewToolStripMenuItem.Text = "&View";
            // 
            // toggleThemeToolStripMenuItem
            // 
            toggleThemeToolStripMenuItem.Name = "toggleThemeToolStripMenuItem";
            toggleThemeToolStripMenuItem.ShortcutKeys = Keys.Control | Keys.T;
            toggleThemeToolStripMenuItem.Size = new Size(227, 22);
            toggleThemeToolStripMenuItem.Text = "Switch to &Dark Mode";
            toggleThemeToolStripMenuItem.Click += toggleThemeToolStripMenuItem_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(289, 112);
            Controls.Add(button1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip1;
            Name = "FrmMain";
            Text = "Database Query Workbench";
            Load += FrmMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem viewToolStripMenuItem;
        private ToolStripMenuItem toggleThemeToolStripMenuItem;
    }
}