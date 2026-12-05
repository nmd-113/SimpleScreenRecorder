namespace SimpleScreenRecorder
{
    partial class ScreenRecorder
    {
        private System.ComponentModel.IContainer components = null;
        private global::SimpleScreenRecorder.FluentButton btnStart;
        private global::SimpleScreenRecorder.FluentButton btnStop;
        private global::SimpleScreenRecorder.FluentChoiceBox comboBoxMic;
        private System.Windows.Forms.Label labelMic;
        private System.Windows.Forms.TextBox txtPath;
        private global::SimpleScreenRecorder.FluentButton btnBrowse;
        private System.Windows.Forms.Label lblStatus;
        private global::SimpleScreenRecorder.FluentButton btnSelectArea;
        private global::SimpleScreenRecorder.FluentButton btnClearArea;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ScreenRecorder));
            this.appLogo = new System.Windows.Forms.PictureBox();
            this.appName = new System.Windows.Forms.Label();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.hideonrecordChkBox = new System.Windows.Forms.CheckBox();
            this.countdownChkBox = new System.Windows.Forms.CheckBox();
            this.recordingTimer = new System.Windows.Forms.Timer(this.components);
            this.appverLbl = new System.Windows.Forms.Label();
            this.notifyIcon = new System.Windows.Forms.NotifyIcon(this.components);
            this.contextMenuStrip = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.showCtxMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.showRecordingsToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.openLastRecordingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.startRecordingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.stopRecordingToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.exitCtxMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.savePathHeading = new System.Windows.Forms.Label();
            this.videoOptionsHeading = new System.Windows.Forms.Label();
            this.audioOptionsHeading = new System.Windows.Forms.Label();
            this.topBar = new System.Windows.Forms.Panel();
            this.contentPanel = new System.Windows.Forms.Panel();
            this.recordingOutputHeading = new System.Windows.Forms.Label();
            this.videoOptionsSection = new SimpleScreenRecorder.FluentSection();
            this.areaStatusLabel = new System.Windows.Forms.Label();
            this.lblQualityValue = new System.Windows.Forms.Label();
            this.comboBoxMonitor = new SimpleScreenRecorder.FluentChoiceBox();
            this.cbrCheck = new System.Windows.Forms.CheckBox();
            this.btnClearArea = new SimpleScreenRecorder.FluentButton();
            this.btnSelectArea = new SimpleScreenRecorder.FluentButton();
            this.vbrCheck = new System.Windows.Forms.CheckBox();
            this.trackBarQuality = new System.Windows.Forms.TrackBar();
            this.dspLbl = new System.Windows.Forms.Label();
            this.fpsLbl = new System.Windows.Forms.Label();
            this.comboBoxFps = new SimpleScreenRecorder.FluentChoiceBox();
            this.recordingOutputSection = new SimpleScreenRecorder.FluentSection();
            this.codecLabel = new System.Windows.Forms.Label();
            this.comboBoxCodec = new SimpleScreenRecorder.FluentChoiceBox();
            this.encoderLabel = new System.Windows.Forms.Label();
            this.comboBoxEncoder = new SimpleScreenRecorder.FluentChoiceBox();
            this.fileFormatLabel = new System.Windows.Forms.Label();
            this.comboBoxFileFormat = new SimpleScreenRecorder.FluentChoiceBox();
            this.resolutionLabel = new System.Windows.Forms.Label();
            this.comboBoxResolution = new SimpleScreenRecorder.FluentChoiceBox();
            this.outputResolutionLabel = new System.Windows.Forms.Label();
            this.savePathSection = new SimpleScreenRecorder.FluentSection();
            this.showPath = new SimpleScreenRecorder.FluentButton();
            this.pathField = new SimpleScreenRecorder.FluentSection();
            this.txtPath = new System.Windows.Forms.TextBox();
            this.btnBrowse = new SimpleScreenRecorder.FluentButton();
            this.statusSection = new SimpleScreenRecorder.FluentSection();
            this.lblStatus = new System.Windows.Forms.Label();
            this.lblRecordingTimer = new System.Windows.Forms.Label();
            this.btnStart = new SimpleScreenRecorder.FluentButton();
            this.btnStop = new SimpleScreenRecorder.FluentButton();
            this.audioOptionsSection = new SimpleScreenRecorder.FluentSection();
            this.cbRecordSystemAudio = new System.Windows.Forms.CheckBox();
            this.labelMic = new System.Windows.Forms.Label();
            this.comboBoxMic = new SimpleScreenRecorder.FluentChoiceBox();
            this.themeBtn = new SimpleScreenRecorder.FluentButton();
            this.hideBtn = new SimpleScreenRecorder.FluentButton();
            this.minimizeBtn = new SimpleScreenRecorder.FluentButton();
            this.exitBtn = new SimpleScreenRecorder.FluentButton();
            ((System.ComponentModel.ISupportInitialize)(this.appLogo)).BeginInit();
            this.contextMenuStrip.SuspendLayout();
            this.topBar.SuspendLayout();
            this.contentPanel.SuspendLayout();
            this.videoOptionsSection.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarQuality)).BeginInit();
            this.recordingOutputSection.SuspendLayout();
            this.savePathSection.SuspendLayout();
            this.pathField.SuspendLayout();
            this.statusSection.SuspendLayout();
            this.audioOptionsSection.SuspendLayout();
            this.SuspendLayout();
            //
            // appLogo
            //
            this.appLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.appLogo.Image = global::SimpleScreenRecorder.Properties.Resources.screenrec;
            this.appLogo.Location = new System.Drawing.Point(20, 11);
            this.appLogo.Margin = new System.Windows.Forms.Padding(4);
            this.appLogo.Name = "appLogo";
            this.appLogo.Size = new System.Drawing.Size(30, 30);
            this.appLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.appLogo.TabIndex = 14;
            this.appLogo.TabStop = false;
            this.appLogo.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Handle_Window_Drag);
            //
            // appName
            //
            this.appName.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.appName.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.appName.Font = new System.Drawing.Font("Consolas", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.appName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.appName.Location = new System.Drawing.Point(61, 7);
            this.appName.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.appName.Name = "appName";
            this.appName.Size = new System.Drawing.Size(489, 22);
            this.appName.TabIndex = 15;
            this.appName.Text = "Simple Screen Recorder";
            this.appName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.appName.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Handle_Window_Drag);
            //
            // hideonrecordChkBox
            //
            this.hideonrecordChkBox.AutoSize = true;
            this.hideonrecordChkBox.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hideonrecordChkBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.hideonrecordChkBox.Location = new System.Drawing.Point(130, 438);
            this.hideonrecordChkBox.Margin = new System.Windows.Forms.Padding(4);
            this.hideonrecordChkBox.Name = "hideonrecordChkBox";
            this.hideonrecordChkBox.Size = new System.Drawing.Size(110, 17);
            this.hideonrecordChkBox.TabIndex = 5;
            this.hideonrecordChkBox.Text = "Hide on record";
            this.toolTip.SetToolTip(this.hideonrecordChkBox, "Hide to tray on start");
            this.hideonrecordChkBox.UseVisualStyleBackColor = true;
            //
            // countdownChkBox
            //
            this.countdownChkBox.AutoSize = true;
            this.countdownChkBox.Font = new System.Drawing.Font("Consolas", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.countdownChkBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.countdownChkBox.Location = new System.Drawing.Point(22, 438);
            this.countdownChkBox.Margin = new System.Windows.Forms.Padding(4);
            this.countdownChkBox.Name = "countdownChkBox";
            this.countdownChkBox.Size = new System.Drawing.Size(80, 17);
            this.countdownChkBox.TabIndex = 4;
            this.countdownChkBox.Text = "Countdown";
            this.toolTip.SetToolTip(this.countdownChkBox, "3-second delay");
            this.countdownChkBox.UseVisualStyleBackColor = true;
            //
            // recordingTimer
            //
            this.recordingTimer.Interval = 1000;
            this.recordingTimer.Tick += new System.EventHandler(this.RecordingTimer_Tick);
            //
            // appverLbl
            //
            this.appverLbl.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.appverLbl.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.appverLbl.Font = new System.Drawing.Font("Consolas", 7.5F);
            this.appverLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(177)))), ((int)(((byte)(177)))));
            this.appverLbl.Location = new System.Drawing.Point(62, 28);
            this.appverLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.appverLbl.Name = "appverLbl";
            this.appverLbl.Size = new System.Drawing.Size(489, 16);
            this.appverLbl.TabIndex = 19;
            this.appverLbl.Text = "by NaeTech  |  v1.1.0.6";
            this.appverLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.appverLbl.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Handle_Window_Drag);
            //
            // notifyIcon
            //
            this.notifyIcon.ContextMenuStrip = this.contextMenuStrip;
            this.notifyIcon.Icon = ((System.Drawing.Icon)(resources.GetObject("notifyIcon.Icon")));
            this.notifyIcon.Text = "Simple Screen Recorder";
            this.notifyIcon.MouseDoubleClick += new System.Windows.Forms.MouseEventHandler(this.NotifyIcon_MouseDoubleClick);
            //
            // contextMenuStrip
            //
            this.contextMenuStrip.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.contextMenuStrip.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.contextMenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.showCtxMenu,
            this.showRecordingsToolStripMenuItem,
            this.openLastRecordingToolStripMenuItem,
            this.startRecordingToolStripMenuItem,
            this.stopRecordingToolStripMenuItem,
            this.exitCtxMenu});
            this.contextMenuStrip.Name = "contextMenuStrip1";
            this.contextMenuStrip.ShowImageMargin = false;
            this.contextMenuStrip.Size = new System.Drawing.Size(204, 136);
            //
            // showCtxMenu
            //
            this.showCtxMenu.Name = "showCtxMenu";
            this.showCtxMenu.Size = new System.Drawing.Size(203, 22);
            this.showCtxMenu.Text = "Show";
            this.showCtxMenu.Click += new System.EventHandler(this.ShowCtxMenu_Click);
            //
            // showRecordingsToolStripMenuItem
            //
            this.showRecordingsToolStripMenuItem.Name = "showRecordingsToolStripMenuItem";
            this.showRecordingsToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.showRecordingsToolStripMenuItem.Text = "Open Recordings Folder";
            this.showRecordingsToolStripMenuItem.Click += new System.EventHandler(this.ShowRecordingsToolStripMenuItem_Click);
            //
            // openLastRecordingToolStripMenuItem
            //
            this.openLastRecordingToolStripMenuItem.Enabled = false;
            this.openLastRecordingToolStripMenuItem.Name = "openLastRecordingToolStripMenuItem";
            this.openLastRecordingToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.openLastRecordingToolStripMenuItem.Text = "Open Last Recording";
            this.openLastRecordingToolStripMenuItem.Click += new System.EventHandler(this.OpenLastRecordingToolStripMenuItem_Click);
            //
            // startRecordingToolStripMenuItem
            //
            this.startRecordingToolStripMenuItem.Name = "startRecordingToolStripMenuItem";
            this.startRecordingToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.startRecordingToolStripMenuItem.Text = "Start Recording";
            this.startRecordingToolStripMenuItem.Click += new System.EventHandler(this.StartRecordingToolStripMenuItem_Click);
            //
            // stopRecordingToolStripMenuItem
            //
            this.stopRecordingToolStripMenuItem.Enabled = false;
            this.stopRecordingToolStripMenuItem.Name = "stopRecordingToolStripMenuItem";
            this.stopRecordingToolStripMenuItem.Size = new System.Drawing.Size(203, 22);
            this.stopRecordingToolStripMenuItem.Text = "Stop Recording";
            this.stopRecordingToolStripMenuItem.Click += new System.EventHandler(this.StopRecordingToolStripMenuItem_Click);
            //
            // exitCtxMenu
            //
            this.exitCtxMenu.Name = "exitCtxMenu";
            this.exitCtxMenu.Size = new System.Drawing.Size(203, 22);
            this.exitCtxMenu.Text = "Exit";
            this.exitCtxMenu.Click += new System.EventHandler(this.ExitCtxMenu_Click);
            //
            // savePathHeading
            //
            this.savePathHeading.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.savePathHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.savePathHeading.Location = new System.Drawing.Point(20, 340);
            this.savePathHeading.Name = "savePathHeading";
            this.savePathHeading.Size = new System.Drawing.Size(704, 21);
            this.savePathHeading.TabIndex = 3;
            this.savePathHeading.Text = "Save Path";
            this.savePathHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // videoOptionsHeading
            //
            this.videoOptionsHeading.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.videoOptionsHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.videoOptionsHeading.Location = new System.Drawing.Point(20, 99);
            this.videoOptionsHeading.Name = "videoOptionsHeading";
            this.videoOptionsHeading.Size = new System.Drawing.Size(704, 21);
            this.videoOptionsHeading.TabIndex = 0;
            this.videoOptionsHeading.Text = "Video Options";
            this.videoOptionsHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // audioOptionsHeading
            //
            this.audioOptionsHeading.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.audioOptionsHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.audioOptionsHeading.Location = new System.Drawing.Point(20, 15);
            this.audioOptionsHeading.Name = "audioOptionsHeading";
            this.audioOptionsHeading.Size = new System.Drawing.Size(704, 21);
            this.audioOptionsHeading.TabIndex = 8;
            this.audioOptionsHeading.Text = "Audio Options";
            this.audioOptionsHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // topBar
            //
            this.topBar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.topBar.Controls.Add(this.appLogo);
            this.topBar.Controls.Add(this.appName);
            this.topBar.Controls.Add(this.appverLbl);
            this.topBar.Controls.Add(this.themeBtn);
            this.topBar.Controls.Add(this.hideBtn);
            this.topBar.Controls.Add(this.minimizeBtn);
            this.topBar.Controls.Add(this.exitBtn);
            this.topBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBar.Location = new System.Drawing.Point(0, 0);
            this.topBar.Margin = new System.Windows.Forms.Padding(4);
            this.topBar.Name = "topBar";
            this.topBar.Size = new System.Drawing.Size(744, 52);
            this.topBar.TabIndex = 8;
            this.topBar.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Handle_Window_Drag);
            //
            // contentPanel
            //
            this.contentPanel.AutoScroll = true;
            this.contentPanel.AutoScrollMargin = new System.Drawing.Size(0, 9);
            this.contentPanel.Controls.Add(this.videoOptionsHeading);
            this.contentPanel.Controls.Add(this.videoOptionsSection);
            this.contentPanel.Controls.Add(this.recordingOutputHeading);
            this.contentPanel.Controls.Add(this.recordingOutputSection);
            this.contentPanel.Controls.Add(this.savePathHeading);
            this.contentPanel.Controls.Add(this.savePathSection);
            this.contentPanel.Controls.Add(this.countdownChkBox);
            this.contentPanel.Controls.Add(this.hideonrecordChkBox);
            this.contentPanel.Controls.Add(this.statusSection);
            this.contentPanel.Controls.Add(this.btnStart);
            this.contentPanel.Controls.Add(this.btnStop);
            this.contentPanel.Controls.Add(this.audioOptionsHeading);
            this.contentPanel.Controls.Add(this.audioOptionsSection);
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.Location = new System.Drawing.Point(0, 52);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(744, 532);
            this.contentPanel.TabIndex = 0;
            //
            // recordingOutputHeading
            //
            this.recordingOutputHeading.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.recordingOutputHeading.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(200)))), ((int)(((byte)(200)))), ((int)(((byte)(200)))));
            this.recordingOutputHeading.Location = new System.Drawing.Point(20, 224);
            this.recordingOutputHeading.Name = "recordingOutputHeading";
            this.recordingOutputHeading.Size = new System.Drawing.Size(704, 21);
            this.recordingOutputHeading.TabIndex = 2;
            this.recordingOutputHeading.Text = "Recording Output";
            this.recordingOutputHeading.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // videoOptionsSection
            //
            this.videoOptionsSection.AccessibleName = "Video Options";
            this.videoOptionsSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(39)))));
            this.videoOptionsSection.Controls.Add(this.areaStatusLabel);
            this.videoOptionsSection.Controls.Add(this.lblQualityValue);
            this.videoOptionsSection.Controls.Add(this.comboBoxMonitor);
            this.videoOptionsSection.Controls.Add(this.cbrCheck);
            this.videoOptionsSection.Controls.Add(this.btnClearArea);
            this.videoOptionsSection.Controls.Add(this.btnSelectArea);
            this.videoOptionsSection.Controls.Add(this.vbrCheck);
            this.videoOptionsSection.Controls.Add(this.trackBarQuality);
            this.videoOptionsSection.Controls.Add(this.dspLbl);
            this.videoOptionsSection.Controls.Add(this.fpsLbl);
            this.videoOptionsSection.Controls.Add(this.comboBoxFps);
            this.videoOptionsSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.videoOptionsSection.Location = new System.Drawing.Point(20, 123);
            this.videoOptionsSection.Margin = new System.Windows.Forms.Padding(4);
            this.videoOptionsSection.Name = "videoOptionsSection";
            this.videoOptionsSection.Padding = new System.Windows.Forms.Padding(4);
            this.videoOptionsSection.Size = new System.Drawing.Size(704, 89);
            this.videoOptionsSection.TabIndex = 1;
            this.videoOptionsSection.TabStop = false;
            //
            // areaStatusLabel
            //
            this.areaStatusLabel.AutoEllipsis = true;
            this.areaStatusLabel.Font = new System.Drawing.Font("Consolas", 8F);
            this.areaStatusLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(177)))), ((int)(((byte)(177)))));
            this.areaStatusLabel.Location = new System.Drawing.Point(529, 12);
            this.areaStatusLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.areaStatusLabel.Name = "areaStatusLabel";
            this.areaStatusLabel.Size = new System.Drawing.Size(159, 28);
            this.areaStatusLabel.TabIndex = 29;
            this.areaStatusLabel.Text = "Area: Full Display";
            this.areaStatusLabel.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // lblQualityValue
            //
            this.lblQualityValue.AutoEllipsis = true;
            this.lblQualityValue.Font = new System.Drawing.Font("Consolas", 8F);
            this.lblQualityValue.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(177)))), ((int)(((byte)(177)))));
            this.lblQualityValue.Location = new System.Drawing.Point(476, 57);
            this.lblQualityValue.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblQualityValue.Name = "lblQualityValue";
            this.lblQualityValue.Size = new System.Drawing.Size(212, 16);
            this.lblQualityValue.TabIndex = 9;
            this.lblQualityValue.Text = "Quality: Level 6 (70%)";
            this.lblQualityValue.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // comboBoxMonitor
            //
            this.comboBoxMonitor.AccessibleName = "Display";
            this.comboBoxMonitor.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxMonitor.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxMonitor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMonitor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxMonitor.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.comboBoxMonitor.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.comboBoxMonitor.ItemHeight = 22;
            this.comboBoxMonitor.Location = new System.Drawing.Point(112, 12);
            this.comboBoxMonitor.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxMonitor.Name = "comboBoxMonitor";
            this.comboBoxMonitor.Size = new System.Drawing.Size(228, 28);
            this.comboBoxMonitor.TabIndex = 0;
            this.toolTip.SetToolTip(this.comboBoxMonitor, "Used when no area is selected");
            //
            // cbrCheck
            //
            this.cbrCheck.AccessibleName = "Constant bitrate";
            this.cbrCheck.AutoSize = true;
            this.cbrCheck.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbrCheck.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.cbrCheck.Location = new System.Drawing.Point(284, 54);
            this.cbrCheck.Margin = new System.Windows.Forms.Padding(4);
            this.cbrCheck.Name = "cbrCheck";
            this.cbrCheck.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cbrCheck.Size = new System.Drawing.Size(47, 18);
            this.cbrCheck.TabIndex = 5;
            this.cbrCheck.Text = "CBR";
            this.cbrCheck.UseVisualStyleBackColor = true;
            //
            // btnClearArea
            //
            this.btnClearArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnClearArea.Enabled = false;
            this.btnClearArea.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(73)))), ((int)(((byte)(73)))));
            this.btnClearArea.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.btnClearArea.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnClearArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClearArea.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.btnClearArea.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.btnClearArea.Location = new System.Drawing.Point(463, 12);
            this.btnClearArea.Margin = new System.Windows.Forms.Padding(4);
            this.btnClearArea.Name = "btnClearArea";
            this.btnClearArea.Size = new System.Drawing.Size(58, 28);
            this.btnClearArea.TabIndex = 2;
            this.btnClearArea.Text = "Clear";
            this.btnClearArea.UseVisualStyleBackColor = false;
            this.btnClearArea.Click += new System.EventHandler(this.BtnClearArea_Click);
            //
            // btnSelectArea
            //
            this.btnSelectArea.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnSelectArea.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(73)))), ((int)(((byte)(73)))));
            this.btnSelectArea.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.btnSelectArea.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnSelectArea.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSelectArea.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.btnSelectArea.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.btnSelectArea.Location = new System.Drawing.Point(351, 12);
            this.btnSelectArea.Margin = new System.Windows.Forms.Padding(4);
            this.btnSelectArea.Name = "btnSelectArea";
            this.btnSelectArea.Size = new System.Drawing.Size(100, 28);
            this.btnSelectArea.TabIndex = 1;
            this.btnSelectArea.Text = "Select Area";
            this.btnSelectArea.UseVisualStyleBackColor = false;
            this.btnSelectArea.Click += new System.EventHandler(this.BtnSelectArea_Click);
            //
            // vbrCheck
            //
            this.vbrCheck.AccessibleName = "Variable bitrate";
            this.vbrCheck.AutoSize = true;
            this.vbrCheck.Checked = true;
            this.vbrCheck.CheckState = System.Windows.Forms.CheckState.Checked;
            this.vbrCheck.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.vbrCheck.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.vbrCheck.Location = new System.Drawing.Point(222, 54);
            this.vbrCheck.Margin = new System.Windows.Forms.Padding(4);
            this.vbrCheck.Name = "vbrCheck";
            this.vbrCheck.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.vbrCheck.Size = new System.Drawing.Size(47, 18);
            this.vbrCheck.TabIndex = 4;
            this.vbrCheck.Text = "VBR";
            this.vbrCheck.UseVisualStyleBackColor = true;
            //
            // trackBarQuality
            //
            this.trackBarQuality.AccessibleName = "Recording quality";
            this.trackBarQuality.AutoSize = false;
            this.trackBarQuality.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(39)))));
            this.trackBarQuality.LargeChange = 1;
            this.trackBarQuality.Location = new System.Drawing.Point(345, 54);
            this.trackBarQuality.Margin = new System.Windows.Forms.Padding(4);
            this.trackBarQuality.Minimum = 1;
            this.trackBarQuality.Name = "trackBarQuality";
            this.trackBarQuality.Size = new System.Drawing.Size(125, 23);
            this.trackBarQuality.TabIndex = 6;
            this.trackBarQuality.TickStyle = System.Windows.Forms.TickStyle.None;
            this.toolTip.SetToolTip(this.trackBarQuality, "CBR sets bitrate. VBR sets quality.");
            this.trackBarQuality.Value = 6;
            //
            // dspLbl
            //
            this.dspLbl.Font = new System.Drawing.Font("Consolas", 8F);
            this.dspLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.dspLbl.Location = new System.Drawing.Point(16, 12);
            this.dspLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.dspLbl.Name = "dspLbl";
            this.dspLbl.Size = new System.Drawing.Size(88, 28);
            this.dspLbl.TabIndex = 22;
            this.dspLbl.Text = "Display:";
            this.dspLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // fpsLbl
            //
            this.fpsLbl.Font = new System.Drawing.Font("Consolas", 8F);
            this.fpsLbl.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.fpsLbl.Location = new System.Drawing.Point(16, 49);
            this.fpsLbl.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.fpsLbl.Name = "fpsLbl";
            this.fpsLbl.Size = new System.Drawing.Size(88, 28);
            this.fpsLbl.TabIndex = 18;
            this.fpsLbl.Text = "FPS:";
            this.fpsLbl.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // comboBoxFps
            //
            this.comboBoxFps.AccessibleName = "Frame rate";
            this.comboBoxFps.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxFps.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxFps.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFps.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxFps.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.comboBoxFps.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.comboBoxFps.FormattingEnabled = true;
            this.comboBoxFps.ItemHeight = 22;
            this.comboBoxFps.Items.AddRange(new object[] {
            "15 FPS",
            "30 FPS",
            "60 FPS",
            "120 FPS"});
            this.comboBoxFps.Location = new System.Drawing.Point(112, 49);
            this.comboBoxFps.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxFps.Name = "comboBoxFps";
            this.comboBoxFps.Size = new System.Drawing.Size(96, 28);
            this.comboBoxFps.TabIndex = 3;
            //
            // recordingOutputSection
            //
            this.recordingOutputSection.AccessibleName = "Recording Output";
            this.recordingOutputSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(39)))));
            this.recordingOutputSection.Controls.Add(this.codecLabel);
            this.recordingOutputSection.Controls.Add(this.comboBoxCodec);
            this.recordingOutputSection.Controls.Add(this.encoderLabel);
            this.recordingOutputSection.Controls.Add(this.comboBoxEncoder);
            this.recordingOutputSection.Controls.Add(this.fileFormatLabel);
            this.recordingOutputSection.Controls.Add(this.comboBoxFileFormat);
            this.recordingOutputSection.Controls.Add(this.resolutionLabel);
            this.recordingOutputSection.Controls.Add(this.comboBoxResolution);
            this.recordingOutputSection.Controls.Add(this.outputResolutionLabel);
            this.recordingOutputSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.recordingOutputSection.Location = new System.Drawing.Point(20, 248);
            this.recordingOutputSection.Name = "recordingOutputSection";
            this.recordingOutputSection.Size = new System.Drawing.Size(704, 80);
            this.recordingOutputSection.TabIndex = 2;
            this.recordingOutputSection.TabStop = false;
            //
            // codecLabel
            //
            this.codecLabel.AutoSize = true;
            this.codecLabel.Font = new System.Drawing.Font("Consolas", 8F);
            this.codecLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.codecLabel.Location = new System.Drawing.Point(16, 16);
            this.codecLabel.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.codecLabel.Name = "codecLabel";
            this.codecLabel.Size = new System.Drawing.Size(37, 13);
            this.codecLabel.TabIndex = 23;
            this.codecLabel.Text = "Codec";
            //
            // comboBoxCodec
            //
            this.comboBoxCodec.AccessibleName = "Codec";
            this.comboBoxCodec.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxCodec.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxCodec.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxCodec.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxCodec.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.comboBoxCodec.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.comboBoxCodec.ItemHeight = 22;
            this.comboBoxCodec.Items.AddRange(new object[] {
            "H.264 (AVC)",
            "H.265 (HEVC)"});
            this.comboBoxCodec.Location = new System.Drawing.Point(16, 35);
            this.comboBoxCodec.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxCodec.Name = "comboBoxCodec";
            this.comboBoxCodec.Size = new System.Drawing.Size(128, 28);
            this.comboBoxCodec.TabIndex = 0;
            this.toolTip.SetToolTip(this.comboBoxCodec, "H.265 requires a compatible encoder");
            //
            // encoderLabel
            //
            this.encoderLabel.AutoSize = true;
            this.encoderLabel.Font = new System.Drawing.Font("Consolas", 8F);
            this.encoderLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.encoderLabel.Location = new System.Drawing.Point(152, 16);
            this.encoderLabel.Name = "encoderLabel";
            this.encoderLabel.Size = new System.Drawing.Size(49, 13);
            this.encoderLabel.TabIndex = 1;
            this.encoderLabel.Text = "Encoder";
            //
            // comboBoxEncoder
            //
            this.comboBoxEncoder.AccessibleName = "Encoder";
            this.comboBoxEncoder.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxEncoder.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxEncoder.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxEncoder.DropDownWidth = 360;
            this.comboBoxEncoder.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxEncoder.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.comboBoxEncoder.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.comboBoxEncoder.ItemHeight = 22;
            this.comboBoxEncoder.Location = new System.Drawing.Point(152, 35);
            this.comboBoxEncoder.Name = "comboBoxEncoder";
            this.comboBoxEncoder.Size = new System.Drawing.Size(258, 28);
            this.comboBoxEncoder.TabIndex = 1;
            //
            // fileFormatLabel
            //
            this.fileFormatLabel.AutoSize = true;
            this.fileFormatLabel.Font = new System.Drawing.Font("Consolas", 8F);
            this.fileFormatLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.fileFormatLabel.Location = new System.Drawing.Point(418, 16);
            this.fileFormatLabel.Name = "fileFormatLabel";
            this.fileFormatLabel.Size = new System.Drawing.Size(73, 13);
            this.fileFormatLabel.TabIndex = 2;
            this.fileFormatLabel.Text = "File Format";
            //
            // comboBoxFileFormat
            //
            this.comboBoxFileFormat.AccessibleName = "File format";
            this.comboBoxFileFormat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxFileFormat.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxFileFormat.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxFileFormat.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxFileFormat.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.comboBoxFileFormat.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.comboBoxFileFormat.ItemHeight = 22;
            this.comboBoxFileFormat.Location = new System.Drawing.Point(418, 35);
            this.comboBoxFileFormat.Name = "comboBoxFileFormat";
            this.comboBoxFileFormat.Size = new System.Drawing.Size(142, 28);
            this.comboBoxFileFormat.TabIndex = 2;
            //
            // resolutionLabel
            //
            this.resolutionLabel.AutoSize = true;
            this.resolutionLabel.Font = new System.Drawing.Font("Consolas", 8F);
            this.resolutionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.resolutionLabel.Location = new System.Drawing.Point(568, 16);
            this.resolutionLabel.Name = "resolutionLabel";
            this.resolutionLabel.Size = new System.Drawing.Size(67, 13);
            this.resolutionLabel.TabIndex = 3;
            this.resolutionLabel.Text = "Resolution";
            //
            // comboBoxResolution
            //
            this.comboBoxResolution.AccessibleName = "Resolution";
            this.comboBoxResolution.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxResolution.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxResolution.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxResolution.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxResolution.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.comboBoxResolution.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.comboBoxResolution.ItemHeight = 22;
            this.comboBoxResolution.Location = new System.Drawing.Point(568, 35);
            this.comboBoxResolution.Name = "comboBoxResolution";
            this.comboBoxResolution.Size = new System.Drawing.Size(120, 28);
            this.comboBoxResolution.TabIndex = 3;
            //
            // outputResolutionLabel
            //
            this.outputResolutionLabel.Font = new System.Drawing.Font("Consolas", 6.5F);
            this.outputResolutionLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(177)))), ((int)(((byte)(177)))));
            this.outputResolutionLabel.Location = new System.Drawing.Point(568, 64);
            this.outputResolutionLabel.Name = "outputResolutionLabel";
            this.outputResolutionLabel.Size = new System.Drawing.Size(120, 14);
            this.outputResolutionLabel.TabIndex = 4;
            this.outputResolutionLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // savePathSection
            //
            this.savePathSection.AccessibleName = "Save Path";
            this.savePathSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(39)))));
            this.savePathSection.Controls.Add(this.showPath);
            this.savePathSection.Controls.Add(this.pathField);
            this.savePathSection.Controls.Add(this.btnBrowse);
            this.savePathSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.savePathSection.Location = new System.Drawing.Point(20, 364);
            this.savePathSection.Margin = new System.Windows.Forms.Padding(4);
            this.savePathSection.Name = "savePathSection";
            this.savePathSection.Padding = new System.Windows.Forms.Padding(4);
            this.savePathSection.Size = new System.Drawing.Size(704, 50);
            this.savePathSection.TabIndex = 3;
            this.savePathSection.TabStop = false;
            //
            // showPath
            //
            this.showPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.showPath.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(73)))), ((int)(((byte)(73)))));
            this.showPath.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.showPath.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.showPath.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.showPath.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.showPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.showPath.Location = new System.Drawing.Point(588, 10);
            this.showPath.Margin = new System.Windows.Forms.Padding(4);
            this.showPath.Name = "showPath";
            this.showPath.Size = new System.Drawing.Size(100, 30);
            this.showPath.TabIndex = 2;
            this.showPath.Text = "Open Folder";
            this.showPath.UseVisualStyleBackColor = false;
            this.showPath.Click += new System.EventHandler(this.ShowPath_Click);
            //
            // pathField
            //
            this.pathField.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.pathField.Controls.Add(this.txtPath);
            this.pathField.Location = new System.Drawing.Point(16, 10);
            this.pathField.Name = "pathField";
            this.pathField.Size = new System.Drawing.Size(454, 30);
            this.pathField.TabIndex = 0;
            this.pathField.TabStop = false;
            //
            // txtPath
            //
            this.txtPath.AccessibleName = "Recording folder";
            this.txtPath.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(38)))), ((int)(((byte)(38)))));
            this.txtPath.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.txtPath.Font = new System.Drawing.Font("Consolas", 9F);
            this.txtPath.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.txtPath.Location = new System.Drawing.Point(10, 7);
            this.txtPath.Margin = new System.Windows.Forms.Padding(4);
            this.txtPath.Name = "txtPath";
            this.txtPath.ReadOnly = true;
            this.txtPath.Size = new System.Drawing.Size(437, 15);
            this.txtPath.TabIndex = 0;
            //
            // btnBrowse
            //
            this.btnBrowse.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnBrowse.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(73)))), ((int)(((byte)(73)))));
            this.btnBrowse.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.btnBrowse.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnBrowse.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowse.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.btnBrowse.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.btnBrowse.Location = new System.Drawing.Point(482, 10);
            this.btnBrowse.Margin = new System.Windows.Forms.Padding(4);
            this.btnBrowse.Name = "btnBrowse";
            this.btnBrowse.Size = new System.Drawing.Size(94, 30);
            this.btnBrowse.TabIndex = 1;
            this.btnBrowse.Text = "Browse…";
            this.btnBrowse.UseVisualStyleBackColor = false;
            this.btnBrowse.Click += new System.EventHandler(this.BtnBrowse_Click);
            //
            // statusSection
            //
            this.statusSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.statusSection.Controls.Add(this.lblStatus);
            this.statusSection.Controls.Add(this.lblRecordingTimer);
            this.statusSection.Location = new System.Drawing.Point(20, 477);
            this.statusSection.Name = "statusSection";
            this.statusSection.Size = new System.Drawing.Size(704, 33);
            this.statusSection.TabIndex = 6;
            this.statusSection.TabStop = false;
            this.statusSection.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Handle_Window_Drag);
            //
            // lblStatus
            //
            this.lblStatus.AutoEllipsis = true;
            this.lblStatus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.lblStatus.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblStatus.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.lblStatus.Location = new System.Drawing.Point(16, 1);
            this.lblStatus.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(548, 30);
            this.lblStatus.TabIndex = 7;
            this.lblStatus.Text = "Status: Idle";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.lblStatus.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Handle_Window_Drag);
            //
            // lblRecordingTimer
            //
            this.lblRecordingTimer.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(37)))), ((int)(((byte)(37)))));
            this.lblRecordingTimer.Font = new System.Drawing.Font("Consolas", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblRecordingTimer.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(177)))), ((int)(((byte)(177)))), ((int)(((byte)(177)))));
            this.lblRecordingTimer.Location = new System.Drawing.Point(576, 1);
            this.lblRecordingTimer.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblRecordingTimer.Name = "lblRecordingTimer";
            this.lblRecordingTimer.Size = new System.Drawing.Size(112, 30);
            this.lblRecordingTimer.TabIndex = 26;
            this.lblRecordingTimer.Text = "00:00:00";
            this.lblRecordingTimer.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            //
            // btnStart
            //
            this.btnStart.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(96)))), ((int)(((byte)(205)))), ((int)(((byte)(255)))));
            this.btnStart.FlatAppearance.BorderSize = 0;
            this.btnStart.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(84)))), ((int)(((byte)(180)))), ((int)(((byte)(226)))));
            this.btnStart.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(124)))), ((int)(((byte)(216)))), ((int)(((byte)(255)))));
            this.btnStart.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStart.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnStart.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(17)))), ((int)(((byte)(26)))), ((int)(((byte)(34)))));
            this.btnStart.Location = new System.Drawing.Point(508, 428);
            this.btnStart.Margin = new System.Windows.Forms.Padding(4);
            this.btnStart.Name = "btnStart";
            this.btnStart.Size = new System.Drawing.Size(216, 36);
            this.btnStart.TabIndex = 7;
            this.btnStart.Text = "Start recording (F9)";
            this.btnStart.UseVisualStyleBackColor = false;
            this.btnStart.Click += new System.EventHandler(this.BtnStart_Click);
            //
            // btnStop
            //
            this.btnStop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(50)))), ((int)(((byte)(50)))), ((int)(((byte)(50)))));
            this.btnStop.Enabled = false;
            this.btnStop.FlatAppearance.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(73)))), ((int)(((byte)(73)))), ((int)(((byte)(73)))));
            this.btnStop.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.btnStop.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.btnStop.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStop.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Bold);
            this.btnStop.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.btnStop.Location = new System.Drawing.Point(280, 428);
            this.btnStop.Margin = new System.Windows.Forms.Padding(4);
            this.btnStop.Name = "btnStop";
            this.btnStop.Size = new System.Drawing.Size(216, 36);
            this.btnStop.TabIndex = 6;
            this.btnStop.Text = "Stop recording (F10)";
            this.btnStop.UseVisualStyleBackColor = false;
            this.btnStop.Click += new System.EventHandler(this.BtnStop_Click);
            //
            // audioOptionsSection
            //
            this.audioOptionsSection.AccessibleName = "Audio Options";
            this.audioOptionsSection.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(39)))), ((int)(((byte)(39)))));
            this.audioOptionsSection.Controls.Add(this.cbRecordSystemAudio);
            this.audioOptionsSection.Controls.Add(this.labelMic);
            this.audioOptionsSection.Controls.Add(this.comboBoxMic);
            this.audioOptionsSection.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.audioOptionsSection.Location = new System.Drawing.Point(20, 39);
            this.audioOptionsSection.Margin = new System.Windows.Forms.Padding(4);
            this.audioOptionsSection.Name = "audioOptionsSection";
            this.audioOptionsSection.Padding = new System.Windows.Forms.Padding(4);
            this.audioOptionsSection.Size = new System.Drawing.Size(704, 48);
            this.audioOptionsSection.TabIndex = 0;
            this.audioOptionsSection.TabStop = false;
            //
            // cbRecordSystemAudio
            //
            this.cbRecordSystemAudio.AutoSize = true;
            this.cbRecordSystemAudio.Checked = true;
            this.cbRecordSystemAudio.CheckState = System.Windows.Forms.CheckState.Checked;
            this.cbRecordSystemAudio.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cbRecordSystemAudio.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.cbRecordSystemAudio.Location = new System.Drawing.Point(571, 15);
            this.cbRecordSystemAudio.Margin = new System.Windows.Forms.Padding(4);
            this.cbRecordSystemAudio.Name = "cbRecordSystemAudio";
            this.cbRecordSystemAudio.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.cbRecordSystemAudio.Size = new System.Drawing.Size(117, 18);
            this.cbRecordSystemAudio.TabIndex = 1;
            this.cbRecordSystemAudio.Text = "Windows Audio";
            this.cbRecordSystemAudio.UseVisualStyleBackColor = true;
            //
            // labelMic
            //
            this.labelMic.Font = new System.Drawing.Font("Consolas", 8F);
            this.labelMic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.labelMic.Location = new System.Drawing.Point(16, 10);
            this.labelMic.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.labelMic.Name = "labelMic";
            this.labelMic.Size = new System.Drawing.Size(92, 28);
            this.labelMic.TabIndex = 0;
            this.labelMic.Text = "Microphone:";
            this.labelMic.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // comboBoxMic
            //
            this.comboBoxMic.AccessibleName = "Microphone";
            this.comboBoxMic.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.comboBoxMic.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.comboBoxMic.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.comboBoxMic.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.comboBoxMic.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.comboBoxMic.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.comboBoxMic.ItemHeight = 22;
            this.comboBoxMic.Location = new System.Drawing.Point(112, 10);
            this.comboBoxMic.Margin = new System.Windows.Forms.Padding(4);
            this.comboBoxMic.Name = "comboBoxMic";
            this.comboBoxMic.Size = new System.Drawing.Size(424, 28);
            this.comboBoxMic.TabIndex = 0;
            //
            // themeBtn
            //
            this.themeBtn.AccessibleName = "Switch to light theme";
            this.themeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.themeBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.themeBtn.FlatAppearance.BorderSize = 0;
            this.themeBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.themeBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.themeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.themeBtn.Font = new System.Drawing.Font("Segoe UI Symbol", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.themeBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.themeBtn.Location = new System.Drawing.Point(566, 6);
            this.themeBtn.Name = "themeBtn";
            this.themeBtn.Size = new System.Drawing.Size(40, 40);
            this.themeBtn.TabIndex = 3;
            this.themeBtn.Text = "☀";
            this.toolTip.SetToolTip(this.themeBtn, "Switch to light theme");
            this.themeBtn.UseVisualStyleBackColor = false;
            this.themeBtn.Click += new System.EventHandler(this.ThemeBtn_Click);
            //
            // hideBtn
            //
            this.hideBtn.AccessibleName = "Hide to tray";
            this.hideBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.hideBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.hideBtn.FlatAppearance.BorderSize = 0;
            this.hideBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.hideBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.hideBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.hideBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.hideBtn.Image = global::SimpleScreenRecorder.Properties.Resources.HideToTray;
            this.hideBtn.Location = new System.Drawing.Point(609, 6);
            this.hideBtn.Margin = new System.Windows.Forms.Padding(4);
            this.hideBtn.Name = "hideBtn";
            this.hideBtn.Size = new System.Drawing.Size(40, 40);
            this.hideBtn.TabIndex = 4;
            this.toolTip.SetToolTip(this.hideBtn, "Hide to tray");
            this.hideBtn.UseVisualStyleBackColor = false;
            this.hideBtn.Click += new System.EventHandler(this.HideBtn_Click);
            //
            // minimizeBtn
            //
            this.minimizeBtn.AccessibleName = "Minimize";
            this.minimizeBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.minimizeBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.minimizeBtn.FlatAppearance.BorderSize = 0;
            this.minimizeBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(67)))), ((int)(((byte)(67)))), ((int)(((byte)(67)))));
            this.minimizeBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(60)))), ((int)(((byte)(60)))));
            this.minimizeBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.minimizeBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.minimizeBtn.Image = global::SimpleScreenRecorder.Properties.Resources.Minimize;
            this.minimizeBtn.Location = new System.Drawing.Point(652, 6);
            this.minimizeBtn.Margin = new System.Windows.Forms.Padding(4);
            this.minimizeBtn.Name = "minimizeBtn";
            this.minimizeBtn.Size = new System.Drawing.Size(40, 40);
            this.minimizeBtn.TabIndex = 5;
            this.toolTip.SetToolTip(this.minimizeBtn, "Minimize to taskbar and tray");
            this.minimizeBtn.UseVisualStyleBackColor = false;
            this.minimizeBtn.Click += new System.EventHandler(this.MinimizeBtn_Click);
            //
            // exitBtn
            //
            this.exitBtn.AccessibleName = "Exit";
            this.exitBtn.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.exitBtn.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(37)))), ((int)(((byte)(39)))), ((int)(((byte)(42)))));
            this.exitBtn.FlatAppearance.BorderSize = 0;
            this.exitBtn.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(41)))), ((int)(((byte)(58)))));
            this.exitBtn.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(170)))), ((int)(((byte)(52)))), ((int)(((byte)(70)))));
            this.exitBtn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.exitBtn.Font = new System.Drawing.Font("Segoe UI Symbol", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.exitBtn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(245)))), ((int)(((byte)(245)))), ((int)(((byte)(245)))));
            this.exitBtn.Location = new System.Drawing.Point(695, 6);
            this.exitBtn.Margin = new System.Windows.Forms.Padding(4);
            this.exitBtn.Name = "exitBtn";
            this.exitBtn.Size = new System.Drawing.Size(40, 40);
            this.exitBtn.TabIndex = 6;
            this.exitBtn.Text = "🗙";
            this.toolTip.SetToolTip(this.exitBtn, "Exit");
            this.exitBtn.UseVisualStyleBackColor = false;
            this.exitBtn.Click += new System.EventHandler(this.ExitBtn_Click);
            //
            // ScreenRecorder
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.AutoSizeMode = System.Windows.Forms.AutoSizeMode.GrowAndShrink;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(31)))), ((int)(((byte)(31)))));
            this.ClientSize = new System.Drawing.Size(744, 584);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.topBar);
            this.DoubleBuffered = true;
            this.Font = new System.Drawing.Font("Consolas", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.KeyPreview = true;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.MaximizeBox = false;
            this.Name = "ScreenRecorder";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Screen Recorder by NaeTech";
            this.MouseDown += new System.Windows.Forms.MouseEventHandler(this.Handle_Window_Drag);
            ((System.ComponentModel.ISupportInitialize)(this.appLogo)).EndInit();
            this.contextMenuStrip.ResumeLayout(false);
            this.topBar.ResumeLayout(false);
            this.contentPanel.ResumeLayout(false);
            this.contentPanel.PerformLayout();
            this.videoOptionsSection.ResumeLayout(false);
            this.videoOptionsSection.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarQuality)).EndInit();
            this.recordingOutputSection.ResumeLayout(false);
            this.recordingOutputSection.PerformLayout();
            this.savePathSection.ResumeLayout(false);
            this.pathField.ResumeLayout(false);
            this.pathField.PerformLayout();
            this.statusSection.ResumeLayout(false);
            this.audioOptionsSection.ResumeLayout(false);
            this.audioOptionsSection.PerformLayout();
            this.ResumeLayout(false);

        }

        private System.Windows.Forms.TrackBar trackBarQuality;
        private System.Windows.Forms.Label lblQualityValue;
        private global::SimpleScreenRecorder.FluentButton exitBtn;
        private global::SimpleScreenRecorder.FluentButton hideBtn;
        private global::SimpleScreenRecorder.FluentButton minimizeBtn;
        private System.Windows.Forms.PictureBox appLogo;
        private System.Windows.Forms.Label appName;
        private System.Windows.Forms.CheckBox cbRecordSystemAudio;
        private System.Windows.Forms.ToolTip toolTip;
        private global::SimpleScreenRecorder.FluentChoiceBox comboBoxFps;
        private System.Windows.Forms.Label fpsLbl;
        private System.Windows.Forms.Label appverLbl;
        private System.Windows.Forms.NotifyIcon notifyIcon;
        private System.Windows.Forms.CheckBox hideonrecordChkBox;
        private System.Windows.Forms.CheckBox countdownChkBox;
        private System.Windows.Forms.Label dspLbl;
        private System.Windows.Forms.Label savePathHeading;
        private global::SimpleScreenRecorder.FluentSection savePathSection;
        private global::SimpleScreenRecorder.FluentSection pathField;
        private global::SimpleScreenRecorder.FluentSection statusSection;
        private System.Windows.Forms.Label videoOptionsHeading;
        private global::SimpleScreenRecorder.FluentSection videoOptionsSection;
        private global::SimpleScreenRecorder.FluentChoiceBox comboBoxCodec;
        private System.Windows.Forms.Label codecLabel;
        private System.Windows.Forms.Label audioOptionsHeading;
        private global::SimpleScreenRecorder.FluentSection audioOptionsSection;
        private System.Windows.Forms.CheckBox vbrCheck;
        private System.Windows.Forms.CheckBox cbrCheck;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem showCtxMenu;
        private System.Windows.Forms.ToolStripMenuItem exitCtxMenu;
        private System.Windows.Forms.ToolStripMenuItem startRecordingToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem stopRecordingToolStripMenuItem;
        private global::SimpleScreenRecorder.FluentChoiceBox comboBoxMonitor;
        private System.Windows.Forms.ToolStripMenuItem showRecordingsToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem openLastRecordingToolStripMenuItem;
        private global::SimpleScreenRecorder.FluentButton showPath;
        private System.Windows.Forms.Panel topBar;
        private System.Windows.Forms.Panel contentPanel;
        private System.Windows.Forms.Timer recordingTimer;
        private System.Windows.Forms.Label lblRecordingTimer;
        private System.Windows.Forms.Label areaStatusLabel;
        private global::SimpleScreenRecorder.FluentButton themeBtn;
        private System.Windows.Forms.Label recordingOutputHeading;
        private global::SimpleScreenRecorder.FluentSection recordingOutputSection;
        private global::SimpleScreenRecorder.FluentChoiceBox comboBoxEncoder;
        private global::SimpleScreenRecorder.FluentChoiceBox comboBoxFileFormat;
        private global::SimpleScreenRecorder.FluentChoiceBox comboBoxResolution;
        private System.Windows.Forms.Label encoderLabel;
        private System.Windows.Forms.Label fileFormatLabel;
        private System.Windows.Forms.Label resolutionLabel;
        private System.Windows.Forms.Label outputResolutionLabel;
    }
}
