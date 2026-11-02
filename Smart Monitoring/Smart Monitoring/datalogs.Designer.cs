namespace Smart_Monitoring
{
    partial class datalogs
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
            this.airSeparator1 = new ReaLTaiizor.Controls.AirSeparator();
            this.nightTextBox1 = new ReaLTaiizor.Controls.NightTextBox();
            this.nightTextBox3 = new ReaLTaiizor.Controls.NightTextBox();
            this.startdate = new ReaLTaiizor.Controls.PoisonDateTime();
            this.enddate = new ReaLTaiizor.Controls.PoisonDateTime();
            this.panel1 = new ReaLTaiizor.Controls.Panel();
            this.nightTextBox2 = new ReaLTaiizor.Controls.NightTextBox();
            this.panel2 = new ReaLTaiizor.Controls.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // airSeparator1
            // 
            this.airSeparator1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.airSeparator1.BackColor = System.Drawing.Color.Black;
            this.airSeparator1.Colors = new ReaLTaiizor.Util.BloomAir[0];
            this.airSeparator1.Customization = "";
            this.airSeparator1.Font = new System.Drawing.Font("Verdana", 8F);
            this.airSeparator1.Image = null;
            this.airSeparator1.Location = new System.Drawing.Point(14, 59);
            this.airSeparator1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.airSeparator1.Name = "airSeparator1";
            this.airSeparator1.NoRounding = false;
            this.airSeparator1.Size = new System.Drawing.Size(1263, 1);
            this.airSeparator1.TabIndex = 0;
            this.airSeparator1.Text = "airSeparator1";
            this.airSeparator1.Transparent = false;
            // 
            // nightTextBox1
            // 
            this.nightTextBox1.ActiveBorderColor = System.Drawing.SystemColors.Control;
            this.nightTextBox1.BackColor = System.Drawing.SystemColors.Control;
            this.nightTextBox1.BaseBackColor = System.Drawing.SystemColors.Control;
            this.nightTextBox1.ColorBordersOnEnter = true;
            this.nightTextBox1.DisableBorderColor = System.Drawing.SystemColors.Control;
            this.nightTextBox1.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nightTextBox1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nightTextBox1.Image = null;
            this.nightTextBox1.Location = new System.Drawing.Point(-3, 1);
            this.nightTextBox1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nightTextBox1.MaxLength = 32767;
            this.nightTextBox1.Multiline = false;
            this.nightTextBox1.Name = "nightTextBox1";
            this.nightTextBox1.ReadOnly = true;
            this.nightTextBox1.ShortcutsEnabled = true;
            this.nightTextBox1.ShowBottomBorder = true;
            this.nightTextBox1.ShowTopBorder = true;
            this.nightTextBox1.Size = new System.Drawing.Size(202, 64);
            this.nightTextBox1.TabIndex = 1;
            this.nightTextBox1.Text = "Data logs";
            this.nightTextBox1.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.nightTextBox1.UseSystemPasswordChar = false;
            this.nightTextBox1.Watermark = "";
            this.nightTextBox1.WatermarkColor = System.Drawing.Color.White;
            // 
            // nightTextBox3
            // 
            this.nightTextBox3.ActiveBorderColor = System.Drawing.SystemColors.Control;
            this.nightTextBox3.BackColor = System.Drawing.SystemColors.Control;
            this.nightTextBox3.BaseBackColor = System.Drawing.SystemColors.Control;
            this.nightTextBox3.ColorBordersOnEnter = true;
            this.nightTextBox3.DisableBorderColor = System.Drawing.SystemColors.Control;
            this.nightTextBox3.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nightTextBox3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nightTextBox3.Image = null;
            this.nightTextBox3.Location = new System.Drawing.Point(511, 21);
            this.nightTextBox3.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nightTextBox3.MaxLength = 32767;
            this.nightTextBox3.Multiline = false;
            this.nightTextBox3.Name = "nightTextBox3";
            this.nightTextBox3.ReadOnly = true;
            this.nightTextBox3.ShortcutsEnabled = true;
            this.nightTextBox3.ShowBottomBorder = true;
            this.nightTextBox3.ShowTopBorder = true;
            this.nightTextBox3.Size = new System.Drawing.Size(190, 64);
            this.nightTextBox3.TabIndex = 5;
            this.nightTextBox3.Text = "End date:";
            this.nightTextBox3.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.nightTextBox3.UseSystemPasswordChar = false;
            this.nightTextBox3.Watermark = "";
            this.nightTextBox3.WatermarkColor = System.Drawing.Color.White;
            // 
            // startdate
            // 
            this.startdate.CalendarFont = new System.Drawing.Font("Arial", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.startdate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.startdate.FontSize = ReaLTaiizor.Extension.Poison.PoisonDateTimeSize.Medium;
            this.startdate.Location = new System.Drawing.Point(204, 39);
            this.startdate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.startdate.MinimumSize = new System.Drawing.Size(0, 29);
            this.startdate.Name = "startdate";
            this.startdate.Size = new System.Drawing.Size(300, 30);
            this.startdate.TabIndex = 6;
            // 
            // enddate
            // 
            this.enddate.CalendarFont = new System.Drawing.Font("Arial", 10.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.enddate.CalendarTitleBackColor = System.Drawing.SystemColors.ActiveBorder;
            this.enddate.FontSize = ReaLTaiizor.Extension.Poison.PoisonDateTimeSize.Medium;
            this.enddate.Location = new System.Drawing.Point(685, 39);
            this.enddate.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.enddate.MinimumSize = new System.Drawing.Size(0, 29);
            this.enddate.Name = "enddate";
            this.enddate.Size = new System.Drawing.Size(300, 30);
            this.enddate.TabIndex = 7;
            // 
            // panel1
            // 
            this.panel1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel1.BackColor = System.Drawing.SystemColors.Control;
            this.panel1.Controls.Add(this.startdate);
            this.panel1.Controls.Add(this.nightTextBox2);
            this.panel1.Controls.Add(this.enddate);
            this.panel1.Controls.Add(this.nightTextBox3);
            this.panel1.EdgeColor = System.Drawing.SystemColors.Control;
            this.panel1.ForeColor = System.Drawing.SystemColors.Control;
            this.panel1.Location = new System.Drawing.Point(14, 73);
            this.panel1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel1.Name = "panel1";
            this.panel1.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panel1.Size = new System.Drawing.Size(1249, 95);
            this.panel1.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel1.TabIndex = 8;
            this.panel1.Text = "panel1";
            // 
            // nightTextBox2
            // 
            this.nightTextBox2.ActiveBorderColor = System.Drawing.SystemColors.Control;
            this.nightTextBox2.BackColor = System.Drawing.SystemColors.Control;
            this.nightTextBox2.BaseBackColor = System.Drawing.SystemColors.Control;
            this.nightTextBox2.ColorBordersOnEnter = true;
            this.nightTextBox2.DisableBorderColor = System.Drawing.SystemColors.Control;
            this.nightTextBox2.Font = new System.Drawing.Font("Arial", 13.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nightTextBox2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(64)))), ((int)(((byte)(64)))), ((int)(((byte)(64)))));
            this.nightTextBox2.Image = null;
            this.nightTextBox2.Location = new System.Drawing.Point(30, 21);
            this.nightTextBox2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.nightTextBox2.MaxLength = 32767;
            this.nightTextBox2.Multiline = false;
            this.nightTextBox2.Name = "nightTextBox2";
            this.nightTextBox2.ReadOnly = true;
            this.nightTextBox2.ShortcutsEnabled = true;
            this.nightTextBox2.ShowBottomBorder = true;
            this.nightTextBox2.ShowTopBorder = true;
            this.nightTextBox2.Size = new System.Drawing.Size(190, 64);
            this.nightTextBox2.TabIndex = 4;
            this.nightTextBox2.Text = "Start date:";
            this.nightTextBox2.TextAlignment = System.Windows.Forms.HorizontalAlignment.Left;
            this.nightTextBox2.UseSystemPasswordChar = false;
            this.nightTextBox2.Watermark = "";
            this.nightTextBox2.WatermarkColor = System.Drawing.Color.White;
            // 
            // panel2
            // 
            this.panel2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panel2.BackColor = System.Drawing.SystemColors.ScrollBar;
            this.panel2.EdgeColor = System.Drawing.Color.FromArgb(((int)(((byte)(32)))), ((int)(((byte)(41)))), ((int)(((byte)(50)))));
            this.panel2.Location = new System.Drawing.Point(14, 176);
            this.panel2.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panel2.Name = "panel2";
            this.panel2.Padding = new System.Windows.Forms.Padding(6, 6, 6, 6);
            this.panel2.Size = new System.Drawing.Size(1264, 703);
            this.panel2.SmoothingType = System.Drawing.Drawing2D.SmoothingMode.HighQuality;
            this.panel2.TabIndex = 9;
            this.panel2.Text = "panel2";
            // 
            // datalogs
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1290, 892);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.airSeparator1);
            this.Controls.Add(this.nightTextBox1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "datalogs";
            this.Text = "datalogs";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.datalogs_Load);
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private ReaLTaiizor.Controls.AirSeparator airSeparator1;
        private ReaLTaiizor.Controls.NightTextBox nightTextBox1;
        private ReaLTaiizor.Controls.NightTextBox nightTextBox3;
        private ReaLTaiizor.Controls.PoisonDateTime startdate;
        private ReaLTaiizor.Controls.PoisonDateTime enddate;
        private ReaLTaiizor.Controls.Panel panel1;
        private ReaLTaiizor.Controls.Panel panel2;
        private ReaLTaiizor.Controls.NightTextBox nightTextBox2;
    }
}