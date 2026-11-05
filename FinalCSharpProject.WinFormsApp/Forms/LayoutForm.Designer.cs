namespace FinalCSharpProject.WinFormsApp.Forms
{
    partial class LayoutForm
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
            menuStrip1 = new MenuStrip();
            دانشجویانToolStripMenuItem = new ToolStripMenuItem();
            ثبتنامدانشجوToolStripMenuItem = new ToolStripMenuItem();
            لیستدانشجویانToolStripMenuItem = new ToolStripMenuItem();
            ترمهاToolStripMenuItem = new ToolStripMenuItem();
            ثبتترمToolStripMenuItem = new ToolStripMenuItem();
            لیستترمToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { دانشجویانToolStripMenuItem, ترمهاToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // دانشجویانToolStripMenuItem
            // 
            دانشجویانToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ثبتنامدانشجوToolStripMenuItem, لیستدانشجویانToolStripMenuItem });
            دانشجویانToolStripMenuItem.Name = "دانشجویانToolStripMenuItem";
            دانشجویانToolStripMenuItem.Size = new Size(90, 24);
            دانشجویانToolStripMenuItem.Text = "دانشجویان";
            دانشجویانToolStripMenuItem.Click += دانشجویانToolStripMenuItem_Click;
            // 
            // ثبتنامدانشجوToolStripMenuItem
            // 
            ثبتنامدانشجوToolStripMenuItem.Name = "ثبتنامدانشجوToolStripMenuItem";
            ثبتنامدانشجوToolStripMenuItem.Size = new Size(200, 26);
            ثبتنامدانشجوToolStripMenuItem.Text = "ثبت نام دانشجو";
            ثبتنامدانشجوToolStripMenuItem.Click += ثبتنامدانشجوToolStripMenuItem_Click;
            // 
            // لیستدانشجویانToolStripMenuItem
            // 
            لیستدانشجویانToolStripMenuItem.Name = "لیستدانشجویانToolStripMenuItem";
            لیستدانشجویانToolStripMenuItem.Size = new Size(200, 26);
            لیستدانشجویانToolStripMenuItem.Text = "لیست دانشجویان";
            لیستدانشجویانToolStripMenuItem.Click += لیستدانشجویانToolStripMenuItem_Click;
            // 
            // ترمهاToolStripMenuItem
            // 
            ترمهاToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ثبتترمToolStripMenuItem, لیستترمToolStripMenuItem });
            ترمهاToolStripMenuItem.Name = "ترمهاToolStripMenuItem";
            ترمهاToolStripMenuItem.Size = new Size(60, 24);
            ترمهاToolStripMenuItem.Text = "ترم ها";
            // 
            // ثبتترمToolStripMenuItem
            // 
            ثبتترمToolStripMenuItem.Name = "ثبتترمToolStripMenuItem";
            ثبتترمToolStripMenuItem.Size = new Size(224, 26);
            ثبتترمToolStripMenuItem.Text = "ثبت ترم";
            ثبتترمToolStripMenuItem.Click += ثبتترمToolStripMenuItem_Click;
            // 
            // لیستترمToolStripMenuItem
            // 
            لیستترمToolStripMenuItem.Name = "لیستترمToolStripMenuItem";
            لیستترمToolStripMenuItem.Size = new Size(224, 26);
            لیستترمToolStripMenuItem.Text = "لیست ترم";
            لیستترمToolStripMenuItem.Click += لیستترمToolStripMenuItem_Click;
            // 
            // LayoutForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "LayoutForm";
            Text = "LayoutForm";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem دانشجویانToolStripMenuItem;
        private ToolStripMenuItem ثبتنامدانشجوToolStripMenuItem;
        private ToolStripMenuItem لیستدانشجویانToolStripMenuItem;
        private ToolStripMenuItem ترمهاToolStripMenuItem;
        private ToolStripMenuItem ثبتترمToolStripMenuItem;
        private ToolStripMenuItem لیستترمToolStripMenuItem;
    }
}