namespace WinFormsComponentOrientedApp
{
    partial class FormMain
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
            mainMenu = new MenuStrip();
            DirectoriesToolStripMenuItem = new ToolStripMenuItem();
            ReportsToolStripMenuItem = new ToolStripMenuItem();
            tabControls = new TabControl();
            mainMenu.SuspendLayout();
            SuspendLayout();
            // 
            // mainMenu
            // 
            mainMenu.Items.AddRange(new ToolStripItem[] { DirectoriesToolStripMenuItem, ReportsToolStripMenuItem });
            mainMenu.Location = new Point(0, 0);
            mainMenu.Name = "mainMenu";
            mainMenu.Size = new Size(800, 24);
            mainMenu.TabIndex = 0;
            mainMenu.Text = "menuStrip1";
            // 
            // DirectoriesToolStripMenuItem
            // 
            DirectoriesToolStripMenuItem.Name = "DirectoriesToolStripMenuItem";
            DirectoriesToolStripMenuItem.Size = new Size(94, 20);
            DirectoriesToolStripMenuItem.Text = "Справочники";
            // 
            // ReportsToolStripMenuItem
            // 
            ReportsToolStripMenuItem.Name = "ReportsToolStripMenuItem";
            ReportsToolStripMenuItem.Size = new Size(60, 20);
            ReportsToolStripMenuItem.Text = "Отчеты";
            // 
            // tabControls
            // 
            tabControls.Dock = DockStyle.Fill;
            tabControls.Location = new Point(0, 24);
            tabControls.Name = "tabControls";
            tabControls.SelectedIndex = 0;
            tabControls.Size = new Size(800, 426);
            tabControls.TabIndex = 1;
            tabControls.DoubleClick += tabControls_DoubleClick;
            // 
            // FormMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(tabControls);
            Controls.Add(mainMenu);
            MainMenuStrip = mainMenu;
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Магазин";
            mainMenu.ResumeLayout(false);
            mainMenu.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip mainMenu;
        private ToolStripMenuItem DirectoriesToolStripMenuItem;
        private ToolStripMenuItem ReportsToolStripMenuItem;
        private TabControl tabControls;
    }
}
