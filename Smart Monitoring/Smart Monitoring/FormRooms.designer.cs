// FormRooms.Designer.cs - the layout of the Rooms screen. Open FormRooms in the designer to move things around.
namespace Smart_Monitoring
{
    partial class FormRooms
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.cboRoom = new System.Windows.Forms.ComboBox();
            this.lblStatus = new Smart_Monitoring.Badge();
            this.btnSettings = new Smart_Monitoring.PillButton();
            this.btnEnd = new Smart_Monitoring.PillButton();
            this.pnlSensor = new System.Windows.Forms.Panel();
            this.lblSensor = new System.Windows.Forms.Label();
            this.btnSaveReading = new Smart_Monitoring.PillButton();
            this.lblNoCam = new System.Windows.Forms.Label();
            this.spacer1 = new System.Windows.Forms.Panel();
            this.cardCameras = new Smart_Monitoring.RoundedPanel();
            this.pnlCamHeader = new System.Windows.Forms.Panel();
            this.lblCamTitle = new System.Windows.Forms.Label();
            this.cboCols = new System.Windows.Forms.ComboBox();
            this.btnSnapAll = new Smart_Monitoring.PillButton();
            this.flowCams = new System.Windows.Forms.FlowLayoutPanel();
            this.spacer2 = new System.Windows.Forms.Panel();
            this.flowTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.spacer3 = new System.Windows.Forms.Panel();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabStart = new System.Windows.Forms.TabPage();
            this.lblStartTitle = new System.Windows.Forms.Label();
            this.pnlStartInputs = new System.Windows.Forms.Panel();
            this.capStart1 = new System.Windows.Forms.Label();
            this.txtStartBreed = new System.Windows.Forms.TextBox();
            this.capStart2 = new System.Windows.Forms.Label();
            this.txtStartSupplier = new System.Windows.Forms.TextBox();
            this.capStart3 = new System.Windows.Forms.Label();
            this.dtpStartArrival = new System.Windows.Forms.DateTimePicker();
            this.capStart4 = new System.Windows.Forms.Label();
            this.nudStartAge = new System.Windows.Forms.NumericUpDown();
            this.capStart5 = new System.Windows.Forms.Label();
            this.nudStartCount = new System.Windows.Forms.NumericUpDown();
            this.btnStart = new Smart_Monitoring.PillButton();
            this.tabOverview = new System.Windows.Forms.TabPage();
            this.flowCards = new System.Windows.Forms.FlowLayoutPanel();
            this.cardAge = new Smart_Monitoring.StatCard();
            this.cardAlive = new Smart_Monitoring.StatCard();
            this.cardMortality = new Smart_Monitoring.StatCard();
            this.cardFeed = new Smart_Monitoring.StatCard();
            this.cardTemp = new Smart_Monitoring.StatCard();
            this.cardHumidity = new Smart_Monitoring.StatCard();
            this.tabFeeding = new System.Windows.Forms.TabPage();
            this.gridFeeding = new System.Windows.Forms.DataGridView();
            this.pnlFeedInputs = new System.Windows.Forms.Panel();
            this.capFeed1 = new System.Windows.Forms.Label();
            this.dtpFeedDate = new System.Windows.Forms.DateTimePicker();
            this.capFeed2 = new System.Windows.Forms.Label();
            this.cboFeedType = new System.Windows.Forms.ComboBox();
            this.capFeed3 = new System.Windows.Forms.Label();
            this.nudFeedKg = new System.Windows.Forms.NumericUpDown();
            this.capFeed4 = new System.Windows.Forms.Label();
            this.cboWater = new System.Windows.Forms.ComboBox();
            this.capFeed5 = new System.Windows.Forms.Label();
            this.txtFeedRemarks = new System.Windows.Forms.TextBox();
            this.btnSaveFeeding = new Smart_Monitoring.PillButton();
            this.tabMonitoring = new System.Windows.Forms.TabPage();
            this.gridMonitoring = new System.Windows.Forms.DataGridView();
            this.pnlMonInputs = new System.Windows.Forms.Panel();
            this.capMon1 = new System.Windows.Forms.Label();
            this.dtpMonDate = new System.Windows.Forms.DateTimePicker();
            this.capMon2 = new System.Windows.Forms.Label();
            this.nudTemp = new System.Windows.Forms.NumericUpDown();
            this.capMon3 = new System.Windows.Forms.Label();
            this.nudHumidity = new System.Windows.Forms.NumericUpDown();
            this.capMon4 = new System.Windows.Forms.Label();
            this.nudWeight = new System.Windows.Forms.NumericUpDown();
            this.capMon5 = new System.Windows.Forms.Label();
            this.txtBehavior = new System.Windows.Forms.TextBox();
            this.btnSaveMonitoring = new Smart_Monitoring.PillButton();
            this.tabMortality = new System.Windows.Forms.TabPage();
            this.gridMortality = new System.Windows.Forms.DataGridView();
            this.pnlMortInputs = new System.Windows.Forms.Panel();
            this.capMort1 = new System.Windows.Forms.Label();
            this.dtpMortDate = new System.Windows.Forms.DateTimePicker();
            this.capMort2 = new System.Windows.Forms.Label();
            this.nudDead = new System.Windows.Forms.NumericUpDown();
            this.capMort3 = new System.Windows.Forms.Label();
            this.cboCause = new System.Windows.Forms.ComboBox();
            this.capMort4 = new System.Windows.Forms.Label();
            this.txtMortRemarks = new System.Windows.Forms.TextBox();
            this.btnSaveMortality = new Smart_Monitoring.PillButton();
            this.tabHealth = new System.Windows.Forms.TabPage();
            this.gridHealth = new System.Windows.Forms.DataGridView();
            this.pnlHealthInputs = new System.Windows.Forms.Panel();
            this.capHealth1 = new System.Windows.Forms.Label();
            this.dtpHealthDate = new System.Windows.Forms.DateTimePicker();
            this.capHealth2 = new System.Windows.Forms.Label();
            this.cboHealthType = new System.Windows.Forms.ComboBox();
            this.capHealth3 = new System.Windows.Forms.Label();
            this.txtHealthName = new System.Windows.Forms.TextBox();
            this.capHealth4 = new System.Windows.Forms.Label();
            this.txtDosage = new System.Windows.Forms.TextBox();
            this.capHealth5 = new System.Windows.Forms.Label();
            this.txtHealthRemarks = new System.Windows.Forms.TextBox();
            this.btnSaveHealth = new Smart_Monitoring.PillButton();
            this.tabSnapshots = new System.Windows.Forms.TabPage();
            this.gridSnaps = new System.Windows.Forms.DataGridView();
            this.tabSensors = new System.Windows.Forms.TabPage();
            this.gridSensors = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridFeeding)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFeedKg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMonitoring)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMortality)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDead)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHealth)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSnaps)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSensors)).BeginInit();
            this.pnlHeader.SuspendLayout();
            this.pnlSensor.SuspendLayout();
            this.cardCameras.SuspendLayout();
            this.pnlCamHeader.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabStart.SuspendLayout();
            this.pnlStartInputs.SuspendLayout();
            this.tabOverview.SuspendLayout();
            this.flowCards.SuspendLayout();
            this.tabFeeding.SuspendLayout();
            this.pnlFeedInputs.SuspendLayout();
            this.tabMonitoring.SuspendLayout();
            this.pnlMonInputs.SuspendLayout();
            this.tabMortality.SuspendLayout();
            this.pnlMortInputs.SuspendLayout();
            this.tabHealth.SuspendLayout();
            this.pnlHealthInputs.SuspendLayout();
            this.tabSnapshots.SuspendLayout();
            this.tabSensors.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.Controls.Add(this.cboRoom);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Controls.Add(this.btnSettings);
            this.pnlHeader.Controls.Add(this.btnEnd);
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Size = new System.Drawing.Size(1248, 56);
            this.pnlHeader.Name = "pnlHeader";
            // 
            // cboRoom
            // 
            this.cboRoom.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.cboRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboRoom.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboRoom.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.cboRoom.ItemHeight = 30;
            this.cboRoom.Location = new System.Drawing.Point(0, 8);
            this.cboRoom.Size = new System.Drawing.Size(300, 38);
            this.cboRoom.Name = "cboRoom";
            // 
            // lblStatus
            // 
            this.lblStatus.Location = new System.Drawing.Point(314, 12);
            this.lblStatus.Size = new System.Drawing.Size(112, 30);
            this.lblStatus.Text = "Monitoring";
            this.lblStatus.Name = "lblStatus";
            // 
            // btnSettings
            // 
            this.btnSettings.Location = new System.Drawing.Point(960, 8);
            this.btnSettings.Size = new System.Drawing.Size(110, 38);
            this.btnSettings.Text = "Settings";
            this.btnSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSettings.Name = "btnSettings";
            // 
            // btnEnd
            // 
            this.btnEnd.Location = new System.Drawing.Point(1080, 8);
            this.btnEnd.Size = new System.Drawing.Size(160, 38);
            this.btnEnd.Text = "End monitoring";
            this.btnEnd.Kind = Smart_Monitoring.PillKind.Danger;
            this.btnEnd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnd.Name = "btnEnd";
            // 
            // pnlSensor
            // 
            this.pnlSensor.Controls.Add(this.lblSensor);
            this.pnlSensor.Controls.Add(this.btnSaveReading);
            this.pnlSensor.Controls.Add(this.lblNoCam);
            this.pnlSensor.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.pnlSensor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSensor.Size = new System.Drawing.Size(1248, 38);
            this.pnlSensor.Name = "pnlSensor";
            // 
            // lblSensor
            // 
            this.lblSensor.AutoSize = true;
            this.lblSensor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSensor.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.lblSensor.Location = new System.Drawing.Point(0, 9);
            this.lblSensor.Text = "Sensors: no Arduino set up for this room (see Settings)";
            this.lblSensor.Name = "lblSensor";
            // 
            // btnSaveReading
            // 
            this.btnSaveReading.Location = new System.Drawing.Point(600, 3);
            this.btnSaveReading.Size = new System.Drawing.Size(160, 32);
            this.btnSaveReading.Text = "Save reading now";
            this.btnSaveReading.Name = "btnSaveReading";
            // 
            // lblNoCam
            // 
            this.lblNoCam.AutoSize = true;
            this.lblNoCam.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.lblNoCam.Location = new System.Drawing.Point(780, 9);
            this.lblNoCam.Text = "No camera set up for this room. Monitoring continues without it.";
            this.lblNoCam.Name = "lblNoCam";
            // 
            // spacer1
            // 
            this.spacer1.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.spacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacer1.Size = new System.Drawing.Size(10, 6);
            this.spacer1.Name = "spacer1";
            // 
            // cardCameras
            // 
            this.cardCameras.Controls.Add(this.flowCams);
            this.cardCameras.Controls.Add(this.pnlCamHeader);
            this.cardCameras.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.cardCameras.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardCameras.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.cardCameras.Size = new System.Drawing.Size(1248, 340);
            this.cardCameras.Name = "cardCameras";
            // 
            // pnlCamHeader
            // 
            this.pnlCamHeader.Controls.Add(this.lblCamTitle);
            this.pnlCamHeader.Controls.Add(this.cboCols);
            this.pnlCamHeader.Controls.Add(this.btnSnapAll);
            this.pnlCamHeader.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.pnlCamHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCamHeader.Size = new System.Drawing.Size(1216, 44);
            this.pnlCamHeader.Name = "pnlCamHeader";
            // 
            // lblCamTitle
            // 
            this.lblCamTitle.AutoSize = true;
            this.lblCamTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCamTitle.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.lblCamTitle.Location = new System.Drawing.Point(0, 9);
            this.lblCamTitle.Text = "Cameras in Room 1 (2)";
            this.lblCamTitle.Name = "lblCamTitle";
            // 
            // cboCols
            // 
            this.cboCols.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCols.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.cboCols.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCols.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCols.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.cboCols.Location = new System.Drawing.Point(918, 7);
            this.cboCols.Size = new System.Drawing.Size(140, 29);
            this.cboCols.Name = "cboCols";
            // 
            // btnSnapAll
            // 
            this.btnSnapAll.Location = new System.Drawing.Point(1068, 4);
            this.btnSnapAll.Size = new System.Drawing.Size(140, 36);
            this.btnSnapAll.Text = "Snapshot all";
            this.btnSnapAll.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSnapAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSnapAll.Name = "btnSnapAll";
            // 
            // flowCams
            // 
            this.flowCams.AutoScroll = true;
            this.flowCams.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.flowCams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCams.Name = "flowCams";
            // 
            // spacer2
            // 
            this.spacer2.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.spacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacer2.Size = new System.Drawing.Size(10, 12);
            this.spacer2.Name = "spacer2";
            // 
            // flowTabs
            // 
            this.flowTabs.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.flowTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowTabs.Size = new System.Drawing.Size(1248, 52);
            this.flowTabs.Name = "flowTabs";
            // 
            // spacer3
            // 
            this.spacer3.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.spacer3.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacer3.Size = new System.Drawing.Size(10, 6);
            this.spacer3.Name = "spacer3";
            // 
            // tabs
            // 
            this.tabs.Controls.Add(this.tabStart);
            this.tabs.Controls.Add(this.tabOverview);
            this.tabs.Controls.Add(this.tabFeeding);
            this.tabs.Controls.Add(this.tabMonitoring);
            this.tabs.Controls.Add(this.tabMortality);
            this.tabs.Controls.Add(this.tabHealth);
            this.tabs.Controls.Add(this.tabSnapshots);
            this.tabs.Controls.Add(this.tabSensors);
            this.tabs.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabs.SelectedIndex = 0;
            this.tabs.Name = "tabs";
            // 
            // tabStart
            // 
            this.tabStart.Controls.Add(this.pnlStartInputs);
            this.tabStart.Controls.Add(this.lblStartTitle);
            this.tabStart.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabStart.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabStart.Text = "Start";
            this.tabStart.UseVisualStyleBackColor = false;
            this.tabStart.Name = "tabStart";
            // 
            // lblStartTitle
            // 
            this.lblStartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStartTitle.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.lblStartTitle.Size = new System.Drawing.Size(100, 40);
            this.lblStartTitle.Text = "This room is empty. Enter the new chicks to start monitoring.";
            this.lblStartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStartTitle.Name = "lblStartTitle";
            // 
            // pnlStartInputs
            // 
            this.pnlStartInputs.Controls.Add(this.capStart1);
            this.pnlStartInputs.Controls.Add(this.txtStartBreed);
            this.pnlStartInputs.Controls.Add(this.capStart2);
            this.pnlStartInputs.Controls.Add(this.txtStartSupplier);
            this.pnlStartInputs.Controls.Add(this.capStart3);
            this.pnlStartInputs.Controls.Add(this.dtpStartArrival);
            this.pnlStartInputs.Controls.Add(this.capStart4);
            this.pnlStartInputs.Controls.Add(this.nudStartAge);
            this.pnlStartInputs.Controls.Add(this.capStart5);
            this.pnlStartInputs.Controls.Add(this.nudStartCount);
            this.pnlStartInputs.Controls.Add(this.btnStart);
            this.pnlStartInputs.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.pnlStartInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStartInputs.Size = new System.Drawing.Size(100, 80);
            this.pnlStartInputs.Name = "pnlStartInputs";
            // 
            // capStart1
            // 
            this.capStart1.AutoSize = true;
            this.capStart1.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capStart1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capStart1.Location = new System.Drawing.Point(0, 2);
            this.capStart1.Text = "Breed";
            this.capStart1.Name = "capStart1";
            // 
            // txtStartBreed
            // 
            this.txtStartBreed.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtStartBreed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStartBreed.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtStartBreed.Location = new System.Drawing.Point(0, 26);
            this.txtStartBreed.Size = new System.Drawing.Size(190, 29);
            this.txtStartBreed.Name = "txtStartBreed";
            // 
            // capStart2
            // 
            this.capStart2.AutoSize = true;
            this.capStart2.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capStart2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capStart2.Location = new System.Drawing.Point(208, 2);
            this.capStart2.Text = "Supplier";
            this.capStart2.Name = "capStart2";
            // 
            // txtStartSupplier
            // 
            this.txtStartSupplier.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtStartSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStartSupplier.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtStartSupplier.Location = new System.Drawing.Point(208, 26);
            this.txtStartSupplier.Size = new System.Drawing.Size(190, 29);
            this.txtStartSupplier.Name = "txtStartSupplier";
            // 
            // capStart3
            // 
            this.capStart3.AutoSize = true;
            this.capStart3.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capStart3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capStart3.Location = new System.Drawing.Point(416, 2);
            this.capStart3.Text = "Date arrived";
            this.capStart3.Name = "capStart3";
            // 
            // dtpStartArrival
            // 
            this.dtpStartArrival.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartArrival.Location = new System.Drawing.Point(416, 26);
            this.dtpStartArrival.Size = new System.Drawing.Size(150, 29);
            this.dtpStartArrival.Name = "dtpStartArrival";
            // 
            // capStart4
            // 
            this.capStart4.AutoSize = true;
            this.capStart4.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capStart4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capStart4.Location = new System.Drawing.Point(584, 2);
            this.capStart4.Text = "Age on arrival (days)";
            this.capStart4.Name = "capStart4";
            // 
            // nudStartAge
            // 
            this.nudStartAge.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.nudStartAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStartAge.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.nudStartAge.Location = new System.Drawing.Point(584, 26);
            this.nudStartAge.Size = new System.Drawing.Size(150, 29);
            this.nudStartAge.Name = "nudStartAge";
            // 
            // capStart5
            // 
            this.capStart5.AutoSize = true;
            this.capStart5.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capStart5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capStart5.Location = new System.Drawing.Point(752, 2);
            this.capStart5.Text = "Number of chicks";
            this.capStart5.Name = "capStart5";
            // 
            // nudStartCount
            // 
            this.nudStartCount.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.nudStartCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStartCount.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.nudStartCount.Location = new System.Drawing.Point(752, 26);
            this.nudStartCount.Size = new System.Drawing.Size(150, 29);
            this.nudStartCount.Name = "nudStartCount";
            // 
            // btnStart
            // 
            this.btnStart.Location = new System.Drawing.Point(920, 22);
            this.btnStart.Size = new System.Drawing.Size(180, 38);
            this.btnStart.Text = "Start monitoring";
            this.btnStart.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnStart.Name = "btnStart";
            // 
            // tabOverview
            // 
            this.tabOverview.Controls.Add(this.flowCards);
            this.tabOverview.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabOverview.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabOverview.Text = "Overview";
            this.tabOverview.UseVisualStyleBackColor = false;
            this.tabOverview.Name = "tabOverview";
            // 
            // flowCards
            // 
            this.flowCards.Controls.Add(this.cardAge);
            this.flowCards.Controls.Add(this.cardAlive);
            this.flowCards.Controls.Add(this.cardMortality);
            this.flowCards.Controls.Add(this.cardFeed);
            this.flowCards.Controls.Add(this.cardTemp);
            this.flowCards.Controls.Add(this.cardHumidity);
            this.flowCards.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowCards.Size = new System.Drawing.Size(100, 220);
            this.flowCards.Name = "flowCards";
            // 
            // cardAge
            // 
            this.cardAge.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.cardAge.Caption = "Current age";
            this.cardAge.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardAge.Size = new System.Drawing.Size(190, 92);
            this.cardAge.Value = "0 d";
            this.cardAge.Name = "cardAge";
            // 
            // cardAlive
            // 
            this.cardAlive.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.cardAlive.Caption = "Chicks alive";
            this.cardAlive.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardAlive.Size = new System.Drawing.Size(190, 92);
            this.cardAlive.Value = "0";
            this.cardAlive.Name = "cardAlive";
            // 
            // cardMortality
            // 
            this.cardMortality.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.cardMortality.Caption = "Total mortality";
            this.cardMortality.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardMortality.Size = new System.Drawing.Size(190, 92);
            this.cardMortality.Value = "0";
            this.cardMortality.Name = "cardMortality";
            // 
            // cardFeed
            // 
            this.cardFeed.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.cardFeed.Caption = "Feed given";
            this.cardFeed.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardFeed.Size = new System.Drawing.Size(190, 92);
            this.cardFeed.Value = "0 kg";
            this.cardFeed.Name = "cardFeed";
            // 
            // cardTemp
            // 
            this.cardTemp.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.cardTemp.Caption = "Temperature";
            this.cardTemp.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardTemp.Size = new System.Drawing.Size(190, 92);
            this.cardTemp.Value = "-";
            this.cardTemp.Name = "cardTemp";
            // 
            // cardHumidity
            // 
            this.cardHumidity.BackColor = System.Drawing.Color.FromArgb(38, 35, 32);
            this.cardHumidity.Caption = "Humidity";
            this.cardHumidity.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardHumidity.Size = new System.Drawing.Size(190, 92);
            this.cardHumidity.Value = "-";
            this.cardHumidity.Name = "cardHumidity";
            // 
            // tabFeeding
            // 
            this.tabFeeding.Controls.Add(this.gridFeeding);
            this.tabFeeding.Controls.Add(this.pnlFeedInputs);
            this.tabFeeding.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabFeeding.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabFeeding.Text = "Feeding";
            this.tabFeeding.UseVisualStyleBackColor = false;
            this.tabFeeding.Name = "tabFeeding";
            // 
            // gridFeeding
            // 
            this.gridFeeding.AllowUserToAddRows = false;
            this.gridFeeding.AllowUserToDeleteRows = false;
            this.gridFeeding.BackgroundColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.gridFeeding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridFeeding.ReadOnly = true;
            this.gridFeeding.RowHeadersVisible = false;
            this.gridFeeding.Name = "gridFeeding";
            // 
            // pnlFeedInputs
            // 
            this.pnlFeedInputs.Controls.Add(this.capFeed1);
            this.pnlFeedInputs.Controls.Add(this.dtpFeedDate);
            this.pnlFeedInputs.Controls.Add(this.capFeed2);
            this.pnlFeedInputs.Controls.Add(this.cboFeedType);
            this.pnlFeedInputs.Controls.Add(this.capFeed3);
            this.pnlFeedInputs.Controls.Add(this.nudFeedKg);
            this.pnlFeedInputs.Controls.Add(this.capFeed4);
            this.pnlFeedInputs.Controls.Add(this.cboWater);
            this.pnlFeedInputs.Controls.Add(this.capFeed5);
            this.pnlFeedInputs.Controls.Add(this.txtFeedRemarks);
            this.pnlFeedInputs.Controls.Add(this.btnSaveFeeding);
            this.pnlFeedInputs.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.pnlFeedInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFeedInputs.Size = new System.Drawing.Size(100, 74);
            this.pnlFeedInputs.Name = "pnlFeedInputs";
            // 
            // capFeed1
            // 
            this.capFeed1.AutoSize = true;
            this.capFeed1.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capFeed1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capFeed1.Location = new System.Drawing.Point(0, 2);
            this.capFeed1.Text = "Date / time";
            this.capFeed1.Name = "capFeed1";
            // 
            // dtpFeedDate
            // 
            this.dtpFeedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFeedDate.Location = new System.Drawing.Point(0, 26);
            this.dtpFeedDate.Size = new System.Drawing.Size(190, 29);
            this.dtpFeedDate.Name = "dtpFeedDate";
            // 
            // capFeed2
            // 
            this.capFeed2.AutoSize = true;
            this.capFeed2.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capFeed2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capFeed2.Location = new System.Drawing.Point(208, 2);
            this.capFeed2.Text = "Feed type";
            this.capFeed2.Name = "capFeed2";
            // 
            // cboFeedType
            // 
            this.cboFeedType.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.cboFeedType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFeedType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFeedType.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.cboFeedType.Location = new System.Drawing.Point(208, 26);
            this.cboFeedType.Size = new System.Drawing.Size(140, 29);
            this.cboFeedType.Name = "cboFeedType";
            // 
            // capFeed3
            // 
            this.capFeed3.AutoSize = true;
            this.capFeed3.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capFeed3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capFeed3.Location = new System.Drawing.Point(366, 2);
            this.capFeed3.Text = "Quantity (kg)";
            this.capFeed3.Name = "capFeed3";
            // 
            // nudFeedKg
            // 
            this.nudFeedKg.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.nudFeedKg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudFeedKg.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.nudFeedKg.Location = new System.Drawing.Point(366, 26);
            this.nudFeedKg.Size = new System.Drawing.Size(120, 29);
            this.nudFeedKg.Name = "nudFeedKg";
            // 
            // capFeed4
            // 
            this.capFeed4.AutoSize = true;
            this.capFeed4.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capFeed4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capFeed4.Location = new System.Drawing.Point(504, 2);
            this.capFeed4.Text = "Water refilled";
            this.capFeed4.Name = "capFeed4";
            // 
            // cboWater
            // 
            this.cboWater.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.cboWater.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWater.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboWater.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.cboWater.Location = new System.Drawing.Point(504, 26);
            this.cboWater.Size = new System.Drawing.Size(120, 29);
            this.cboWater.Name = "cboWater";
            // 
            // capFeed5
            // 
            this.capFeed5.AutoSize = true;
            this.capFeed5.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capFeed5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capFeed5.Location = new System.Drawing.Point(642, 2);
            this.capFeed5.Text = "Remarks";
            this.capFeed5.Name = "capFeed5";
            // 
            // txtFeedRemarks
            // 
            this.txtFeedRemarks.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtFeedRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFeedRemarks.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtFeedRemarks.Location = new System.Drawing.Point(642, 26);
            this.txtFeedRemarks.Size = new System.Drawing.Size(260, 29);
            this.txtFeedRemarks.Name = "txtFeedRemarks";
            // 
            // btnSaveFeeding
            // 
            this.btnSaveFeeding.Location = new System.Drawing.Point(920, 22);
            this.btnSaveFeeding.Size = new System.Drawing.Size(110, 38);
            this.btnSaveFeeding.Text = "Save";
            this.btnSaveFeeding.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveFeeding.Name = "btnSaveFeeding";
            // 
            // tabMonitoring
            // 
            this.tabMonitoring.Controls.Add(this.gridMonitoring);
            this.tabMonitoring.Controls.Add(this.pnlMonInputs);
            this.tabMonitoring.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabMonitoring.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabMonitoring.Text = "Daily monitoring";
            this.tabMonitoring.UseVisualStyleBackColor = false;
            this.tabMonitoring.Name = "tabMonitoring";
            // 
            // gridMonitoring
            // 
            this.gridMonitoring.AllowUserToAddRows = false;
            this.gridMonitoring.AllowUserToDeleteRows = false;
            this.gridMonitoring.BackgroundColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.gridMonitoring.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMonitoring.ReadOnly = true;
            this.gridMonitoring.RowHeadersVisible = false;
            this.gridMonitoring.Name = "gridMonitoring";
            // 
            // pnlMonInputs
            // 
            this.pnlMonInputs.Controls.Add(this.capMon1);
            this.pnlMonInputs.Controls.Add(this.dtpMonDate);
            this.pnlMonInputs.Controls.Add(this.capMon2);
            this.pnlMonInputs.Controls.Add(this.nudTemp);
            this.pnlMonInputs.Controls.Add(this.capMon3);
            this.pnlMonInputs.Controls.Add(this.nudHumidity);
            this.pnlMonInputs.Controls.Add(this.capMon4);
            this.pnlMonInputs.Controls.Add(this.nudWeight);
            this.pnlMonInputs.Controls.Add(this.capMon5);
            this.pnlMonInputs.Controls.Add(this.txtBehavior);
            this.pnlMonInputs.Controls.Add(this.btnSaveMonitoring);
            this.pnlMonInputs.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.pnlMonInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMonInputs.Size = new System.Drawing.Size(100, 74);
            this.pnlMonInputs.Name = "pnlMonInputs";
            // 
            // capMon1
            // 
            this.capMon1.AutoSize = true;
            this.capMon1.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMon1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMon1.Location = new System.Drawing.Point(0, 2);
            this.capMon1.Text = "Date";
            this.capMon1.Name = "capMon1";
            // 
            // dtpMonDate
            // 
            this.dtpMonDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMonDate.Location = new System.Drawing.Point(0, 26);
            this.dtpMonDate.Size = new System.Drawing.Size(150, 29);
            this.dtpMonDate.Name = "dtpMonDate";
            // 
            // capMon2
            // 
            this.capMon2.AutoSize = true;
            this.capMon2.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMon2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMon2.Location = new System.Drawing.Point(168, 2);
            this.capMon2.Text = "Temperature (C)";
            this.capMon2.Name = "capMon2";
            // 
            // nudTemp
            // 
            this.nudTemp.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.nudTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudTemp.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.nudTemp.Location = new System.Drawing.Point(168, 26);
            this.nudTemp.Size = new System.Drawing.Size(130, 29);
            this.nudTemp.Name = "nudTemp";
            // 
            // capMon3
            // 
            this.capMon3.AutoSize = true;
            this.capMon3.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMon3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMon3.Location = new System.Drawing.Point(316, 2);
            this.capMon3.Text = "Humidity (%)";
            this.capMon3.Name = "capMon3";
            // 
            // nudHumidity
            // 
            this.nudHumidity.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.nudHumidity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudHumidity.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.nudHumidity.Location = new System.Drawing.Point(316, 26);
            this.nudHumidity.Size = new System.Drawing.Size(120, 29);
            this.nudHumidity.Name = "nudHumidity";
            // 
            // capMon4
            // 
            this.capMon4.AutoSize = true;
            this.capMon4.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMon4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMon4.Location = new System.Drawing.Point(454, 2);
            this.capMon4.Text = "Avg weight (g)";
            this.capMon4.Name = "capMon4";
            // 
            // nudWeight
            // 
            this.nudWeight.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.nudWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudWeight.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.nudWeight.Location = new System.Drawing.Point(454, 26);
            this.nudWeight.Size = new System.Drawing.Size(130, 29);
            this.nudWeight.Name = "nudWeight";
            // 
            // capMon5
            // 
            this.capMon5.AutoSize = true;
            this.capMon5.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMon5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMon5.Location = new System.Drawing.Point(602, 2);
            this.capMon5.Text = "Behavior notes";
            this.capMon5.Name = "capMon5";
            // 
            // txtBehavior
            // 
            this.txtBehavior.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtBehavior.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBehavior.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtBehavior.Location = new System.Drawing.Point(602, 26);
            this.txtBehavior.Size = new System.Drawing.Size(300, 29);
            this.txtBehavior.Name = "txtBehavior";
            // 
            // btnSaveMonitoring
            // 
            this.btnSaveMonitoring.Location = new System.Drawing.Point(920, 22);
            this.btnSaveMonitoring.Size = new System.Drawing.Size(110, 38);
            this.btnSaveMonitoring.Text = "Save";
            this.btnSaveMonitoring.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveMonitoring.Name = "btnSaveMonitoring";
            // 
            // tabMortality
            // 
            this.tabMortality.Controls.Add(this.gridMortality);
            this.tabMortality.Controls.Add(this.pnlMortInputs);
            this.tabMortality.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabMortality.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabMortality.Text = "Mortality";
            this.tabMortality.UseVisualStyleBackColor = false;
            this.tabMortality.Name = "tabMortality";
            // 
            // gridMortality
            // 
            this.gridMortality.AllowUserToAddRows = false;
            this.gridMortality.AllowUserToDeleteRows = false;
            this.gridMortality.BackgroundColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.gridMortality.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMortality.ReadOnly = true;
            this.gridMortality.RowHeadersVisible = false;
            this.gridMortality.Name = "gridMortality";
            // 
            // pnlMortInputs
            // 
            this.pnlMortInputs.Controls.Add(this.capMort1);
            this.pnlMortInputs.Controls.Add(this.dtpMortDate);
            this.pnlMortInputs.Controls.Add(this.capMort2);
            this.pnlMortInputs.Controls.Add(this.nudDead);
            this.pnlMortInputs.Controls.Add(this.capMort3);
            this.pnlMortInputs.Controls.Add(this.cboCause);
            this.pnlMortInputs.Controls.Add(this.capMort4);
            this.pnlMortInputs.Controls.Add(this.txtMortRemarks);
            this.pnlMortInputs.Controls.Add(this.btnSaveMortality);
            this.pnlMortInputs.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.pnlMortInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMortInputs.Size = new System.Drawing.Size(100, 74);
            this.pnlMortInputs.Name = "pnlMortInputs";
            // 
            // capMort1
            // 
            this.capMort1.AutoSize = true;
            this.capMort1.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMort1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMort1.Location = new System.Drawing.Point(0, 2);
            this.capMort1.Text = "Date";
            this.capMort1.Name = "capMort1";
            // 
            // dtpMortDate
            // 
            this.dtpMortDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMortDate.Location = new System.Drawing.Point(0, 26);
            this.dtpMortDate.Size = new System.Drawing.Size(150, 29);
            this.dtpMortDate.Name = "dtpMortDate";
            // 
            // capMort2
            // 
            this.capMort2.AutoSize = true;
            this.capMort2.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMort2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMort2.Location = new System.Drawing.Point(168, 2);
            this.capMort2.Text = "Dead chicks";
            this.capMort2.Name = "capMort2";
            // 
            // nudDead
            // 
            this.nudDead.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.nudDead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudDead.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.nudDead.Location = new System.Drawing.Point(168, 26);
            this.nudDead.Size = new System.Drawing.Size(120, 29);
            this.nudDead.Name = "nudDead";
            // 
            // capMort3
            // 
            this.capMort3.AutoSize = true;
            this.capMort3.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMort3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMort3.Location = new System.Drawing.Point(306, 2);
            this.capMort3.Text = "Cause";
            this.capMort3.Name = "capMort3";
            // 
            // cboCause
            // 
            this.cboCause.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.cboCause.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCause.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.cboCause.Location = new System.Drawing.Point(306, 26);
            this.cboCause.Size = new System.Drawing.Size(160, 29);
            this.cboCause.Name = "cboCause";
            // 
            // capMort4
            // 
            this.capMort4.AutoSize = true;
            this.capMort4.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capMort4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capMort4.Location = new System.Drawing.Point(484, 2);
            this.capMort4.Text = "Remarks";
            this.capMort4.Name = "capMort4";
            // 
            // txtMortRemarks
            // 
            this.txtMortRemarks.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtMortRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMortRemarks.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtMortRemarks.Location = new System.Drawing.Point(484, 26);
            this.txtMortRemarks.Size = new System.Drawing.Size(300, 29);
            this.txtMortRemarks.Name = "txtMortRemarks";
            // 
            // btnSaveMortality
            // 
            this.btnSaveMortality.Location = new System.Drawing.Point(802, 22);
            this.btnSaveMortality.Size = new System.Drawing.Size(110, 38);
            this.btnSaveMortality.Text = "Save";
            this.btnSaveMortality.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveMortality.Name = "btnSaveMortality";
            // 
            // tabHealth
            // 
            this.tabHealth.Controls.Add(this.gridHealth);
            this.tabHealth.Controls.Add(this.pnlHealthInputs);
            this.tabHealth.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabHealth.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabHealth.Text = "Health";
            this.tabHealth.UseVisualStyleBackColor = false;
            this.tabHealth.Name = "tabHealth";
            // 
            // gridHealth
            // 
            this.gridHealth.AllowUserToAddRows = false;
            this.gridHealth.AllowUserToDeleteRows = false;
            this.gridHealth.BackgroundColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.gridHealth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHealth.ReadOnly = true;
            this.gridHealth.RowHeadersVisible = false;
            this.gridHealth.Name = "gridHealth";
            // 
            // pnlHealthInputs
            // 
            this.pnlHealthInputs.Controls.Add(this.capHealth1);
            this.pnlHealthInputs.Controls.Add(this.dtpHealthDate);
            this.pnlHealthInputs.Controls.Add(this.capHealth2);
            this.pnlHealthInputs.Controls.Add(this.cboHealthType);
            this.pnlHealthInputs.Controls.Add(this.capHealth3);
            this.pnlHealthInputs.Controls.Add(this.txtHealthName);
            this.pnlHealthInputs.Controls.Add(this.capHealth4);
            this.pnlHealthInputs.Controls.Add(this.txtDosage);
            this.pnlHealthInputs.Controls.Add(this.capHealth5);
            this.pnlHealthInputs.Controls.Add(this.txtHealthRemarks);
            this.pnlHealthInputs.Controls.Add(this.btnSaveHealth);
            this.pnlHealthInputs.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.pnlHealthInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHealthInputs.Size = new System.Drawing.Size(100, 74);
            this.pnlHealthInputs.Name = "pnlHealthInputs";
            // 
            // capHealth1
            // 
            this.capHealth1.AutoSize = true;
            this.capHealth1.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capHealth1.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capHealth1.Location = new System.Drawing.Point(0, 2);
            this.capHealth1.Text = "Date given";
            this.capHealth1.Name = "capHealth1";
            // 
            // dtpHealthDate
            // 
            this.dtpHealthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHealthDate.Location = new System.Drawing.Point(0, 26);
            this.dtpHealthDate.Size = new System.Drawing.Size(150, 29);
            this.dtpHealthDate.Name = "dtpHealthDate";
            // 
            // capHealth2
            // 
            this.capHealth2.AutoSize = true;
            this.capHealth2.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capHealth2.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capHealth2.Location = new System.Drawing.Point(168, 2);
            this.capHealth2.Text = "Type";
            this.capHealth2.Name = "capHealth2";
            // 
            // cboHealthType
            // 
            this.cboHealthType.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.cboHealthType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHealthType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboHealthType.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.cboHealthType.Location = new System.Drawing.Point(168, 26);
            this.cboHealthType.Size = new System.Drawing.Size(130, 29);
            this.cboHealthType.Name = "cboHealthType";
            // 
            // capHealth3
            // 
            this.capHealth3.AutoSize = true;
            this.capHealth3.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capHealth3.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capHealth3.Location = new System.Drawing.Point(316, 2);
            this.capHealth3.Text = "Name";
            this.capHealth3.Name = "capHealth3";
            // 
            // txtHealthName
            // 
            this.txtHealthName.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtHealthName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHealthName.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtHealthName.Location = new System.Drawing.Point(316, 26);
            this.txtHealthName.Size = new System.Drawing.Size(200, 29);
            this.txtHealthName.Name = "txtHealthName";
            // 
            // capHealth4
            // 
            this.capHealth4.AutoSize = true;
            this.capHealth4.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capHealth4.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capHealth4.Location = new System.Drawing.Point(534, 2);
            this.capHealth4.Text = "Dosage";
            this.capHealth4.Name = "capHealth4";
            // 
            // txtDosage
            // 
            this.txtDosage.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtDosage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDosage.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtDosage.Location = new System.Drawing.Point(534, 26);
            this.txtDosage.Size = new System.Drawing.Size(140, 29);
            this.txtDosage.Name = "txtDosage";
            // 
            // capHealth5
            // 
            this.capHealth5.AutoSize = true;
            this.capHealth5.ForeColor = System.Drawing.Color.FromArgb(165, 158, 149);
            this.capHealth5.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.capHealth5.Location = new System.Drawing.Point(692, 2);
            this.capHealth5.Text = "Remarks";
            this.capHealth5.Name = "capHealth5";
            // 
            // txtHealthRemarks
            // 
            this.txtHealthRemarks.BackColor = System.Drawing.Color.FromArgb(22, 20, 17);
            this.txtHealthRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHealthRemarks.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.txtHealthRemarks.Location = new System.Drawing.Point(692, 26);
            this.txtHealthRemarks.Size = new System.Drawing.Size(260, 29);
            this.txtHealthRemarks.Name = "txtHealthRemarks";
            // 
            // btnSaveHealth
            // 
            this.btnSaveHealth.Location = new System.Drawing.Point(970, 22);
            this.btnSaveHealth.Size = new System.Drawing.Size(110, 38);
            this.btnSaveHealth.Text = "Save";
            this.btnSaveHealth.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveHealth.Name = "btnSaveHealth";
            // 
            // tabSnapshots
            // 
            this.tabSnapshots.Controls.Add(this.gridSnaps);
            this.tabSnapshots.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabSnapshots.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabSnapshots.Text = "Snapshots";
            this.tabSnapshots.UseVisualStyleBackColor = false;
            this.tabSnapshots.Name = "tabSnapshots";
            // 
            // gridSnaps
            // 
            this.gridSnaps.AllowUserToAddRows = false;
            this.gridSnaps.AllowUserToDeleteRows = false;
            this.gridSnaps.BackgroundColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.gridSnaps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSnaps.ReadOnly = true;
            this.gridSnaps.RowHeadersVisible = false;
            this.gridSnaps.Name = "gridSnaps";
            // 
            // tabSensors
            // 
            this.tabSensors.Controls.Add(this.gridSensors);
            this.tabSensors.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.tabSensors.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabSensors.Text = "Sensor log";
            this.tabSensors.UseVisualStyleBackColor = false;
            this.tabSensors.Name = "tabSensors";
            // 
            // gridSensors
            // 
            this.gridSensors.AllowUserToAddRows = false;
            this.gridSensors.AllowUserToDeleteRows = false;
            this.gridSensors.BackgroundColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.gridSensors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSensors.ReadOnly = true;
            this.gridSensors.RowHeadersVisible = false;
            this.gridSensors.Name = "gridSensors";
            // 
            // FormRooms
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(26, 24, 21);
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.tabs);
            this.Controls.Add(this.spacer3);
            this.Controls.Add(this.flowTabs);
            this.Controls.Add(this.spacer2);
            this.Controls.Add(this.cardCameras);
            this.Controls.Add(this.spacer1);
            this.Controls.Add(this.pnlSensor);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.ForeColor = System.Drawing.Color.FromArgb(245, 241, 234);
            this.Name = "FormRooms";
            this.Padding = new System.Windows.Forms.Padding(16, 8, 16, 16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rooms";
            this.tabSensors.ResumeLayout(false);
            this.tabSnapshots.ResumeLayout(false);
            this.pnlHealthInputs.ResumeLayout(false);
            this.tabHealth.ResumeLayout(false);
            this.pnlMortInputs.ResumeLayout(false);
            this.tabMortality.ResumeLayout(false);
            this.pnlMonInputs.ResumeLayout(false);
            this.tabMonitoring.ResumeLayout(false);
            this.pnlFeedInputs.ResumeLayout(false);
            this.tabFeeding.ResumeLayout(false);
            this.flowCards.ResumeLayout(false);
            this.tabOverview.ResumeLayout(false);
            this.pnlStartInputs.ResumeLayout(false);
            this.tabStart.ResumeLayout(false);
            this.tabs.ResumeLayout(false);
            this.pnlCamHeader.ResumeLayout(false);
            this.cardCameras.ResumeLayout(false);
            this.pnlSensor.ResumeLayout(false);
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.nudStartAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridFeeding)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFeedKg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMonitoring)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridMortality)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudDead)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridHealth)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSnaps)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.gridSensors)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.ComboBox cboRoom;
        private Smart_Monitoring.Badge lblStatus;
        private Smart_Monitoring.PillButton btnSettings;
        private Smart_Monitoring.PillButton btnEnd;
        private System.Windows.Forms.Panel pnlSensor;
        private System.Windows.Forms.Label lblSensor;
        private Smart_Monitoring.PillButton btnSaveReading;
        private System.Windows.Forms.Label lblNoCam;
        private System.Windows.Forms.Panel spacer1;
        private Smart_Monitoring.RoundedPanel cardCameras;
        private System.Windows.Forms.Panel pnlCamHeader;
        private System.Windows.Forms.Label lblCamTitle;
        private System.Windows.Forms.ComboBox cboCols;
        private Smart_Monitoring.PillButton btnSnapAll;
        private System.Windows.Forms.FlowLayoutPanel flowCams;
        private System.Windows.Forms.Panel spacer2;
        private System.Windows.Forms.FlowLayoutPanel flowTabs;
        private System.Windows.Forms.Panel spacer3;
        private System.Windows.Forms.TabControl tabs;
        private System.Windows.Forms.TabPage tabStart;
        private System.Windows.Forms.Label lblStartTitle;
        private System.Windows.Forms.Panel pnlStartInputs;
        private System.Windows.Forms.Label capStart1;
        private System.Windows.Forms.TextBox txtStartBreed;
        private System.Windows.Forms.Label capStart2;
        private System.Windows.Forms.TextBox txtStartSupplier;
        private System.Windows.Forms.Label capStart3;
        private System.Windows.Forms.DateTimePicker dtpStartArrival;
        private System.Windows.Forms.Label capStart4;
        private System.Windows.Forms.NumericUpDown nudStartAge;
        private System.Windows.Forms.Label capStart5;
        private System.Windows.Forms.NumericUpDown nudStartCount;
        private Smart_Monitoring.PillButton btnStart;
        private System.Windows.Forms.TabPage tabOverview;
        private System.Windows.Forms.FlowLayoutPanel flowCards;
        private Smart_Monitoring.StatCard cardAge;
        private Smart_Monitoring.StatCard cardAlive;
        private Smart_Monitoring.StatCard cardMortality;
        private Smart_Monitoring.StatCard cardFeed;
        private Smart_Monitoring.StatCard cardTemp;
        private Smart_Monitoring.StatCard cardHumidity;
        private System.Windows.Forms.TabPage tabFeeding;
        private System.Windows.Forms.DataGridView gridFeeding;
        private System.Windows.Forms.Panel pnlFeedInputs;
        private System.Windows.Forms.Label capFeed1;
        private System.Windows.Forms.DateTimePicker dtpFeedDate;
        private System.Windows.Forms.Label capFeed2;
        private System.Windows.Forms.ComboBox cboFeedType;
        private System.Windows.Forms.Label capFeed3;
        private System.Windows.Forms.NumericUpDown nudFeedKg;
        private System.Windows.Forms.Label capFeed4;
        private System.Windows.Forms.ComboBox cboWater;
        private System.Windows.Forms.Label capFeed5;
        private System.Windows.Forms.TextBox txtFeedRemarks;
        private Smart_Monitoring.PillButton btnSaveFeeding;
        private System.Windows.Forms.TabPage tabMonitoring;
        private System.Windows.Forms.DataGridView gridMonitoring;
        private System.Windows.Forms.Panel pnlMonInputs;
        private System.Windows.Forms.Label capMon1;
        private System.Windows.Forms.DateTimePicker dtpMonDate;
        private System.Windows.Forms.Label capMon2;
        private System.Windows.Forms.NumericUpDown nudTemp;
        private System.Windows.Forms.Label capMon3;
        private System.Windows.Forms.NumericUpDown nudHumidity;
        private System.Windows.Forms.Label capMon4;
        private System.Windows.Forms.NumericUpDown nudWeight;
        private System.Windows.Forms.Label capMon5;
        private System.Windows.Forms.TextBox txtBehavior;
        private Smart_Monitoring.PillButton btnSaveMonitoring;
        private System.Windows.Forms.TabPage tabMortality;
        private System.Windows.Forms.DataGridView gridMortality;
        private System.Windows.Forms.Panel pnlMortInputs;
        private System.Windows.Forms.Label capMort1;
        private System.Windows.Forms.DateTimePicker dtpMortDate;
        private System.Windows.Forms.Label capMort2;
        private System.Windows.Forms.NumericUpDown nudDead;
        private System.Windows.Forms.Label capMort3;
        private System.Windows.Forms.ComboBox cboCause;
        private System.Windows.Forms.Label capMort4;
        private System.Windows.Forms.TextBox txtMortRemarks;
        private Smart_Monitoring.PillButton btnSaveMortality;
        private System.Windows.Forms.TabPage tabHealth;
        private System.Windows.Forms.DataGridView gridHealth;
        private System.Windows.Forms.Panel pnlHealthInputs;
        private System.Windows.Forms.Label capHealth1;
        private System.Windows.Forms.DateTimePicker dtpHealthDate;
        private System.Windows.Forms.Label capHealth2;
        private System.Windows.Forms.ComboBox cboHealthType;
        private System.Windows.Forms.Label capHealth3;
        private System.Windows.Forms.TextBox txtHealthName;
        private System.Windows.Forms.Label capHealth4;
        private System.Windows.Forms.TextBox txtDosage;
        private System.Windows.Forms.Label capHealth5;
        private System.Windows.Forms.TextBox txtHealthRemarks;
        private Smart_Monitoring.PillButton btnSaveHealth;
        private System.Windows.Forms.TabPage tabSnapshots;
        private System.Windows.Forms.DataGridView gridSnaps;
        private System.Windows.Forms.TabPage tabSensors;
        private System.Windows.Forms.DataGridView gridSensors;
    }
}
