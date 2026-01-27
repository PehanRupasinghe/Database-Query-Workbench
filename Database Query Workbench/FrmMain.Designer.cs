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
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            button1 = new Button();
            btnToggleTheme = new Button();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(12, 50);
            button1.Name = "button1";
            button1.Size = new Size(255, 63);
            button1.TabIndex = 0;
            button1.Text = "OPEN Odbc Query Runner";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // btnToggleTheme
            // 
            btnToggleTheme.Location = new Point(12, 12);
            btnToggleTheme.Name = "btnToggleTheme";
            btnToggleTheme.Size = new Size(255, 32);
            btnToggleTheme.TabIndex = 1;
            btnToggleTheme.Text = "Switch to Dark Mode";
            btnToggleTheme.UseVisualStyleBackColor = true;
            btnToggleTheme.Click += btnToggleTheme_Click;
            // 
            // FrmMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(289, 125);
            Controls.Add(btnToggleTheme);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "FrmMain";
            Text = "Database Query Workbench";
            Load += FrmMain_Load;
            ResumeLayout(false);
        }

        #endregion

        private Button button1;
        private Button btnToggleTheme;
    }
}
