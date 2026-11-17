namespace Smart_Monitoring
{
    partial class Main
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
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Main));
            this.panel1 = new ReaLTaiizor.Controls.Panel();
            this.foreverButton2 = new ReaLTaiizor.Controls.ForeverButton();
            this.btnRooms = new ReaLTaiizor.Controls.ForeverButton();
            this.log = new ReaLTaiizor.Controls.Panel();
            this.profile = new ReaLTaiizor.Controls.LabelEdit();
            this.caretaker = new ReaLTaiizor.Controls.LabelEdit();
            this.pic = new ReaLTaiizor.Controls.ParrotPictureBox();
            this.settigs = new ReaLTaiizor.Controls.ForeverButton();
            this.foreverButton1 = new ReaLTaiizor.Controls.ForeverButton();
            this.mainpanel = new System.Windows.Forms.Panel();
            this.logout = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.btnLogout = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1.SuspendLayout();
            this.log.SuspendLayout();
            this.logout.SuspendLayout();
            this.SuspendLayout();
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.Transparent;
            this.panel1.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("panel1.BackgroundImage")));
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Controls.Add(this.foreverButton2);
            this.panel1.Controls.Add(this.btnRooms);
            this.panel1.Controls.Add(this.log);
            this.panel1.Controls.Add(this.settigs);
            this.panel1.Controls.Add(this.foreverButton1);
            this.panel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.panel1.EdgeColor = System.Drawing.Color.SteelBlue;
            this.panel1.Location = new System.Drawing.Point(0, 0);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(6);
            this.panel1.Size = new System.Drawing.Size(1390, 95);
            this.panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel1.TabIndex = 1;
            this.panel1.Text = "panel1";
            this.panel1.Click += new System.EventHandler(this.panel1_Click);
            // 
            // foreverButton2
            // 
            this.foreverButton2.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.foreverButton2.BackColor = System.Drawing.Color.Transparent;
            this.foreverButton2.BaseColor = System.Drawing.Color.SteelBlue;
            this.foreverButton2.Cursor = System.Windows.Forms.Cursors.Hand;
            this.foreverButton2.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foreverButton2.Location = new System.Drawing.Point(970, 31);
            this.foreverButton2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.foreverButton2.Name = "foreverButton2";
            this.foreverButton2.Rounded = false;
            this.foreverButton2.Size = new System.Drawing.Size(199, 50);
            this.foreverButton2.TabIndex = 5;
            this.foreverButton2.Text = "Reports";
            this.foreverButton2.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.foreverButton2.Click += new System.EventHandler(this.foreverButton2_Click_1);
            // 
            // btnRooms
            // 
            this.btnRooms.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRooms.BackColor = System.Drawing.Color.Transparent;
            this.btnRooms.BaseColor = System.Drawing.Color.SteelBlue;
            this.btnRooms.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnRooms.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnRooms.Location = new System.Drawing.Point(772, 31);
            this.btnRooms.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Rounded = false;
            this.btnRooms.Size = new System.Drawing.Size(199, 50);
            this.btnRooms.TabIndex = 4;
            this.btnRooms.Text = "Rooms";
            this.btnRooms.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.btnRooms.Click += new System.EventHandler(this.btnRooms_Click);
            // 
            // log
            // 
            this.log.BackColor = System.Drawing.Color.SteelBlue;
            this.log.Controls.Add(this.profile);
            this.log.Controls.Add(this.caretaker);
            this.log.Controls.Add(this.pic);
            this.log.EdgeColor = System.Drawing.Color.SteelBlue;
            this.log.Location = new System.Drawing.Point(13, 12);
            this.log.Name = "log";
            this.log.Padding = new System.Windows.Forms.Padding(5);
            this.log.Size = new System.Drawing.Size(499, 76);
            this.log.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.log.TabIndex = 3;
            this.log.Text = "panel2";
            this.log.Click += new System.EventHandler(this.panel2_Click);
            this.log.MouseEnter += new System.EventHandler(this.panel2_MouseEnter);
            // 
            // profile
            // 
            this.profile.AutoSize = true;
            this.profile.BackColor = System.Drawing.Color.Transparent;
            this.profile.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.profile.ForeColor = System.Drawing.Color.Black;
            this.profile.Location = new System.Drawing.Point(105, 19);
            this.profile.Name = "profile";
            this.profile.Size = new System.Drawing.Size(139, 32);
            this.profile.TabIndex = 1;
            this.profile.Text = "Caretaker";
            this.profile.Click += new System.EventHandler(this.profile_Click);
            this.profile.MouseEnter += new System.EventHandler(this.labelEdit1_MouseEnter);
            // 
            // caretaker
            // 
            this.caretaker.AutoSize = true;
            this.caretaker.BackColor = System.Drawing.Color.Transparent;
            this.caretaker.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.caretaker.ForeColor = System.Drawing.Color.Black;
            this.caretaker.Location = new System.Drawing.Point(107, 51);
            this.caretaker.Name = "caretaker";
            this.caretaker.Size = new System.Drawing.Size(89, 22);
            this.caretaker.TabIndex = 0;
            this.caretaker.Text = "Caretaker";
            this.caretaker.Click += new System.EventHandler(this.caretaker_Click);
            this.caretaker.MouseEnter += new System.EventHandler(this.caretaker_MouseEnter);
            // 
            // pic
            // 
            this.pic.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("pic.BackgroundImage")));
            this.pic.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.pic.ColorLeft = System.Drawing.Color.DodgerBlue;
            this.pic.ColorRight = System.Drawing.Color.DodgerBlue;
            this.pic.CompositingQualityType = System.Drawing.Drawing2D.CompositingQuality.HighQuality;
            this.pic.Dock = System.Windows.Forms.DockStyle.Left;
            this.pic.FilterAlpha = 200;
            this.pic.FilterEnabled = true;
            this.pic.Image = null;
            this.pic.InterpolationType = System.Drawing.Drawing2D.InterpolationMode.HighQualityBilinear;
            this.pic.IsElipse = false;
            this.pic.IsParallax = false;
            this.pic.Location = new System.Drawing.Point(5, 5);
            this.pic.Name = "pic";
            this.pic.PixelOffsetType = System.Drawing.Drawing2D.PixelOffsetMode.HighQuality;
            this.pic.Size = new System.Drawing.Size(79, 66);
            this.pic.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            this.pic.TabIndex = 0;
            this.pic.Text = "parrotPictureBox1";
            this.pic.TextRenderingType = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;
            this.pic.MouseEnter += new System.EventHandler(this.parrotPictureBox1_MouseEnter);
            // 
            // settigs
            // 
            this.settigs.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.settigs.BackColor = System.Drawing.Color.Transparent;
            this.settigs.BaseColor = System.Drawing.Color.SteelBlue;
            this.settigs.Cursor = System.Windows.Forms.Cursors.Hand;
            this.settigs.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.settigs.Location = new System.Drawing.Point(1163, 35);
            this.settigs.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.settigs.Name = "settigs";
            this.settigs.Rounded = false;
            this.settigs.Size = new System.Drawing.Size(194, 50);
            this.settigs.TabIndex = 2;
            this.settigs.Text = "Setup";
            this.settigs.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.settigs.Click += new System.EventHandler(this.settigs_Click);
            // 
            // foreverButton1
            // 
            this.foreverButton1.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.foreverButton1.BackColor = System.Drawing.Color.Transparent;
            this.foreverButton1.BaseColor = System.Drawing.Color.SteelBlue;
            this.foreverButton1.Cursor = System.Windows.Forms.Cursors.Hand;
            this.foreverButton1.Font = new System.Drawing.Font("Arial", 12F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.foreverButton1.Location = new System.Drawing.Point(567, 31);
            this.foreverButton1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.foreverButton1.Name = "foreverButton1";
            this.foreverButton1.Rounded = false;
            this.foreverButton1.Size = new System.Drawing.Size(199, 50);
            this.foreverButton1.TabIndex = 0;
            this.foreverButton1.Text = "Dashboard";
            this.foreverButton1.TextColor = System.Drawing.Color.FromArgb(((int)(((byte)(243)))), ((int)(((byte)(243)))), ((int)(((byte)(243)))));
            this.foreverButton1.Click += new System.EventHandler(this.foreverButton1_Click);
            this.foreverButton1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.foreverButton1_MouseClick);
            // 
            // mainpanel
            // 
            this.mainpanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainpanel.Location = new System.Drawing.Point(0, 95);
            this.mainpanel.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.mainpanel.Name = "mainpanel";
            this.mainpanel.Size = new System.Drawing.Size(1390, 901);
            this.mainpanel.TabIndex = 2;
            this.mainpanel.Paint += new System.Windows.Forms.PaintEventHandler(this.mainpanel_Paint);
            // 
            // logout
            // 
            this.logout.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.logout.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.btnLogout});
            this.logout.Name = "menu";
            this.logout.Size = new System.Drawing.Size(165, 34);
            this.logout.Opening += new System.ComponentModel.CancelEventHandler(this.logout_Opening);
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Arial", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLogout.Image = ((System.Drawing.Image)(resources.GetObject("btnLogout.Image")));
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(164, 30);
            this.btnLogout.Text = "Log out";
            this.btnLogout.Click += new System.EventHandler(this.toolStripMenuItem1_Click);
            // 
            // Main
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1390, 996);
            this.Controls.Add(this.mainpanel);
            this.Controls.Add(this.panel1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "Main";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Smart System Monitoring";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Main_Load);
            this.panel1.ResumeLayout(false);
            this.log.ResumeLayout(false);
            this.log.PerformLayout();
            this.logout.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.Panel panel1;
        private ReaLTaiizor.Controls.ForeverButton foreverButton1;
        private ReaLTaiizor.Controls.ForeverButton settigs;
        private System.Windows.Forms.Panel mainpanel;
        private ReaLTaiizor.Controls.Panel log;
        private ReaLTaiizor.Controls.LabelEdit profile;
        private ReaLTaiizor.Controls.LabelEdit caretaker;
        private ReaLTaiizor.Controls.ParrotPictureBox pic;
        private System.Windows.Forms.ContextMenuStrip logout;
        private System.Windows.Forms.ToolStripMenuItem btnLogout;
        private ReaLTaiizor.Controls.ForeverButton btnRooms;
        private ReaLTaiizor.Controls.ForeverButton foreverButton2;
    }
}

