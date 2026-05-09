namespace Proiect_IP
{
    partial class Form1
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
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
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.splitContainerEcranPrincipal = new System.Windows.Forms.SplitContainer();
            this.labelBunVenit = new System.Windows.Forms.Label();
            this.listBoxFavorite = new System.Windows.Forms.ListBox();
            this.labelFavorite = new System.Windows.Forms.Label();
            this.buttonExit = new System.Windows.Forms.Button();
            this.buttonDespre = new System.Windows.Forms.Button();
            this.listBoxMeciuri = new System.Windows.Forms.ListBox();
            this.labelMeciuri = new System.Windows.Forms.Label();
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.fotbalToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.baschetToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.formula1ToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerEcranPrincipal)).BeginInit();
            this.splitContainerEcranPrincipal.Panel1.SuspendLayout();
            this.splitContainerEcranPrincipal.Panel2.SuspendLayout();
            this.splitContainerEcranPrincipal.SuspendLayout();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // splitContainerEcranPrincipal
            // 
            this.splitContainerEcranPrincipal.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainerEcranPrincipal.Location = new System.Drawing.Point(0, 0);
            this.splitContainerEcranPrincipal.Name = "splitContainerEcranPrincipal";
            this.splitContainerEcranPrincipal.Orientation = System.Windows.Forms.Orientation.Horizontal;
            // 
            // splitContainerEcranPrincipal.Panel1
            // 
            this.splitContainerEcranPrincipal.Panel1.Controls.Add(this.labelBunVenit);
            this.splitContainerEcranPrincipal.Panel1.Controls.Add(this.listBoxFavorite);
            this.splitContainerEcranPrincipal.Panel1.Controls.Add(this.labelFavorite);
            this.splitContainerEcranPrincipal.Panel1.Controls.Add(this.menuStrip1);
            // 
            // splitContainerEcranPrincipal.Panel2
            // 
            this.splitContainerEcranPrincipal.Panel2.Controls.Add(this.buttonExit);
            this.splitContainerEcranPrincipal.Panel2.Controls.Add(this.buttonDespre);
            this.splitContainerEcranPrincipal.Panel2.Controls.Add(this.listBoxMeciuri);
            this.splitContainerEcranPrincipal.Panel2.Controls.Add(this.labelMeciuri);
            this.splitContainerEcranPrincipal.Size = new System.Drawing.Size(800, 450);
            this.splitContainerEcranPrincipal.SplitterDistance = 152;
            this.splitContainerEcranPrincipal.TabIndex = 0;
            // 
            // labelBunVenit
            // 
            this.labelBunVenit.AutoSize = true;
            this.labelBunVenit.Location = new System.Drawing.Point(286, 28);
            this.labelBunVenit.Name = "labelBunVenit";
            this.labelBunVenit.Size = new System.Drawing.Size(218, 16);
            this.labelBunVenit.TabIndex = 5;
            this.labelBunVenit.Text = "Bine ati venit pe platforma de fotbal!";
            // 
            // listBoxFavorite
            // 
            this.listBoxFavorite.FormattingEnabled = true;
            this.listBoxFavorite.ItemHeight = 16;
            this.listBoxFavorite.Location = new System.Drawing.Point(12, 63);
            this.listBoxFavorite.Name = "listBoxFavorite";
            this.listBoxFavorite.Size = new System.Drawing.Size(650, 68);
            this.listBoxFavorite.TabIndex = 4;
            // 
            // labelFavorite
            // 
            this.labelFavorite.AutoSize = true;
            this.labelFavorite.Location = new System.Drawing.Point(9, 32);
            this.labelFavorite.Name = "labelFavorite";
            this.labelFavorite.Size = new System.Drawing.Size(59, 16);
            this.labelFavorite.TabIndex = 0;
            this.labelFavorite.Text = "Favorite:";
            // 
            // buttonExit
            // 
            this.buttonExit.Location = new System.Drawing.Point(702, 245);
            this.buttonExit.Name = "buttonExit";
            this.buttonExit.Size = new System.Drawing.Size(75, 23);
            this.buttonExit.TabIndex = 5;
            this.buttonExit.Text = "Exit";
            this.buttonExit.UseVisualStyleBackColor = true;
            // 
            // buttonDespre
            // 
            this.buttonDespre.Location = new System.Drawing.Point(702, 207);
            this.buttonDespre.Name = "buttonDespre";
            this.buttonDespre.Size = new System.Drawing.Size(75, 23);
            this.buttonDespre.TabIndex = 4;
            this.buttonDespre.Text = "Despre";
            this.buttonDespre.UseVisualStyleBackColor = true;
            // 
            // listBoxMeciuri
            // 
            this.listBoxMeciuri.FormattingEnabled = true;
            this.listBoxMeciuri.ItemHeight = 16;
            this.listBoxMeciuri.Location = new System.Drawing.Point(12, 52);
            this.listBoxMeciuri.Name = "listBoxMeciuri";
            this.listBoxMeciuri.Size = new System.Drawing.Size(650, 228);
            this.listBoxMeciuri.TabIndex = 3;
            this.listBoxMeciuri.SelectedIndexChanged += new System.EventHandler(this.listBox1_SelectedIndexChanged);
            // 
            // labelMeciuri
            // 
            this.labelMeciuri.AutoSize = true;
            this.labelMeciuri.Location = new System.Drawing.Point(9, 16);
            this.labelMeciuri.Name = "labelMeciuri";
            this.labelMeciuri.Size = new System.Drawing.Size(103, 16);
            this.labelMeciuri.TabIndex = 1;
            this.labelMeciuri.Text = "Toate meciurile:";
            // 
            // menuStrip1
            // 
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.fotbalToolStripMenuItem,
            this.baschetToolStripMenuItem,
            this.formula1ToolStripMenuItem});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(800, 28);
            this.menuStrip1.TabIndex = 6;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // fotbalToolStripMenuItem
            // 
            this.fotbalToolStripMenuItem.Name = "fotbalToolStripMenuItem";
            this.fotbalToolStripMenuItem.Size = new System.Drawing.Size(65, 24);
            this.fotbalToolStripMenuItem.Text = "Fotbal";
            // 
            // baschetToolStripMenuItem
            // 
            this.baschetToolStripMenuItem.Name = "baschetToolStripMenuItem";
            this.baschetToolStripMenuItem.Size = new System.Drawing.Size(74, 24);
            this.baschetToolStripMenuItem.Text = "Baschet";
            // 
            // formula1ToolStripMenuItem
            // 
            this.formula1ToolStripMenuItem.Name = "formula1ToolStripMenuItem";
            this.formula1ToolStripMenuItem.Size = new System.Drawing.Size(89, 24);
            this.formula1ToolStripMenuItem.Text = "Formula 1";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.splitContainerEcranPrincipal);
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "Form1";
            this.Text = "Form1";
            this.splitContainerEcranPrincipal.Panel1.ResumeLayout(false);
            this.splitContainerEcranPrincipal.Panel1.PerformLayout();
            this.splitContainerEcranPrincipal.Panel2.ResumeLayout(false);
            this.splitContainerEcranPrincipal.Panel2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainerEcranPrincipal)).EndInit();
            this.splitContainerEcranPrincipal.ResumeLayout(false);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainerEcranPrincipal;
        private System.Windows.Forms.Label labelFavorite;
        private System.Windows.Forms.Label labelMeciuri;
        private System.Windows.Forms.ListBox listBoxMeciuri;
        private System.Windows.Forms.ListBox listBoxFavorite;
        private System.Windows.Forms.Label labelBunVenit;
        private System.Windows.Forms.Button buttonExit;
        private System.Windows.Forms.Button buttonDespre;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem fotbalToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem baschetToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem formula1ToolStripMenuItem;
    }
}

