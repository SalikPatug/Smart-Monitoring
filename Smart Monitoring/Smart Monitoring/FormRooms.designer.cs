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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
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
            this.flowCams = new System.Windows.Forms.FlowLayoutPanel();
            this.pnlCamHeader = new System.Windows.Forms.Panel();
            this.lblCamTitle = new System.Windows.Forms.Label();
            this.cboCols = new System.Windows.Forms.ComboBox();
            this.btnSnapAll = new Smart_Monitoring.PillButton();
            this.spacer2 = new System.Windows.Forms.Panel();
            this.flowTabs = new System.Windows.Forms.FlowLayoutPanel();
            this.spacer3 = new System.Windows.Forms.Panel();
            this.tabs = new System.Windows.Forms.TabControl();
            this.tabStart = new System.Windows.Forms.TabPage();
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
            this.lblStartTitle = new System.Windows.Forms.Label();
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
            this.pnlHeader.SuspendLayout();
            this.pnlSensor.SuspendLayout();
            this.cardCameras.SuspendLayout();
            this.pnlCamHeader.SuspendLayout();
            this.tabs.SuspendLayout();
            this.tabStart.SuspendLayout();
            this.pnlStartInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartAge)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartCount)).BeginInit();
            this.tabOverview.SuspendLayout();
            this.flowCards.SuspendLayout();
            this.tabFeeding.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridFeeding)).BeginInit();
            this.pnlFeedInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFeedKg)).BeginInit();
            this.tabMonitoring.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMonitoring)).BeginInit();
            this.pnlMonInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemp)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWeight)).BeginInit();
            this.tabMortality.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridMortality)).BeginInit();
            this.pnlMortInputs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDead)).BeginInit();
            this.tabHealth.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridHealth)).BeginInit();
            this.pnlHealthInputs.SuspendLayout();
            this.tabSnapshots.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSnaps)).BeginInit();
            this.tabSensors.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.gridSensors)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.pnlHeader.Controls.Add(this.cboRoom);
            this.pnlHeader.Controls.Add(this.lblStatus);
            this.pnlHeader.Controls.Add(this.btnSettings);
            this.pnlHeader.Controls.Add(this.btnEnd);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(16, 8);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1248, 56);
            this.pnlHeader.TabIndex = 7;
            // 
            // cboRoom
            // 
            this.cboRoom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.cboRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoom.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboRoom.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cboRoom.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.cboRoom.ItemHeight = 30;
            this.cboRoom.Location = new System.Drawing.Point(0, 8);
            this.cboRoom.Name = "cboRoom";
            this.cboRoom.Size = new System.Drawing.Size(300, 38);
            this.cboRoom.TabIndex = 0;
            // 
            // lblStatus
            // 
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblStatus.Location = new System.Drawing.Point(314, 12);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(112, 30);
            this.lblStatus.TabIndex = 1;
            this.lblStatus.Text = "Monitoring";
            // 
            // btnSettings
            // 
            this.btnSettings.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSettings.Location = new System.Drawing.Point(960, 8);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(110, 38);
            this.btnSettings.TabIndex = 2;
            this.btnSettings.Text = "Settings";
            // 
            // btnEnd
            // 
            this.btnEnd.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEnd.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnEnd.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEnd.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnEnd.Kind = Smart_Monitoring.PillKind.Danger;
            this.btnEnd.Location = new System.Drawing.Point(1080, 8);
            this.btnEnd.Name = "btnEnd";
            this.btnEnd.Size = new System.Drawing.Size(160, 38);
            this.btnEnd.TabIndex = 3;
            this.btnEnd.Text = "End monitoring";
            // 
            // pnlSensor
            // 
            this.pnlSensor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.pnlSensor.Controls.Add(this.lblSensor);
            this.pnlSensor.Controls.Add(this.btnSaveReading);
            this.pnlSensor.Controls.Add(this.lblNoCam);
            this.pnlSensor.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlSensor.Location = new System.Drawing.Point(16, 64);
            this.pnlSensor.Name = "pnlSensor";
            this.pnlSensor.Size = new System.Drawing.Size(1248, 38);
            this.pnlSensor.TabIndex = 6;
            // 
            // lblSensor
            // 
            this.lblSensor.AutoSize = true;
            this.lblSensor.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSensor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(158)))), ((int)(((byte)(149)))));
            this.lblSensor.Location = new System.Drawing.Point(0, 9);
            this.lblSensor.Name = "lblSensor";
            this.lblSensor.Size = new System.Drawing.Size(530, 28);
            this.lblSensor.TabIndex = 0;
            this.lblSensor.Text = "Sensors: no Arduino set up for this room (see Settings)";
            // 
            // btnSaveReading
            // 
            this.btnSaveReading.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveReading.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveReading.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveReading.Location = new System.Drawing.Point(600, 3);
            this.btnSaveReading.Name = "btnSaveReading";
            this.btnSaveReading.Size = new System.Drawing.Size(160, 32);
            this.btnSaveReading.TabIndex = 1;
            this.btnSaveReading.Text = "Save reading now";
            // 
            // lblNoCam
            // 
            this.lblNoCam.AutoSize = true;
            this.lblNoCam.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(165)))), ((int)(((byte)(158)))), ((int)(((byte)(149)))));
            this.lblNoCam.Location = new System.Drawing.Point(780, 9);
            this.lblNoCam.Name = "lblNoCam";
            this.lblNoCam.Size = new System.Drawing.Size(575, 28);
            this.lblNoCam.TabIndex = 2;
            this.lblNoCam.Text = "No camera set up for this room. Monitoring continues without it.";
            // 
            // spacer1
            // 
            this.spacer1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.spacer1.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacer1.Location = new System.Drawing.Point(16, 102);
            this.spacer1.Name = "spacer1";
            this.spacer1.Size = new System.Drawing.Size(1248, 6);
            this.spacer1.TabIndex = 5;
            // 
            // cardCameras
            // 
            this.cardCameras.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.cardCameras.Controls.Add(this.flowCams);
            this.cardCameras.Controls.Add(this.pnlCamHeader);
            this.cardCameras.Dock = System.Windows.Forms.DockStyle.Top;
            this.cardCameras.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.cardCameras.Location = new System.Drawing.Point(16, 108);
            this.cardCameras.Name = "cardCameras";
            this.cardCameras.Padding = new System.Windows.Forms.Padding(16, 12, 16, 12);
            this.cardCameras.Size = new System.Drawing.Size(1248, 340);
            this.cardCameras.TabIndex = 4;
            // 
            // flowCams
            // 
            this.flowCams.AutoScroll = true;
            this.flowCams.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.flowCams.Dock = System.Windows.Forms.DockStyle.Fill;
            this.flowCams.Location = new System.Drawing.Point(16, 56);
            this.flowCams.Name = "flowCams";
            this.flowCams.Size = new System.Drawing.Size(1216, 272);
            this.flowCams.TabIndex = 0;
            // 
            // pnlCamHeader
            // 
            this.pnlCamHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.pnlCamHeader.Controls.Add(this.lblCamTitle);
            this.pnlCamHeader.Controls.Add(this.cboCols);
            this.pnlCamHeader.Controls.Add(this.btnSnapAll);
            this.pnlCamHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlCamHeader.Location = new System.Drawing.Point(16, 12);
            this.pnlCamHeader.Name = "pnlCamHeader";
            this.pnlCamHeader.Size = new System.Drawing.Size(1216, 44);
            this.pnlCamHeader.TabIndex = 1;
            // 
            // lblCamTitle
            // 
            this.lblCamTitle.AutoSize = true;
            this.lblCamTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblCamTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.lblCamTitle.Location = new System.Drawing.Point(0, 9);
            this.lblCamTitle.Name = "lblCamTitle";
            this.lblCamTitle.Size = new System.Drawing.Size(275, 32);
            this.lblCamTitle.TabIndex = 0;
            this.lblCamTitle.Text = "Cameras in Room 1 (2)";
            // 
            // cboCols
            // 
            this.cboCols.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.cboCols.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.cboCols.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCols.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCols.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.cboCols.Location = new System.Drawing.Point(918, 7);
            this.cboCols.Name = "cboCols";
            this.cboCols.Size = new System.Drawing.Size(140, 36);
            this.cboCols.TabIndex = 1;
            // 
            // btnSnapAll
            // 
            this.btnSnapAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnSnapAll.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSnapAll.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSnapAll.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSnapAll.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSnapAll.Location = new System.Drawing.Point(1068, 4);
            this.btnSnapAll.Name = "btnSnapAll";
            this.btnSnapAll.Size = new System.Drawing.Size(140, 36);
            this.btnSnapAll.TabIndex = 2;
            this.btnSnapAll.Text = "Snapshot all";
            // 
            // spacer2
            // 
            this.spacer2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.spacer2.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacer2.Location = new System.Drawing.Point(16, 448);
            this.spacer2.Name = "spacer2";
            this.spacer2.Size = new System.Drawing.Size(1248, 12);
            this.spacer2.TabIndex = 3;
            // 
            // flowTabs
            // 
            this.flowTabs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.flowTabs.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowTabs.Location = new System.Drawing.Point(16, 460);
            this.flowTabs.Name = "flowTabs";
            this.flowTabs.Size = new System.Drawing.Size(1248, 52);
            this.flowTabs.TabIndex = 2;
            // 
            // spacer3
            // 
            this.spacer3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.spacer3.Dock = System.Windows.Forms.DockStyle.Top;
            this.spacer3.Location = new System.Drawing.Point(16, 512);
            this.spacer3.Name = "spacer3";
            this.spacer3.Size = new System.Drawing.Size(1248, 6);
            this.spacer3.TabIndex = 1;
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
            this.tabs.Location = new System.Drawing.Point(16, 518);
            this.tabs.Name = "tabs";
            this.tabs.SelectedIndex = 0;
            this.tabs.Size = new System.Drawing.Size(1248, 266);
            this.tabs.TabIndex = 0;
            // 
            // tabStart
            // 
            this.tabStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabStart.Controls.Add(this.pnlStartInputs);
            this.tabStart.Controls.Add(this.lblStartTitle);
            this.tabStart.Location = new System.Drawing.Point(4, 37);
            this.tabStart.Name = "tabStart";
            this.tabStart.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabStart.Size = new System.Drawing.Size(1240, 225);
            this.tabStart.TabIndex = 0;
            this.tabStart.Text = "Start";
            // 
            // pnlStartInputs
            // 
            this.pnlStartInputs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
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
            this.pnlStartInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlStartInputs.Location = new System.Drawing.Point(0, 48);
            this.pnlStartInputs.Name = "pnlStartInputs";
            this.pnlStartInputs.Size = new System.Drawing.Size(1240, 80);
            this.pnlStartInputs.TabIndex = 0;
            // 
            // capStart1
            // 
            this.capStart1.AutoSize = true;
            this.capStart1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capStart1.ForeColor = System.Drawing.Color.White;
            this.capStart1.Location = new System.Drawing.Point(0, 2);
            this.capStart1.Name = "capStart1";
            this.capStart1.Size = new System.Drawing.Size(67, 28);
            this.capStart1.TabIndex = 0;
            this.capStart1.Text = "Breed";
            // 
            // txtStartBreed
            // 
            this.txtStartBreed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtStartBreed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStartBreed.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtStartBreed.Location = new System.Drawing.Point(0, 26);
            this.txtStartBreed.Name = "txtStartBreed";
            this.txtStartBreed.Size = new System.Drawing.Size(190, 34);
            this.txtStartBreed.TabIndex = 1;
            // 
            // capStart2
            // 
            this.capStart2.AutoSize = true;
            this.capStart2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capStart2.ForeColor = System.Drawing.Color.White;
            this.capStart2.Location = new System.Drawing.Point(208, 2);
            this.capStart2.Name = "capStart2";
            this.capStart2.Size = new System.Drawing.Size(90, 28);
            this.capStart2.TabIndex = 2;
            this.capStart2.Text = "Supplier";
            // 
            // txtStartSupplier
            // 
            this.txtStartSupplier.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtStartSupplier.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtStartSupplier.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtStartSupplier.Location = new System.Drawing.Point(208, 26);
            this.txtStartSupplier.Name = "txtStartSupplier";
            this.txtStartSupplier.Size = new System.Drawing.Size(190, 34);
            this.txtStartSupplier.TabIndex = 3;
            // 
            // capStart3
            // 
            this.capStart3.AutoSize = true;
            this.capStart3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capStart3.ForeColor = System.Drawing.Color.White;
            this.capStart3.Location = new System.Drawing.Point(416, 2);
            this.capStart3.Name = "capStart3";
            this.capStart3.Size = new System.Drawing.Size(130, 28);
            this.capStart3.TabIndex = 4;
            this.capStart3.Text = "Date arrived";
            // 
            // dtpStartArrival
            // 
            this.dtpStartArrival.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpStartArrival.Location = new System.Drawing.Point(416, 26);
            this.dtpStartArrival.Name = "dtpStartArrival";
            this.dtpStartArrival.Size = new System.Drawing.Size(150, 34);
            this.dtpStartArrival.TabIndex = 5;
            // 
            // capStart4
            // 
            this.capStart4.AutoSize = true;
            this.capStart4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capStart4.ForeColor = System.Drawing.Color.White;
            this.capStart4.Location = new System.Drawing.Point(584, 2);
            this.capStart4.Name = "capStart4";
            this.capStart4.Size = new System.Drawing.Size(209, 28);
            this.capStart4.TabIndex = 6;
            this.capStart4.Text = "Age on arrival (days)";
            // 
            // nudStartAge
            // 
            this.nudStartAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.nudStartAge.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStartAge.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.nudStartAge.Location = new System.Drawing.Point(584, 26);
            this.nudStartAge.Name = "nudStartAge";
            this.nudStartAge.Size = new System.Drawing.Size(150, 34);
            this.nudStartAge.TabIndex = 7;
            // 
            // capStart5
            // 
            this.capStart5.AutoSize = true;
            this.capStart5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capStart5.ForeColor = System.Drawing.Color.White;
            this.capStart5.Location = new System.Drawing.Point(752, 2);
            this.capStart5.Name = "capStart5";
            this.capStart5.Size = new System.Drawing.Size(179, 28);
            this.capStart5.TabIndex = 8;
            this.capStart5.Text = "Number of chicks";
            // 
            // nudStartCount
            // 
            this.nudStartCount.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.nudStartCount.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudStartCount.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.nudStartCount.Location = new System.Drawing.Point(752, 26);
            this.nudStartCount.Name = "nudStartCount";
            this.nudStartCount.Size = new System.Drawing.Size(150, 34);
            this.nudStartCount.TabIndex = 9;
            // 
            // btnStart
            // 
            this.btnStart.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnStart.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnStart.Location = new System.Drawing.Point(920, 22);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(180, 38);
            this.btnStart.TabIndex = 10;
            this.btnStart.Text = "Start monitoring";
            // 
            // lblStartTitle
            // 
            this.lblStartTitle.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblStartTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblStartTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.lblStartTitle.Location = new System.Drawing.Point(0, 8);
            this.lblStartTitle.Name = "lblStartTitle";
            this.lblStartTitle.Size = new System.Drawing.Size(1240, 40);
            this.lblStartTitle.TabIndex = 1;
            this.lblStartTitle.Text = "This room is empty. Enter the new chicks to start monitoring.";
            this.lblStartTitle.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // tabOverview
            // 
            this.tabOverview.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabOverview.Controls.Add(this.flowCards);
            this.tabOverview.Location = new System.Drawing.Point(4, 37);
            this.tabOverview.Name = "tabOverview";
            this.tabOverview.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabOverview.Size = new System.Drawing.Size(1240, 225);
            this.tabOverview.TabIndex = 1;
            this.tabOverview.Text = "Overview";
            // 
            // flowCards
            // 
            this.flowCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.flowCards.Controls.Add(this.cardAge);
            this.flowCards.Controls.Add(this.cardAlive);
            this.flowCards.Controls.Add(this.cardMortality);
            this.flowCards.Controls.Add(this.cardFeed);
            this.flowCards.Controls.Add(this.cardTemp);
            this.flowCards.Controls.Add(this.cardHumidity);
            this.flowCards.Dock = System.Windows.Forms.DockStyle.Top;
            this.flowCards.Location = new System.Drawing.Point(0, 8);
            this.flowCards.Name = "flowCards";
            this.flowCards.Size = new System.Drawing.Size(1240, 220);
            this.flowCards.TabIndex = 0;
            // 
            // cardAge
            // 
            this.cardAge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.cardAge.Caption = "Current age";
            this.cardAge.Location = new System.Drawing.Point(0, 0);
            this.cardAge.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardAge.Name = "cardAge";
            this.cardAge.Size = new System.Drawing.Size(190, 92);
            this.cardAge.TabIndex = 0;
            this.cardAge.Value = "0 d";
            // 
            // cardAlive
            // 
            this.cardAlive.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.cardAlive.Caption = "Chicks alive";
            this.cardAlive.Location = new System.Drawing.Point(204, 0);
            this.cardAlive.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardAlive.Name = "cardAlive";
            this.cardAlive.Size = new System.Drawing.Size(190, 92);
            this.cardAlive.TabIndex = 1;
            this.cardAlive.Value = "0";
            // 
            // cardMortality
            // 
            this.cardMortality.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.cardMortality.Caption = "Total mortality";
            this.cardMortality.Location = new System.Drawing.Point(408, 0);
            this.cardMortality.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardMortality.Name = "cardMortality";
            this.cardMortality.Size = new System.Drawing.Size(190, 92);
            this.cardMortality.TabIndex = 2;
            this.cardMortality.Value = "0";
            // 
            // cardFeed
            // 
            this.cardFeed.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.cardFeed.Caption = "Feed given";
            this.cardFeed.Location = new System.Drawing.Point(612, 0);
            this.cardFeed.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardFeed.Name = "cardFeed";
            this.cardFeed.Size = new System.Drawing.Size(190, 92);
            this.cardFeed.TabIndex = 3;
            this.cardFeed.Value = "0 kg";
            // 
            // cardTemp
            // 
            this.cardTemp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.cardTemp.Caption = "Temperature";
            this.cardTemp.Location = new System.Drawing.Point(816, 0);
            this.cardTemp.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardTemp.Name = "cardTemp";
            this.cardTemp.Size = new System.Drawing.Size(190, 92);
            this.cardTemp.TabIndex = 4;
            // 
            // cardHumidity
            // 
            this.cardHumidity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(35)))), ((int)(((byte)(32)))));
            this.cardHumidity.Caption = "Humidity";
            this.cardHumidity.Location = new System.Drawing.Point(1020, 0);
            this.cardHumidity.Margin = new System.Windows.Forms.Padding(0, 0, 14, 14);
            this.cardHumidity.Name = "cardHumidity";
            this.cardHumidity.Size = new System.Drawing.Size(190, 92);
            this.cardHumidity.TabIndex = 5;
            // 
            // tabFeeding
            // 
            this.tabFeeding.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabFeeding.Controls.Add(this.gridFeeding);
            this.tabFeeding.Controls.Add(this.pnlFeedInputs);
            this.tabFeeding.Location = new System.Drawing.Point(4, 37);
            this.tabFeeding.Name = "tabFeeding";
            this.tabFeeding.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabFeeding.Size = new System.Drawing.Size(1240, 225);
            this.tabFeeding.TabIndex = 2;
            this.tabFeeding.Text = "Feeding";
            // 
            // gridFeeding
            // 
            this.gridFeeding.AllowUserToAddRows = false;
            this.gridFeeding.AllowUserToDeleteRows = false;
            this.gridFeeding.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.gridFeeding.ColumnHeadersHeight = 34;
            this.gridFeeding.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridFeeding.Location = new System.Drawing.Point(0, 82);
            this.gridFeeding.Name = "gridFeeding";
            this.gridFeeding.ReadOnly = true;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.SystemColors.Control;
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle1.ForeColor = System.Drawing.SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.gridFeeding.RowHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.gridFeeding.RowHeadersVisible = false;
            this.gridFeeding.RowHeadersWidth = 62;
            this.gridFeeding.Size = new System.Drawing.Size(1240, 143);
            this.gridFeeding.TabIndex = 0;
            // 
            // pnlFeedInputs
            // 
            this.pnlFeedInputs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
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
            this.pnlFeedInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFeedInputs.Location = new System.Drawing.Point(0, 8);
            this.pnlFeedInputs.Name = "pnlFeedInputs";
            this.pnlFeedInputs.Size = new System.Drawing.Size(1240, 74);
            this.pnlFeedInputs.TabIndex = 1;
            // 
            // capFeed1
            // 
            this.capFeed1.AutoSize = true;
            this.capFeed1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capFeed1.ForeColor = System.Drawing.Color.White;
            this.capFeed1.Location = new System.Drawing.Point(0, 2);
            this.capFeed1.Name = "capFeed1";
            this.capFeed1.Size = new System.Drawing.Size(121, 28);
            this.capFeed1.TabIndex = 0;
            this.capFeed1.Text = "Date / time";
            // 
            // dtpFeedDate
            // 
            this.dtpFeedDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFeedDate.Location = new System.Drawing.Point(0, 26);
            this.dtpFeedDate.Name = "dtpFeedDate";
            this.dtpFeedDate.Size = new System.Drawing.Size(190, 34);
            this.dtpFeedDate.TabIndex = 1;
            // 
            // capFeed2
            // 
            this.capFeed2.AutoSize = true;
            this.capFeed2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capFeed2.ForeColor = System.Drawing.Color.White;
            this.capFeed2.Location = new System.Drawing.Point(208, 2);
            this.capFeed2.Name = "capFeed2";
            this.capFeed2.Size = new System.Drawing.Size(104, 28);
            this.capFeed2.TabIndex = 2;
            this.capFeed2.Text = "Feed type";
            // 
            // cboFeedType
            // 
            this.cboFeedType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.cboFeedType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboFeedType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboFeedType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.cboFeedType.Location = new System.Drawing.Point(208, 26);
            this.cboFeedType.Name = "cboFeedType";
            this.cboFeedType.Size = new System.Drawing.Size(140, 36);
            this.cboFeedType.TabIndex = 3;
            // 
            // capFeed3
            // 
            this.capFeed3.AutoSize = true;
            this.capFeed3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capFeed3.ForeColor = System.Drawing.Color.White;
            this.capFeed3.Location = new System.Drawing.Point(366, 2);
            this.capFeed3.Name = "capFeed3";
            this.capFeed3.Size = new System.Drawing.Size(138, 28);
            this.capFeed3.TabIndex = 4;
            this.capFeed3.Text = "Quantity (kg)";
            // 
            // nudFeedKg
            // 
            this.nudFeedKg.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.nudFeedKg.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudFeedKg.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.nudFeedKg.Location = new System.Drawing.Point(366, 26);
            this.nudFeedKg.Name = "nudFeedKg";
            this.nudFeedKg.Size = new System.Drawing.Size(120, 34);
            this.nudFeedKg.TabIndex = 5;
            // 
            // capFeed4
            // 
            this.capFeed4.AutoSize = true;
            this.capFeed4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capFeed4.ForeColor = System.Drawing.Color.White;
            this.capFeed4.Location = new System.Drawing.Point(504, 2);
            this.capFeed4.Name = "capFeed4";
            this.capFeed4.Size = new System.Drawing.Size(143, 28);
            this.capFeed4.TabIndex = 6;
            this.capFeed4.Text = "Water refilled";
            // 
            // cboWater
            // 
            this.cboWater.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.cboWater.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboWater.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboWater.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.cboWater.Location = new System.Drawing.Point(504, 26);
            this.cboWater.Name = "cboWater";
            this.cboWater.Size = new System.Drawing.Size(120, 36);
            this.cboWater.TabIndex = 7;
            // 
            // capFeed5
            // 
            this.capFeed5.AutoSize = true;
            this.capFeed5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capFeed5.ForeColor = System.Drawing.Color.White;
            this.capFeed5.Location = new System.Drawing.Point(642, 2);
            this.capFeed5.Name = "capFeed5";
            this.capFeed5.Size = new System.Drawing.Size(93, 28);
            this.capFeed5.TabIndex = 8;
            this.capFeed5.Text = "Remarks";
            // 
            // txtFeedRemarks
            // 
            this.txtFeedRemarks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtFeedRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtFeedRemarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtFeedRemarks.Location = new System.Drawing.Point(642, 26);
            this.txtFeedRemarks.Name = "txtFeedRemarks";
            this.txtFeedRemarks.Size = new System.Drawing.Size(260, 34);
            this.txtFeedRemarks.TabIndex = 9;
            // 
            // btnSaveFeeding
            // 
            this.btnSaveFeeding.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveFeeding.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveFeeding.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveFeeding.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveFeeding.Location = new System.Drawing.Point(920, 22);
            this.btnSaveFeeding.Name = "btnSaveFeeding";
            this.btnSaveFeeding.Size = new System.Drawing.Size(110, 38);
            this.btnSaveFeeding.TabIndex = 10;
            this.btnSaveFeeding.Text = "Save";
            // 
            // tabMonitoring
            // 
            this.tabMonitoring.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabMonitoring.Controls.Add(this.gridMonitoring);
            this.tabMonitoring.Controls.Add(this.pnlMonInputs);
            this.tabMonitoring.Location = new System.Drawing.Point(4, 37);
            this.tabMonitoring.Name = "tabMonitoring";
            this.tabMonitoring.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabMonitoring.Size = new System.Drawing.Size(1240, 225);
            this.tabMonitoring.TabIndex = 3;
            this.tabMonitoring.Text = "Daily monitoring";
            // 
            // gridMonitoring
            // 
            this.gridMonitoring.AllowUserToAddRows = false;
            this.gridMonitoring.AllowUserToDeleteRows = false;
            this.gridMonitoring.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.gridMonitoring.ColumnHeadersHeight = 34;
            this.gridMonitoring.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMonitoring.Location = new System.Drawing.Point(0, 82);
            this.gridMonitoring.Name = "gridMonitoring";
            this.gridMonitoring.ReadOnly = true;
            this.gridMonitoring.RowHeadersVisible = false;
            this.gridMonitoring.RowHeadersWidth = 62;
            this.gridMonitoring.Size = new System.Drawing.Size(1240, 143);
            this.gridMonitoring.TabIndex = 0;
            // 
            // pnlMonInputs
            // 
            this.pnlMonInputs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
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
            this.pnlMonInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMonInputs.Location = new System.Drawing.Point(0, 8);
            this.pnlMonInputs.Name = "pnlMonInputs";
            this.pnlMonInputs.Size = new System.Drawing.Size(1240, 74);
            this.pnlMonInputs.TabIndex = 1;
            // 
            // capMon1
            // 
            this.capMon1.AutoSize = true;
            this.capMon1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMon1.ForeColor = System.Drawing.Color.White;
            this.capMon1.Location = new System.Drawing.Point(0, 2);
            this.capMon1.Name = "capMon1";
            this.capMon1.Size = new System.Drawing.Size(57, 28);
            this.capMon1.TabIndex = 0;
            this.capMon1.Text = "Date";
            // 
            // dtpMonDate
            // 
            this.dtpMonDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMonDate.Location = new System.Drawing.Point(0, 26);
            this.dtpMonDate.Name = "dtpMonDate";
            this.dtpMonDate.Size = new System.Drawing.Size(150, 34);
            this.dtpMonDate.TabIndex = 1;
            // 
            // capMon2
            // 
            this.capMon2.AutoSize = true;
            this.capMon2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMon2.ForeColor = System.Drawing.Color.White;
            this.capMon2.Location = new System.Drawing.Point(168, 2);
            this.capMon2.Name = "capMon2";
            this.capMon2.Size = new System.Drawing.Size(164, 28);
            this.capMon2.TabIndex = 2;
            this.capMon2.Text = "Temperature (C)";
            // 
            // nudTemp
            // 
            this.nudTemp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.nudTemp.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudTemp.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.nudTemp.Location = new System.Drawing.Point(168, 26);
            this.nudTemp.Name = "nudTemp";
            this.nudTemp.Size = new System.Drawing.Size(130, 34);
            this.nudTemp.TabIndex = 3;
            // 
            // capMon3
            // 
            this.capMon3.AutoSize = true;
            this.capMon3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMon3.ForeColor = System.Drawing.Color.White;
            this.capMon3.Location = new System.Drawing.Point(316, 2);
            this.capMon3.Name = "capMon3";
            this.capMon3.Size = new System.Drawing.Size(137, 28);
            this.capMon3.TabIndex = 4;
            this.capMon3.Text = "Humidity (%)";
            // 
            // nudHumidity
            // 
            this.nudHumidity.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.nudHumidity.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudHumidity.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.nudHumidity.Location = new System.Drawing.Point(316, 26);
            this.nudHumidity.Name = "nudHumidity";
            this.nudHumidity.Size = new System.Drawing.Size(120, 34);
            this.nudHumidity.TabIndex = 5;
            // 
            // capMon4
            // 
            this.capMon4.AutoSize = true;
            this.capMon4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMon4.ForeColor = System.Drawing.Color.White;
            this.capMon4.Location = new System.Drawing.Point(454, 2);
            this.capMon4.Name = "capMon4";
            this.capMon4.Size = new System.Drawing.Size(152, 28);
            this.capMon4.TabIndex = 6;
            this.capMon4.Text = "Avg weight (g)";
            // 
            // nudWeight
            // 
            this.nudWeight.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.nudWeight.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudWeight.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.nudWeight.Location = new System.Drawing.Point(454, 26);
            this.nudWeight.Name = "nudWeight";
            this.nudWeight.Size = new System.Drawing.Size(130, 34);
            this.nudWeight.TabIndex = 7;
            // 
            // capMon5
            // 
            this.capMon5.AutoSize = true;
            this.capMon5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMon5.ForeColor = System.Drawing.Color.White;
            this.capMon5.Location = new System.Drawing.Point(602, 2);
            this.capMon5.Name = "capMon5";
            this.capMon5.Size = new System.Drawing.Size(154, 28);
            this.capMon5.TabIndex = 8;
            this.capMon5.Text = "Behavior notes";
            // 
            // txtBehavior
            // 
            this.txtBehavior.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtBehavior.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtBehavior.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtBehavior.Location = new System.Drawing.Point(602, 26);
            this.txtBehavior.Name = "txtBehavior";
            this.txtBehavior.Size = new System.Drawing.Size(300, 34);
            this.txtBehavior.TabIndex = 9;
            // 
            // btnSaveMonitoring
            // 
            this.btnSaveMonitoring.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveMonitoring.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveMonitoring.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveMonitoring.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveMonitoring.Location = new System.Drawing.Point(920, 22);
            this.btnSaveMonitoring.Name = "btnSaveMonitoring";
            this.btnSaveMonitoring.Size = new System.Drawing.Size(110, 38);
            this.btnSaveMonitoring.TabIndex = 10;
            this.btnSaveMonitoring.Text = "Save";
            // 
            // tabMortality
            // 
            this.tabMortality.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabMortality.Controls.Add(this.gridMortality);
            this.tabMortality.Controls.Add(this.pnlMortInputs);
            this.tabMortality.Location = new System.Drawing.Point(4, 37);
            this.tabMortality.Name = "tabMortality";
            this.tabMortality.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabMortality.Size = new System.Drawing.Size(1240, 225);
            this.tabMortality.TabIndex = 4;
            this.tabMortality.Text = "Mortality";
            // 
            // gridMortality
            // 
            this.gridMortality.AllowUserToAddRows = false;
            this.gridMortality.AllowUserToDeleteRows = false;
            this.gridMortality.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.gridMortality.ColumnHeadersHeight = 34;
            this.gridMortality.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridMortality.Location = new System.Drawing.Point(0, 82);
            this.gridMortality.Name = "gridMortality";
            this.gridMortality.ReadOnly = true;
            this.gridMortality.RowHeadersVisible = false;
            this.gridMortality.RowHeadersWidth = 62;
            this.gridMortality.Size = new System.Drawing.Size(1240, 143);
            this.gridMortality.TabIndex = 0;
            // 
            // pnlMortInputs
            // 
            this.pnlMortInputs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.pnlMortInputs.Controls.Add(this.capMort1);
            this.pnlMortInputs.Controls.Add(this.dtpMortDate);
            this.pnlMortInputs.Controls.Add(this.capMort2);
            this.pnlMortInputs.Controls.Add(this.nudDead);
            this.pnlMortInputs.Controls.Add(this.capMort3);
            this.pnlMortInputs.Controls.Add(this.cboCause);
            this.pnlMortInputs.Controls.Add(this.capMort4);
            this.pnlMortInputs.Controls.Add(this.txtMortRemarks);
            this.pnlMortInputs.Controls.Add(this.btnSaveMortality);
            this.pnlMortInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlMortInputs.Location = new System.Drawing.Point(0, 8);
            this.pnlMortInputs.Name = "pnlMortInputs";
            this.pnlMortInputs.Size = new System.Drawing.Size(1240, 74);
            this.pnlMortInputs.TabIndex = 1;
            // 
            // capMort1
            // 
            this.capMort1.AutoSize = true;
            this.capMort1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMort1.ForeColor = System.Drawing.Color.White;
            this.capMort1.Location = new System.Drawing.Point(0, 2);
            this.capMort1.Name = "capMort1";
            this.capMort1.Size = new System.Drawing.Size(57, 28);
            this.capMort1.TabIndex = 0;
            this.capMort1.Text = "Date";
            // 
            // dtpMortDate
            // 
            this.dtpMortDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpMortDate.Location = new System.Drawing.Point(0, 26);
            this.dtpMortDate.Name = "dtpMortDate";
            this.dtpMortDate.Size = new System.Drawing.Size(150, 34);
            this.dtpMortDate.TabIndex = 1;
            // 
            // capMort2
            // 
            this.capMort2.AutoSize = true;
            this.capMort2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMort2.ForeColor = System.Drawing.Color.White;
            this.capMort2.Location = new System.Drawing.Point(168, 2);
            this.capMort2.Name = "capMort2";
            this.capMort2.Size = new System.Drawing.Size(125, 28);
            this.capMort2.TabIndex = 2;
            this.capMort2.Text = "Dead chicks";
            // 
            // nudDead
            // 
            this.nudDead.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.nudDead.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.nudDead.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.nudDead.Location = new System.Drawing.Point(168, 26);
            this.nudDead.Name = "nudDead";
            this.nudDead.Size = new System.Drawing.Size(120, 34);
            this.nudDead.TabIndex = 3;
            // 
            // capMort3
            // 
            this.capMort3.AutoSize = true;
            this.capMort3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMort3.ForeColor = System.Drawing.Color.White;
            this.capMort3.Location = new System.Drawing.Point(306, 2);
            this.capMort3.Name = "capMort3";
            this.capMort3.Size = new System.Drawing.Size(67, 28);
            this.capMort3.TabIndex = 4;
            this.capMort3.Text = "Cause";
            // 
            // cboCause
            // 
            this.cboCause.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.cboCause.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboCause.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboCause.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.cboCause.Location = new System.Drawing.Point(306, 26);
            this.cboCause.Name = "cboCause";
            this.cboCause.Size = new System.Drawing.Size(160, 36);
            this.cboCause.TabIndex = 5;
            // 
            // capMort4
            // 
            this.capMort4.AutoSize = true;
            this.capMort4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capMort4.ForeColor = System.Drawing.Color.White;
            this.capMort4.Location = new System.Drawing.Point(484, 2);
            this.capMort4.Name = "capMort4";
            this.capMort4.Size = new System.Drawing.Size(93, 28);
            this.capMort4.TabIndex = 6;
            this.capMort4.Text = "Remarks";
            // 
            // txtMortRemarks
            // 
            this.txtMortRemarks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtMortRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtMortRemarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtMortRemarks.Location = new System.Drawing.Point(484, 26);
            this.txtMortRemarks.Name = "txtMortRemarks";
            this.txtMortRemarks.Size = new System.Drawing.Size(300, 34);
            this.txtMortRemarks.TabIndex = 7;
            // 
            // btnSaveMortality
            // 
            this.btnSaveMortality.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveMortality.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveMortality.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveMortality.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveMortality.Location = new System.Drawing.Point(802, 22);
            this.btnSaveMortality.Name = "btnSaveMortality";
            this.btnSaveMortality.Size = new System.Drawing.Size(110, 38);
            this.btnSaveMortality.TabIndex = 8;
            this.btnSaveMortality.Text = "Save";
            // 
            // tabHealth
            // 
            this.tabHealth.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabHealth.Controls.Add(this.gridHealth);
            this.tabHealth.Controls.Add(this.pnlHealthInputs);
            this.tabHealth.Location = new System.Drawing.Point(4, 37);
            this.tabHealth.Name = "tabHealth";
            this.tabHealth.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabHealth.Size = new System.Drawing.Size(1240, 225);
            this.tabHealth.TabIndex = 5;
            this.tabHealth.Text = "Health";
            // 
            // gridHealth
            // 
            this.gridHealth.AllowUserToAddRows = false;
            this.gridHealth.AllowUserToDeleteRows = false;
            this.gridHealth.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.gridHealth.ColumnHeadersHeight = 34;
            this.gridHealth.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridHealth.Location = new System.Drawing.Point(0, 82);
            this.gridHealth.Name = "gridHealth";
            this.gridHealth.ReadOnly = true;
            this.gridHealth.RowHeadersVisible = false;
            this.gridHealth.RowHeadersWidth = 62;
            this.gridHealth.Size = new System.Drawing.Size(1240, 143);
            this.gridHealth.TabIndex = 0;
            // 
            // pnlHealthInputs
            // 
            this.pnlHealthInputs.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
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
            this.pnlHealthInputs.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHealthInputs.Location = new System.Drawing.Point(0, 8);
            this.pnlHealthInputs.Name = "pnlHealthInputs";
            this.pnlHealthInputs.Size = new System.Drawing.Size(1240, 74);
            this.pnlHealthInputs.TabIndex = 1;
            // 
            // capHealth1
            // 
            this.capHealth1.AutoSize = true;
            this.capHealth1.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capHealth1.ForeColor = System.Drawing.Color.White;
            this.capHealth1.Location = new System.Drawing.Point(0, 2);
            this.capHealth1.Name = "capHealth1";
            this.capHealth1.Size = new System.Drawing.Size(115, 28);
            this.capHealth1.TabIndex = 0;
            this.capHealth1.Text = "Date given";
            // 
            // dtpHealthDate
            // 
            this.dtpHealthDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpHealthDate.Location = new System.Drawing.Point(0, 26);
            this.dtpHealthDate.Name = "dtpHealthDate";
            this.dtpHealthDate.Size = new System.Drawing.Size(150, 34);
            this.dtpHealthDate.TabIndex = 1;
            // 
            // capHealth2
            // 
            this.capHealth2.AutoSize = true;
            this.capHealth2.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capHealth2.ForeColor = System.Drawing.Color.White;
            this.capHealth2.Location = new System.Drawing.Point(168, 2);
            this.capHealth2.Name = "capHealth2";
            this.capHealth2.Size = new System.Drawing.Size(57, 28);
            this.capHealth2.TabIndex = 2;
            this.capHealth2.Text = "Type";
            // 
            // cboHealthType
            // 
            this.cboHealthType.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.cboHealthType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboHealthType.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.cboHealthType.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.cboHealthType.Location = new System.Drawing.Point(168, 26);
            this.cboHealthType.Name = "cboHealthType";
            this.cboHealthType.Size = new System.Drawing.Size(130, 36);
            this.cboHealthType.TabIndex = 3;
            // 
            // capHealth3
            // 
            this.capHealth3.AutoSize = true;
            this.capHealth3.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capHealth3.ForeColor = System.Drawing.Color.White;
            this.capHealth3.Location = new System.Drawing.Point(316, 2);
            this.capHealth3.Name = "capHealth3";
            this.capHealth3.Size = new System.Drawing.Size(68, 28);
            this.capHealth3.TabIndex = 4;
            this.capHealth3.Text = "Name";
            // 
            // txtHealthName
            // 
            this.txtHealthName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtHealthName.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHealthName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtHealthName.Location = new System.Drawing.Point(316, 26);
            this.txtHealthName.Name = "txtHealthName";
            this.txtHealthName.Size = new System.Drawing.Size(200, 34);
            this.txtHealthName.TabIndex = 5;
            // 
            // capHealth4
            // 
            this.capHealth4.AutoSize = true;
            this.capHealth4.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capHealth4.ForeColor = System.Drawing.Color.White;
            this.capHealth4.Location = new System.Drawing.Point(534, 2);
            this.capHealth4.Name = "capHealth4";
            this.capHealth4.Size = new System.Drawing.Size(82, 28);
            this.capHealth4.TabIndex = 6;
            this.capHealth4.Text = "Dosage";
            // 
            // txtDosage
            // 
            this.txtDosage.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtDosage.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtDosage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtDosage.Location = new System.Drawing.Point(534, 26);
            this.txtDosage.Name = "txtDosage";
            this.txtDosage.Size = new System.Drawing.Size(140, 34);
            this.txtDosage.TabIndex = 7;
            // 
            // capHealth5
            // 
            this.capHealth5.AutoSize = true;
            this.capHealth5.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.capHealth5.ForeColor = System.Drawing.Color.White;
            this.capHealth5.Location = new System.Drawing.Point(692, 2);
            this.capHealth5.Name = "capHealth5";
            this.capHealth5.Size = new System.Drawing.Size(93, 28);
            this.capHealth5.TabIndex = 8;
            this.capHealth5.Text = "Remarks";
            // 
            // txtHealthRemarks
            // 
            this.txtHealthRemarks.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(20)))), ((int)(((byte)(17)))));
            this.txtHealthRemarks.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.txtHealthRemarks.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.txtHealthRemarks.Location = new System.Drawing.Point(692, 26);
            this.txtHealthRemarks.Name = "txtHealthRemarks";
            this.txtHealthRemarks.Size = new System.Drawing.Size(260, 34);
            this.txtHealthRemarks.TabIndex = 9;
            // 
            // btnSaveHealth
            // 
            this.btnSaveHealth.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSaveHealth.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveHealth.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSaveHealth.Kind = Smart_Monitoring.PillKind.Primary;
            this.btnSaveHealth.Location = new System.Drawing.Point(970, 22);
            this.btnSaveHealth.Name = "btnSaveHealth";
            this.btnSaveHealth.Size = new System.Drawing.Size(110, 38);
            this.btnSaveHealth.TabIndex = 10;
            this.btnSaveHealth.Text = "Save";
            // 
            // tabSnapshots
            // 
            this.tabSnapshots.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabSnapshots.Controls.Add(this.gridSnaps);
            this.tabSnapshots.Location = new System.Drawing.Point(4, 37);
            this.tabSnapshots.Name = "tabSnapshots";
            this.tabSnapshots.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabSnapshots.Size = new System.Drawing.Size(1240, 225);
            this.tabSnapshots.TabIndex = 6;
            this.tabSnapshots.Text = "Snapshots";
            // 
            // gridSnaps
            // 
            this.gridSnaps.AllowUserToAddRows = false;
            this.gridSnaps.AllowUserToDeleteRows = false;
            this.gridSnaps.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.gridSnaps.ColumnHeadersHeight = 34;
            this.gridSnaps.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSnaps.Location = new System.Drawing.Point(0, 8);
            this.gridSnaps.Name = "gridSnaps";
            this.gridSnaps.ReadOnly = true;
            this.gridSnaps.RowHeadersVisible = false;
            this.gridSnaps.RowHeadersWidth = 62;
            this.gridSnaps.Size = new System.Drawing.Size(1240, 217);
            this.gridSnaps.TabIndex = 0;
            // 
            // tabSensors
            // 
            this.tabSensors.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.tabSensors.Controls.Add(this.gridSensors);
            this.tabSensors.Location = new System.Drawing.Point(4, 37);
            this.tabSensors.Name = "tabSensors";
            this.tabSensors.Padding = new System.Windows.Forms.Padding(0, 8, 0, 0);
            this.tabSensors.Size = new System.Drawing.Size(1240, 225);
            this.tabSensors.TabIndex = 7;
            this.tabSensors.Text = "Sensor log";
            // 
            // gridSensors
            // 
            this.gridSensors.AllowUserToAddRows = false;
            this.gridSensors.AllowUserToDeleteRows = false;
            this.gridSensors.BackgroundColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
            this.gridSensors.ColumnHeadersHeight = 34;
            this.gridSensors.Dock = System.Windows.Forms.DockStyle.Fill;
            this.gridSensors.Location = new System.Drawing.Point(0, 8);
            this.gridSensors.Name = "gridSensors";
            this.gridSensors.ReadOnly = true;
            this.gridSensors.RowHeadersVisible = false;
            this.gridSensors.RowHeadersWidth = 62;
            this.gridSensors.Size = new System.Drawing.Size(1240, 217);
            this.gridSensors.TabIndex = 0;
            // 
            // FormRooms
            // 
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(26)))), ((int)(((byte)(24)))), ((int)(((byte)(21)))));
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
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(241)))), ((int)(((byte)(234)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Name = "FormRooms";
            this.Padding = new System.Windows.Forms.Padding(16, 8, 16, 16);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Rooms";
            this.pnlHeader.ResumeLayout(false);
            this.pnlSensor.ResumeLayout(false);
            this.pnlSensor.PerformLayout();
            this.cardCameras.ResumeLayout(false);
            this.pnlCamHeader.ResumeLayout(false);
            this.pnlCamHeader.PerformLayout();
            this.tabs.ResumeLayout(false);
            this.tabStart.ResumeLayout(false);
            this.pnlStartInputs.ResumeLayout(false);
            this.pnlStartInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartAge)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudStartCount)).EndInit();
            this.tabOverview.ResumeLayout(false);
            this.flowCards.ResumeLayout(false);
            this.tabFeeding.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridFeeding)).EndInit();
            this.pnlFeedInputs.ResumeLayout(false);
            this.pnlFeedInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudFeedKg)).EndInit();
            this.tabMonitoring.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMonitoring)).EndInit();
            this.pnlMonInputs.ResumeLayout(false);
            this.pnlMonInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudTemp)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudHumidity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudWeight)).EndInit();
            this.tabMortality.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridMortality)).EndInit();
            this.pnlMortInputs.ResumeLayout(false);
            this.pnlMortInputs.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.nudDead)).EndInit();
            this.tabHealth.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridHealth)).EndInit();
            this.pnlHealthInputs.ResumeLayout(false);
            this.pnlHealthInputs.PerformLayout();
            this.tabSnapshots.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.gridSnaps)).EndInit();
            this.tabSensors.ResumeLayout(false);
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
