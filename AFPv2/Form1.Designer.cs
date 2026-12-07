namespace AFPv2
{
    partial class Form1
    {
        /// <summary>
        /// 必要なデザイナー変数です。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 使用中のリソースをすべてクリーンアップします。
        /// </summary>
        /// <param name="disposing">マネージド リソースを破棄する場合は true を指定し、その他の場合は false を指定します。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows フォーム デザイナーで生成されたコード

        /// <summary>
        /// デザイナー サポートに必要なメソッドです。このメソッドの内容を
        /// コード エディターで変更しないでください。
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.ObsStart = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.richTextBox1 = new System.Windows.Forms.RichTextBox();
            this.pictureBoxLoupe = new System.Windows.Forms.PictureBox();
            this.timerMTmonSend = new System.Windows.Forms.Timer(this.components);
            this.timerSaveTimeOver = new System.Windows.Forms.Timer(this.components);
            this.ObsEndButton = new System.Windows.Forms.Button();
            this.ShowButton = new System.Windows.Forms.Button();
            this.CloseButton = new System.Windows.Forms.Button();
            this.buttonSave = new System.Windows.Forms.Button();
            this.timerDisplay = new System.Windows.Forms.Timer(this.components);
            this.timerSave = new System.Windows.Forms.Timer(this.components);
            this.ButtonSaveEnd = new System.Windows.Forms.Button();
            this.numericUpDownStarMin = new System.Windows.Forms.NumericUpDown();
            this.timerSavePost = new System.Windows.Forms.Timer(this.components);
            this.checkBoxObsAuto = new System.Windows.Forms.CheckBox();
            this.timerWaitShutdown = new System.Windows.Forms.Timer(this.components);
            this.checkBoxDispAvg = new System.Windows.Forms.CheckBox();
            this.label_X2Y2 = new System.Windows.Forms.Label();
            this.statusStrip1 = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabelFramerate = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelExposure = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelID = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelFailed = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelGain = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolStripStatusLabelTemp = new System.Windows.Forms.ToolStripStatusLabel();
            this.buttonMove = new System.Windows.Forms.Button();
            this.numericUpDown_daz = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown_dalt = new System.Windows.Forms.NumericUpDown();
            this.checkBox_DispMode = new System.Windows.Forms.CheckBox();
            this.numericUpDownStarCount = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownRoll = new System.Windows.Forms.NumericUpDown();
            this.labelRoll = new System.Windows.Forms.Label();
            this.numericUpDownTiltX = new System.Windows.Forms.NumericUpDown();
            this.labelTiltX = new System.Windows.Forms.Label();
            this.numericUpDownTiltY = new System.Windows.Forms.NumericUpDown();
            this.labelTiltY = new System.Windows.Forms.Label();
            this.button_mask = new System.Windows.Forms.Button();
            this.button_test = new System.Windows.Forms.Button();
            this.timerObsOnOff = new System.Windows.Forms.Timer(this.components);
            this.buttonUserSetLoad = new System.Windows.Forms.Button();
            this.buttonDetectFromVideo = new System.Windows.Forms.Button();
            this.checkBoxLoupe = new System.Windows.Forms.CheckBox();
            this.numericUpDownLoupeZoom = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownLoupeSize = new System.Windows.Forms.NumericUpDown();
            this.labelDetBin = new System.Windows.Forms.Label();
            this.numericUpDownDetBin = new System.Windows.Forms.NumericUpDown();
            this.labelDetThreshK = new System.Windows.Forms.Label();
            this.numericUpDownDetThreshK = new System.Windows.Forms.NumericUpDown();
            this.labelDetMinTh = new System.Windows.Forms.Label();
            this.numericUpDownDetMinTh = new System.Windows.Forms.NumericUpDown();
            this.labelDetMinArea = new System.Windows.Forms.Label();
            this.numericUpDownDetMinArea = new System.Windows.Forms.NumericUpDown();
            this.labelDetDilate = new System.Windows.Forms.Label();
            this.numericUpDownDetDilate = new System.Windows.Forms.NumericUpDown();
            this.labelGateRadiusPx = new System.Windows.Forms.Label();
            this.numericUpDownGateRadiusPx = new System.Windows.Forms.NumericUpDown();
            this.checkBoxShowMaskOverlay = new System.Windows.Forms.CheckBox();
            this.checkBoxUseStarMask = new System.Windows.Forms.CheckBox();
            this.numericUpDownFramerate = new System.Windows.Forms.NumericUpDown();
            this.labelFramerate = new System.Windows.Forms.Label();
            this.checkBox_ExposureAuto = new System.Windows.Forms.CheckBox();
            this.checkBox_GainAuto = new System.Windows.Forms.CheckBox();
            this.numericUpDownExposureManual = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownGain = new System.Windows.Forms.NumericUpDown();
            this.labelExposureValue = new System.Windows.Forms.Label();
            this.labelGainValue = new System.Windows.Forms.Label();
            this.label_mask = new System.Windows.Forms.Label();
            this.buttonSaveOverlay = new System.Windows.Forms.Button();
            this.buttonSavePointing = new System.Windows.Forms.Button();
            this.numericFocalLength = new System.Windows.Forms.NumericUpDown();
            this.labelFocalLength = new System.Windows.Forms.Label();
            this.labelContrast = new System.Windows.Forms.Label();
            this.trackBarContrast = new System.Windows.Forms.TrackBar();
            this.labelBrightness = new System.Windows.Forms.Label();
            this.trackBarBrightness = new System.Windows.Forms.TrackBar();
            this.numericUpDownContrast = new System.Windows.Forms.NumericUpDown();
            this.numericUpDownBrightness = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown1 = new System.Windows.Forms.NumericUpDown();
            this.numericUpDown2 = new System.Windows.Forms.NumericUpDown();
            this.panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoupe)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStarMin)).BeginInit();
            this.statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_daz)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_dalt)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStarCount)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRoll)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTiltX)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTiltY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLoupeZoom)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLoupeSize)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetBin)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetThreshK)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetMinTh)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetMinArea)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetDilate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGateRadiusPx)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFramerate)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownExposureManual)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGain)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFocalLength)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBrightness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownContrast)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBrightness)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).BeginInit();
            this.SuspendLayout();
            // 
            // ObsStart
            // 
            this.ObsStart.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ObsStart.Location = new System.Drawing.Point(12, 12);
            this.ObsStart.Name = "ObsStart";
            this.ObsStart.Size = new System.Drawing.Size(103, 52);
            this.ObsStart.TabIndex = 0;
            this.ObsStart.Text = "ObsStart";
            this.ObsStart.UseVisualStyleBackColor = true;
            this.ObsStart.Click += new System.EventHandler(this.ObsStart_Click);
            // 
            // panel1
            // 
            this.panel1.Controls.Add(this.pictureBox1);
            this.panel1.Controls.Add(this.richTextBox1);
            this.panel1.Controls.Add(this.pictureBoxLoupe);
            this.panel1.Location = new System.Drawing.Point(644, 3);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(920, 1137);
            this.panel1.TabIndex = 1;
            // 
            // pictureBox1
            // 
            this.pictureBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pictureBox1.Location = new System.Drawing.Point(3, 0);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(914, 904);
            this.pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.pictureBox1.TabIndex = 0;
            this.pictureBox1.TabStop = false;
            this.pictureBox1.Paint += new System.Windows.Forms.PaintEventHandler(this.pictureBox1_Paint);
            this.pictureBox1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseClick);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            // 
            // richTextBox1
            // 
            this.richTextBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.richTextBox1.Font = new System.Drawing.Font("MS UI Gothic", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.richTextBox1.Location = new System.Drawing.Point(0, 901);
            this.richTextBox1.Name = "richTextBox1";
            this.richTextBox1.Size = new System.Drawing.Size(920, 182);
            this.richTextBox1.TabIndex = 2;
            this.richTextBox1.Text = "";
            // 
            // pictureBoxLoupe
            // 
            this.pictureBoxLoupe.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pictureBoxLoupe.Location = new System.Drawing.Point(-107, 3);
            this.pictureBoxLoupe.Name = "pictureBoxLoupe";
            this.pictureBoxLoupe.Size = new System.Drawing.Size(200, 200);
            this.pictureBoxLoupe.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pictureBoxLoupe.TabIndex = 200;
            this.pictureBoxLoupe.TabStop = false;
            this.pictureBoxLoupe.Visible = false;
            this.pictureBoxLoupe.Click += new System.EventHandler(this.pictureBoxLoupe_Click);
            // 
            // timerMTmonSend
            // 
            this.timerMTmonSend.Interval = 2000;
            this.timerMTmonSend.Tick += new System.EventHandler(this.timerMTmonSend_Tick);
            // 
            // timerSaveTimeOver
            // 
            this.timerSaveTimeOver.Interval = 30000;
            this.timerSaveTimeOver.Tick += new System.EventHandler(this.timerSaveTimeOver_Tick);
            // 
            // ObsEndButton
            // 
            this.ObsEndButton.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ObsEndButton.Location = new System.Drawing.Point(12, 70);
            this.ObsEndButton.Name = "ObsEndButton";
            this.ObsEndButton.Size = new System.Drawing.Size(103, 51);
            this.ObsEndButton.TabIndex = 3;
            this.ObsEndButton.Text = "ObsEnd";
            this.ObsEndButton.UseVisualStyleBackColor = true;
            this.ObsEndButton.Click += new System.EventHandler(this.ObsEndButton_Click);
            // 
            // ShowButton
            // 
            this.ShowButton.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ShowButton.Location = new System.Drawing.Point(141, 221);
            this.ShowButton.Name = "ShowButton";
            this.ShowButton.Size = new System.Drawing.Size(103, 33);
            this.ShowButton.TabIndex = 4;
            this.ShowButton.Text = "Show";
            this.ShowButton.UseVisualStyleBackColor = true;
            this.ShowButton.Click += new System.EventHandler(this.ShowButton_Click);
            // 
            // CloseButton
            // 
            this.CloseButton.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.CloseButton.Location = new System.Drawing.Point(12, 221);
            this.CloseButton.Name = "CloseButton";
            this.CloseButton.Size = new System.Drawing.Size(103, 45);
            this.CloseButton.TabIndex = 5;
            this.CloseButton.Text = "Close";
            this.CloseButton.UseVisualStyleBackColor = true;
            this.CloseButton.Click += new System.EventHandler(this.CloseButton_Click);
            // 
            // buttonSave
            // 
            this.buttonSave.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonSave.Location = new System.Drawing.Point(11, 166);
            this.buttonSave.Name = "buttonSave";
            this.buttonSave.Size = new System.Drawing.Size(103, 45);
            this.buttonSave.TabIndex = 6;
            this.buttonSave.Text = "Save";
            this.buttonSave.UseVisualStyleBackColor = true;
            this.buttonSave.Click += new System.EventHandler(this.ButtonSave_Click);
            // 
            // timerDisplay
            // 
            this.timerDisplay.Interval = 500;
            this.timerDisplay.Tick += new System.EventHandler(this.timerDisplay_Tick);
            // 
            // timerSave
            // 
            this.timerSave.Interval = 10000;
            this.timerSave.Tick += new System.EventHandler(this.timerSave_Tick);
            // 
            // ButtonSaveEnd
            // 
            this.ButtonSaveEnd.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.ButtonSaveEnd.Location = new System.Drawing.Point(141, 166);
            this.ButtonSaveEnd.Name = "ButtonSaveEnd";
            this.ButtonSaveEnd.Size = new System.Drawing.Size(103, 49);
            this.ButtonSaveEnd.TabIndex = 7;
            this.ButtonSaveEnd.Text = "SaveEnd";
            this.ButtonSaveEnd.UseVisualStyleBackColor = true;
            this.ButtonSaveEnd.Click += new System.EventHandler(this.ButtonSaveEnd_Click);
            // 
            // numericUpDownStarMin
            // 
            this.numericUpDownStarMin.Location = new System.Drawing.Point(124, 581);
            this.numericUpDownStarMin.Name = "numericUpDownStarMin";
            this.numericUpDownStarMin.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownStarMin.TabIndex = 8;
            // 
            // timerSavePost
            // 
            this.timerSavePost.Interval = 2000;
            this.timerSavePost.Tick += new System.EventHandler(this.timerSavePostTime_Tick);
            // 
            // checkBoxObsAuto
            // 
            this.checkBoxObsAuto.AutoSize = true;
            this.checkBoxObsAuto.Checked = true;
            this.checkBoxObsAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxObsAuto.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.checkBoxObsAuto.Location = new System.Drawing.Point(11, 127);
            this.checkBoxObsAuto.Name = "checkBoxObsAuto";
            this.checkBoxObsAuto.Size = new System.Drawing.Size(108, 24);
            this.checkBoxObsAuto.TabIndex = 9;
            this.checkBoxObsAuto.Text = "ObsAuto";
            this.checkBoxObsAuto.UseVisualStyleBackColor = true;
            this.checkBoxObsAuto.CheckedChanged += new System.EventHandler(this.checkBoxObsAuto_CheckedChanged);
            // 
            // timerWaitShutdown
            // 
            this.timerWaitShutdown.Interval = 20000;
            this.timerWaitShutdown.Tick += new System.EventHandler(this.timerWaitShutdown_Tick);
            // 
            // checkBoxDispAvg
            // 
            this.checkBoxDispAvg.AutoSize = true;
            this.checkBoxDispAvg.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.checkBoxDispAvg.Location = new System.Drawing.Point(264, 442);
            this.checkBoxDispAvg.Name = "checkBoxDispAvg";
            this.checkBoxDispAvg.Size = new System.Drawing.Size(103, 24);
            this.checkBoxDispAvg.TabIndex = 10;
            this.checkBoxDispAvg.Text = "DispAvg";
            this.checkBoxDispAvg.UseVisualStyleBackColor = true;
            // 
            // label_X2Y2
            // 
            this.label_X2Y2.AutoSize = true;
            this.label_X2Y2.Font = new System.Drawing.Font("MS UI Gothic", 11F);
            this.label_X2Y2.Location = new System.Drawing.Point(8, 744);
            this.label_X2Y2.Name = "label_X2Y2";
            this.label_X2Y2.Size = new System.Drawing.Size(107, 22);
            this.label_X2Y2.TabIndex = 11;
            this.label_X2Y2.Text = "label_X2Y2";
            // 
            // statusStrip1
            // 
            this.statusStrip1.ImageScalingSize = new System.Drawing.Size(24, 24);
            this.statusStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabelFramerate,
            this.toolStripStatusLabelExposure,
            this.toolStripStatusLabelID,
            this.toolStripStatusLabelFailed,
            this.toolStripStatusLabelGain,
            this.toolStripStatusLabelTemp});
            this.statusStrip1.Location = new System.Drawing.Point(0, 1087);
            this.statusStrip1.Name = "statusStrip1";
            this.statusStrip1.Size = new System.Drawing.Size(1564, 45);
            this.statusStrip1.TabIndex = 13;
            this.statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabelFramerate
            // 
            this.toolStripStatusLabelFramerate.Font = new System.Drawing.Font("Yu Gothic UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.toolStripStatusLabelFramerate.Name = "toolStripStatusLabelFramerate";
            this.toolStripStatusLabelFramerate.Size = new System.Drawing.Size(141, 38);
            this.toolStripStatusLabelFramerate.Text = "Framerate";
            // 
            // toolStripStatusLabelExposure
            // 
            this.toolStripStatusLabelExposure.Font = new System.Drawing.Font("Yu Gothic UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.toolStripStatusLabelExposure.Name = "toolStripStatusLabelExposure";
            this.toolStripStatusLabelExposure.Size = new System.Drawing.Size(129, 38);
            this.toolStripStatusLabelExposure.Text = "Exposure";
            // 
            // toolStripStatusLabelID
            // 
            this.toolStripStatusLabelID.Font = new System.Drawing.Font("Yu Gothic UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.toolStripStatusLabelID.Name = "toolStripStatusLabelID";
            this.toolStripStatusLabelID.Size = new System.Drawing.Size(120, 38);
            this.toolStripStatusLabelID.Text = "FrameID";
            // 
            // toolStripStatusLabelFailed
            // 
            this.toolStripStatusLabelFailed.Font = new System.Drawing.Font("Yu Gothic UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.toolStripStatusLabelFailed.Name = "toolStripStatusLabelFailed";
            this.toolStripStatusLabelFailed.Size = new System.Drawing.Size(85, 38);
            this.toolStripStatusLabelFailed.Text = "failed";
            // 
            // toolStripStatusLabelGain
            // 
            this.toolStripStatusLabelGain.Font = new System.Drawing.Font("Yu Gothic UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.toolStripStatusLabelGain.Name = "toolStripStatusLabelGain";
            this.toolStripStatusLabelGain.Size = new System.Drawing.Size(81, 38);
            this.toolStripStatusLabelGain.Text = "Gaim";
            // 
            // toolStripStatusLabelTemp
            // 
            this.toolStripStatusLabelTemp.BorderStyle = System.Windows.Forms.Border3DStyle.Sunken;
            this.toolStripStatusLabelTemp.Font = new System.Drawing.Font("Yu Gothic UI", 14F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.toolStripStatusLabelTemp.Name = "toolStripStatusLabelTemp";
            this.toolStripStatusLabelTemp.Size = new System.Drawing.Size(168, 38);
            this.toolStripStatusLabelTemp.Text = "SensorTemp";
            // 
            // buttonMove
            // 
            this.buttonMove.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonMove.Location = new System.Drawing.Point(11, 567);
            this.buttonMove.Name = "buttonMove";
            this.buttonMove.Size = new System.Drawing.Size(103, 48);
            this.buttonMove.TabIndex = 14;
            this.buttonMove.Text = "Move";
            this.buttonMove.UseVisualStyleBackColor = true;
            this.buttonMove.Click += new System.EventHandler(this.buttonMove_Click);
            // 
            // numericUpDown_daz
            // 
            this.numericUpDown_daz.Location = new System.Drawing.Point(124, 612);
            this.numericUpDown_daz.Name = "numericUpDown_daz";
            this.numericUpDown_daz.Size = new System.Drawing.Size(120, 19);
            this.numericUpDown_daz.TabIndex = 15;
            // 
            // numericUpDown_dalt
            // 
            this.numericUpDown_dalt.Location = new System.Drawing.Point(124, 643);
            this.numericUpDown_dalt.Name = "numericUpDown_dalt";
            this.numericUpDown_dalt.Size = new System.Drawing.Size(120, 19);
            this.numericUpDown_dalt.TabIndex = 16;
            // 
            // checkBox_DispMode
            // 
            this.checkBox_DispMode.AutoSize = true;
            this.checkBox_DispMode.Checked = true;
            this.checkBox_DispMode.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_DispMode.Location = new System.Drawing.Point(12, 719);
            this.checkBox_DispMode.Name = "checkBox_DispMode";
            this.checkBox_DispMode.Size = new System.Drawing.Size(81, 21);
            this.checkBox_DispMode.TabIndex = 17;
            this.checkBox_DispMode.Text = "DispMode";
            this.checkBox_DispMode.UseVisualStyleBackColor = true;
            this.checkBox_DispMode.CheckedChanged += new System.EventHandler(this.checkBox_WideDR_CheckedChanged);
            // 
            // numericUpDownStarCount
            // 
            this.numericUpDownStarCount.Location = new System.Drawing.Point(124, 674);
            this.numericUpDownStarCount.Name = "numericUpDownStarCount";
            this.numericUpDownStarCount.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownStarCount.TabIndex = 18;
            // 
            // numericUpDownRoll
            // 
            this.numericUpDownRoll.DecimalPlaces = 2;
            this.numericUpDownRoll.Increment = new decimal(new int[] {
            5,
            0,
            0,
            131072});
            this.numericUpDownRoll.Location = new System.Drawing.Point(124, 412);
            this.numericUpDownRoll.Maximum = new decimal(new int[] {
            360,
            0,
            0,
            0});
            this.numericUpDownRoll.Minimum = new decimal(new int[] {
            360,
            0,
            0,
            -2147483648});
            this.numericUpDownRoll.Name = "numericUpDownRoll";
            this.numericUpDownRoll.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownRoll.TabIndex = 100;
            this.numericUpDownRoll.ValueChanged += new System.EventHandler(this.numericUpDownRoll_ValueChanged);
            // 
            // labelRoll
            // 
            this.labelRoll.AutoSize = true;
            this.labelRoll.Location = new System.Drawing.Point(12, 414);
            this.labelRoll.Name = "labelRoll";
            this.labelRoll.Size = new System.Drawing.Size(55, 12);
            this.labelRoll.TabIndex = 101;
            this.labelRoll.Text = "Roll (deg)";
            this.labelRoll.Click += new System.EventHandler(this.labelRoll_Click);
            // 
            // numericUpDownTiltX
            // 
            this.numericUpDownTiltX.DecimalPlaces = 2;
            this.numericUpDownTiltX.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDownTiltX.Location = new System.Drawing.Point(124, 443);
            this.numericUpDownTiltX.Maximum = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.numericUpDownTiltX.Minimum = new decimal(new int[] {
            90,
            0,
            0,
            -2147483648});
            this.numericUpDownTiltX.Name = "numericUpDownTiltX";
            this.numericUpDownTiltX.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownTiltX.TabIndex = 104;
            this.numericUpDownTiltX.ValueChanged += new System.EventHandler(this.numericUpDownTiltX_ValueChanged_1);
            // 
            // labelTiltX
            // 
            this.labelTiltX.Location = new System.Drawing.Point(12, 445);
            this.labelTiltX.Name = "labelTiltX";
            this.labelTiltX.Size = new System.Drawing.Size(100, 23);
            this.labelTiltX.TabIndex = 105;
            this.labelTiltX.Text = "Tilt X(deg)";
            // 
            // numericUpDownTiltY
            // 
            this.numericUpDownTiltY.DecimalPlaces = 2;
            this.numericUpDownTiltY.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numericUpDownTiltY.Location = new System.Drawing.Point(124, 474);
            this.numericUpDownTiltY.Maximum = new decimal(new int[] {
            90,
            0,
            0,
            0});
            this.numericUpDownTiltY.Minimum = new decimal(new int[] {
            90,
            0,
            0,
            -2147483648});
            this.numericUpDownTiltY.Name = "numericUpDownTiltY";
            this.numericUpDownTiltY.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownTiltY.TabIndex = 102;
            this.numericUpDownTiltY.ValueChanged += new System.EventHandler(this.numericUpDownTiltY_ValueChanged);
            // 
            // labelTiltY
            // 
            this.labelTiltY.Location = new System.Drawing.Point(12, 476);
            this.labelTiltY.Name = "labelTiltY";
            this.labelTiltY.Size = new System.Drawing.Size(100, 23);
            this.labelTiltY.TabIndex = 103;
            this.labelTiltY.Text = "Tilt Y(deg)";
            // 
            // button_mask
            // 
            this.button_mask.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.button_mask.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.button_mask.Location = new System.Drawing.Point(12, 787);
            this.button_mask.Name = "button_mask";
            this.button_mask.Size = new System.Drawing.Size(103, 37);
            this.button_mask.TabIndex = 19;
            this.button_mask.Text = "Mask";
            this.button_mask.UseVisualStyleBackColor = true;
            this.button_mask.Click += new System.EventHandler(this.buttonMakeDark_Click);
            // 
            // button_test
            // 
            this.button_test.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.button_test.Location = new System.Drawing.Point(270, 221);
            this.button_test.Name = "button_test";
            this.button_test.Size = new System.Drawing.Size(102, 56);
            this.button_test.TabIndex = 20;
            this.button_test.Text = "test";
            this.button_test.UseVisualStyleBackColor = true;
            this.button_test.Click += new System.EventHandler(this.button_test_Click);
            // 
            // timerObsOnOff
            // 
            this.timerObsOnOff.Enabled = true;
            this.timerObsOnOff.Interval = 5000;
            this.timerObsOnOff.Tick += new System.EventHandler(this.timerObsOnOff_Tick);
            // 
            // buttonUserSetLoad
            // 
            this.buttonUserSetLoad.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonUserSetLoad.ForeColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.buttonUserSetLoad.Location = new System.Drawing.Point(404, 221);
            this.buttonUserSetLoad.Name = "buttonUserSetLoad";
            this.buttonUserSetLoad.Size = new System.Drawing.Size(103, 67);
            this.buttonUserSetLoad.TabIndex = 21;
            this.buttonUserSetLoad.Text = "UserSetLoad";
            this.buttonUserSetLoad.UseVisualStyleBackColor = true;
            this.buttonUserSetLoad.Click += new System.EventHandler(this.buttonUserSetLoad_Click);
            // 
            // buttonDetectFromVideo
            // 
            this.buttonDetectFromVideo.Font = new System.Drawing.Font("MS UI Gothic", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonDetectFromVideo.Location = new System.Drawing.Point(13, 830);
            this.buttonDetectFromVideo.Name = "buttonDetectFromVideo";
            this.buttonDetectFromVideo.Size = new System.Drawing.Size(102, 54);
            this.buttonDetectFromVideo.TabIndex = 21;
            this.buttonDetectFromVideo.Text = "Detect AVI";
            this.buttonDetectFromVideo.UseVisualStyleBackColor = true;
            this.buttonDetectFromVideo.Click += new System.EventHandler(this.buttonDetectFromVideo_Click);
            // 
            // checkBoxLoupe
            // 
            this.checkBoxLoupe.Location = new System.Drawing.Point(264, 412);
            this.checkBoxLoupe.Name = "checkBoxLoupe";
            this.checkBoxLoupe.Size = new System.Drawing.Size(82, 25);
            this.checkBoxLoupe.TabIndex = 100;
            this.checkBoxLoupe.Text = "Loupe";
            this.checkBoxLoupe.CheckedChanged += new System.EventHandler(this.checkBoxLoupe_CheckedChanged);
            // 
            // numericUpDownLoupeZoom
            // 
            this.numericUpDownLoupeZoom.Location = new System.Drawing.Point(363, 410);
            this.numericUpDownLoupeZoom.Maximum = new decimal(new int[] {
            20,
            0,
            0,
            0});
            this.numericUpDownLoupeZoom.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownLoupeZoom.Name = "numericUpDownLoupeZoom";
            this.numericUpDownLoupeZoom.Size = new System.Drawing.Size(71, 19);
            this.numericUpDownLoupeZoom.TabIndex = 101;
            this.numericUpDownLoupeZoom.Value = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.numericUpDownLoupeZoom.ValueChanged += new System.EventHandler(this.numericUpDownLoupeZoom_ValueChanged);
            this.numericUpDownLoupeZoom.VisibleChanged += new System.EventHandler(this.numericUpDownLoupeZoom_VisibleChanged);
            // 
            // numericUpDownLoupeSize
            // 
            this.numericUpDownLoupeSize.Location = new System.Drawing.Point(440, 410);
            this.numericUpDownLoupeSize.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numericUpDownLoupeSize.Minimum = new decimal(new int[] {
            10,
            0,
            0,
            0});
            this.numericUpDownLoupeSize.Name = "numericUpDownLoupeSize";
            this.numericUpDownLoupeSize.Size = new System.Drawing.Size(71, 19);
            this.numericUpDownLoupeSize.TabIndex = 102;
            this.numericUpDownLoupeSize.Value = new decimal(new int[] {
            100,
            0,
            0,
            0});
            // 
            // labelDetBin
            // 
            this.labelDetBin.Location = new System.Drawing.Point(14, 894);
            this.labelDetBin.Name = "labelDetBin";
            this.labelDetBin.Size = new System.Drawing.Size(100, 23);
            this.labelDetBin.TabIndex = 209;
            this.labelDetBin.Text = "BinFactor";
            // 
            // numericUpDownDetBin
            // 
            this.numericUpDownDetBin.Location = new System.Drawing.Point(124, 894);
            this.numericUpDownDetBin.Maximum = new decimal(new int[] {
            4,
            0,
            0,
            0});
            this.numericUpDownDetBin.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownDetBin.Name = "numericUpDownDetBin";
            this.numericUpDownDetBin.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownDetBin.TabIndex = 210;
            this.numericUpDownDetBin.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDownDetBin.ValueChanged += new System.EventHandler(this.numericUpDownDetBin_ValueChanged);
            // 
            // labelDetThreshK
            // 
            this.labelDetThreshK.Location = new System.Drawing.Point(15, 927);
            this.labelDetThreshK.Name = "labelDetThreshK";
            this.labelDetThreshK.Size = new System.Drawing.Size(100, 23);
            this.labelDetThreshK.TabIndex = 211;
            this.labelDetThreshK.Text = "ThresholdK（小数2桁）";
            // 
            // numericUpDownDetThreshK
            // 
            this.numericUpDownDetThreshK.DecimalPlaces = 1;
            this.numericUpDownDetThreshK.Location = new System.Drawing.Point(124, 925);
            this.numericUpDownDetThreshK.Name = "numericUpDownDetThreshK";
            this.numericUpDownDetThreshK.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownDetThreshK.TabIndex = 212;
            this.numericUpDownDetThreshK.Value = new decimal(new int[] {
            6,
            0,
            0,
            0});
            this.numericUpDownDetThreshK.ValueChanged += new System.EventHandler(this.numericUpDownDetThreshK_ValueChanged);
            // 
            // labelDetMinTh
            // 
            this.labelDetMinTh.Location = new System.Drawing.Point(14, 958);
            this.labelDetMinTh.Name = "labelDetMinTh";
            this.labelDetMinTh.Size = new System.Drawing.Size(100, 23);
            this.labelDetMinTh.TabIndex = 213;
            this.labelDetMinTh.Text = "MinThreshold";
            this.labelDetMinTh.Click += new System.EventHandler(this.labelDetMinTh_Click);
            // 
            // numericUpDownDetMinTh
            // 
            this.numericUpDownDetMinTh.DecimalPlaces = 1;
            this.numericUpDownDetMinTh.Location = new System.Drawing.Point(124, 956);
            this.numericUpDownDetMinTh.Maximum = new decimal(new int[] {
            255,
            0,
            0,
            0});
            this.numericUpDownDetMinTh.Name = "numericUpDownDetMinTh";
            this.numericUpDownDetMinTh.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownDetMinTh.TabIndex = 214;
            this.numericUpDownDetMinTh.Value = new decimal(new int[] {
            12,
            0,
            0,
            0});
            this.numericUpDownDetMinTh.ValueChanged += new System.EventHandler(this.numericUpDownDetMinTh_ValueChanged);
            // 
            // labelDetMinArea
            // 
            this.labelDetMinArea.Location = new System.Drawing.Point(15, 989);
            this.labelDetMinArea.Name = "labelDetMinArea";
            this.labelDetMinArea.Size = new System.Drawing.Size(100, 23);
            this.labelDetMinArea.TabIndex = 215;
            this.labelDetMinArea.Text = "MinAreaPx";
            // 
            // numericUpDownDetMinArea
            // 
            this.numericUpDownDetMinArea.Location = new System.Drawing.Point(124, 987);
            this.numericUpDownDetMinArea.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numericUpDownDetMinArea.Name = "numericUpDownDetMinArea";
            this.numericUpDownDetMinArea.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownDetMinArea.TabIndex = 216;
            this.numericUpDownDetMinArea.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            this.numericUpDownDetMinArea.ValueChanged += new System.EventHandler(this.numericUpDownDetMinArea_ValueChanged);
            // 
            // labelDetDilate
            // 
            this.labelDetDilate.Location = new System.Drawing.Point(14, 1020);
            this.labelDetDilate.Name = "labelDetDilate";
            this.labelDetDilate.Size = new System.Drawing.Size(100, 23);
            this.labelDetDilate.TabIndex = 217;
            this.labelDetDilate.Text = "DilateSize";
            // 
            // numericUpDownDetDilate
            // 
            this.numericUpDownDetDilate.Location = new System.Drawing.Point(124, 1018);
            this.numericUpDownDetDilate.Name = "numericUpDownDetDilate";
            this.numericUpDownDetDilate.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownDetDilate.TabIndex = 218;
            this.numericUpDownDetDilate.Value = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numericUpDownDetDilate.ValueChanged += new System.EventHandler(this.numericUpDownDetDilate_ValueChanged);
            // 
            // labelGateRadiusPx
            // 
            this.labelGateRadiusPx.Location = new System.Drawing.Point(14, 1051);
            this.labelGateRadiusPx.Name = "labelGateRadiusPx";
            this.labelGateRadiusPx.Size = new System.Drawing.Size(100, 23);
            this.labelGateRadiusPx.TabIndex = 219;
            this.labelGateRadiusPx.Text = "GateRadiusPx";
            // 
            // numericUpDownGateRadiusPx
            // 
            this.numericUpDownGateRadiusPx.Location = new System.Drawing.Point(124, 1049);
            this.numericUpDownGateRadiusPx.Maximum = new decimal(new int[] {
            10000,
            0,
            0,
            0});
            this.numericUpDownGateRadiusPx.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownGateRadiusPx.Name = "numericUpDownGateRadiusPx";
            this.numericUpDownGateRadiusPx.Size = new System.Drawing.Size(120, 19);
            this.numericUpDownGateRadiusPx.TabIndex = 220;
            this.numericUpDownGateRadiusPx.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numericUpDownGateRadiusPx.ValueChanged += new System.EventHandler(this.numericUpDownGateRadiusPx_ValueChanged);
            // 
            // checkBoxShowMaskOverlay
            // 
            this.checkBoxShowMaskOverlay.AutoSize = true;
            this.checkBoxShowMaskOverlay.Checked = true;
            this.checkBoxShowMaskOverlay.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxShowMaskOverlay.Location = new System.Drawing.Point(264, 862);
            this.checkBoxShowMaskOverlay.Name = "checkBoxShowMaskOverlay";
            this.checkBoxShowMaskOverlay.Size = new System.Drawing.Size(138, 21);
            this.checkBoxShowMaskOverlay.TabIndex = 221;
            this.checkBoxShowMaskOverlay.Text = "マスク除外領域を表示";
            this.checkBoxShowMaskOverlay.UseVisualStyleBackColor = true;
            this.checkBoxShowMaskOverlay.CheckedChanged += new System.EventHandler(this.checkBoxShowMaskOverlay_CheckedChanged);
            // 
            // checkBoxUseStarMask
            // 
            this.checkBoxUseStarMask.AutoSize = true;
            this.checkBoxUseStarMask.Checked = true;
            this.checkBoxUseStarMask.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBoxUseStarMask.Location = new System.Drawing.Point(264, 832);
            this.checkBoxUseStarMask.Name = "checkBoxUseStarMask";
            this.checkBoxUseStarMask.Size = new System.Drawing.Size(102, 21);
            this.checkBoxUseStarMask.TabIndex = 222;
            this.checkBoxUseStarMask.Text = "星マスクを適用";
            this.checkBoxUseStarMask.UseVisualStyleBackColor = true;
            // 
            // numericUpDownFramerate
            // 
            this.numericUpDownFramerate.DecimalPlaces = 1;
            this.numericUpDownFramerate.Location = new System.Drawing.Point(160, 354);
            this.numericUpDownFramerate.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownFramerate.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDownFramerate.Name = "numericUpDownFramerate";
            this.numericUpDownFramerate.Size = new System.Drawing.Size(84, 19);
            this.numericUpDownFramerate.TabIndex = 27;
            this.numericUpDownFramerate.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            this.numericUpDownFramerate.ValueChanged += new System.EventHandler(this.numericUpDownFramerate_ValueChanged);
            // 
            // labelFramerate
            // 
            this.labelFramerate.AutoSize = true;
            this.labelFramerate.Location = new System.Drawing.Point(286, 356);
            this.labelFramerate.Name = "labelFramerate";
            this.labelFramerate.Size = new System.Drawing.Size(21, 12);
            this.labelFramerate.TabIndex = 28;
            this.labelFramerate.Text = "fps";
            // 
            // checkBox_ExposureAuto
            // 
            this.checkBox_ExposureAuto.AutoSize = true;
            this.checkBox_ExposureAuto.Checked = true;
            this.checkBox_ExposureAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_ExposureAuto.Location = new System.Drawing.Point(12, 292);
            this.checkBox_ExposureAuto.Name = "checkBox_ExposureAuto";
            this.checkBox_ExposureAuto.Size = new System.Drawing.Size(106, 21);
            this.checkBox_ExposureAuto.TabIndex = 22;
            this.checkBox_ExposureAuto.Text = "Exposure Auto";
            this.checkBox_ExposureAuto.UseVisualStyleBackColor = true;
            this.checkBox_ExposureAuto.CheckedChanged += new System.EventHandler(this.checkBox_ExposureAuto_CheckedChanged);
            // 
            // checkBox_GainAuto
            // 
            this.checkBox_GainAuto.AutoSize = true;
            this.checkBox_GainAuto.Checked = true;
            this.checkBox_GainAuto.CheckState = System.Windows.Forms.CheckState.Checked;
            this.checkBox_GainAuto.Location = new System.Drawing.Point(12, 320);
            this.checkBox_GainAuto.Name = "checkBox_GainAuto";
            this.checkBox_GainAuto.Size = new System.Drawing.Size(82, 21);
            this.checkBox_GainAuto.TabIndex = 23;
            this.checkBox_GainAuto.Text = "Gain Auto";
            this.checkBox_GainAuto.UseVisualStyleBackColor = true;
            this.checkBox_GainAuto.CheckedChanged += new System.EventHandler(this.checkBox_GainAuto_CheckedChanged);
            // 
            // numericUpDownExposureManual
            // 
            this.numericUpDownExposureManual.BackColor = System.Drawing.SystemColors.Window;
            this.numericUpDownExposureManual.DecimalPlaces = 2;
            this.numericUpDownExposureManual.Location = new System.Drawing.Point(160, 290);
            this.numericUpDownExposureManual.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDownExposureManual.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericUpDownExposureManual.Name = "numericUpDownExposureManual";
            this.numericUpDownExposureManual.Size = new System.Drawing.Size(84, 19);
            this.numericUpDownExposureManual.TabIndex = 23;
            this.numericUpDownExposureManual.Value = new decimal(new int[] {
            3333,
            0,
            0,
            131072});
            this.numericUpDownExposureManual.ValueChanged += new System.EventHandler(this.numericUpDownExposureManual_ValueChanged);
            // 
            // numericUpDownGain
            // 
            this.numericUpDownGain.Location = new System.Drawing.Point(160, 320);
            this.numericUpDownGain.Maximum = new decimal(new int[] {
            47,
            0,
            0,
            0});
            this.numericUpDownGain.Name = "numericUpDownGain";
            this.numericUpDownGain.Size = new System.Drawing.Size(84, 19);
            this.numericUpDownGain.TabIndex = 25;
            this.numericUpDownGain.Value = new decimal(new int[] {
            18,
            0,
            0,
            0});
            this.numericUpDownGain.ValueChanged += new System.EventHandler(this.numericUpDownGain_ValueChanged);
            // 
            // labelExposureValue
            // 
            this.labelExposureValue.AutoSize = true;
            this.labelExposureValue.Location = new System.Drawing.Point(286, 292);
            this.labelExposureValue.Name = "labelExposureValue";
            this.labelExposureValue.Size = new System.Drawing.Size(68, 12);
            this.labelExposureValue.TabIndex = 24;
            this.labelExposureValue.Text = "ms (manual)";
            // 
            // labelGainValue
            // 
            this.labelGainValue.AutoSize = true;
            this.labelGainValue.Location = new System.Drawing.Point(286, 324);
            this.labelGainValue.Name = "labelGainValue";
            this.labelGainValue.Size = new System.Drawing.Size(19, 12);
            this.labelGainValue.TabIndex = 26;
            this.labelGainValue.Text = "dB";
            // 
            // label_mask
            // 
            this.label_mask.AutoSize = true;
            this.label_mask.Font = new System.Drawing.Font("MS UI Gothic", 11F);
            this.label_mask.Location = new System.Drawing.Point(120, 802);
            this.label_mask.Name = "label_mask";
            this.label_mask.Size = new System.Drawing.Size(63, 22);
            this.label_mask.TabIndex = 24;
            this.label_mask.Text = "label1";
            // 
            // buttonSaveOverlay
            // 
            this.buttonSaveOverlay.Font = new System.Drawing.Font("MS UI Gothic", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonSaveOverlay.Location = new System.Drawing.Point(13, 621);
            this.buttonSaveOverlay.Name = "buttonSaveOverlay";
            this.buttonSaveOverlay.Size = new System.Drawing.Size(103, 32);
            this.buttonSaveOverlay.TabIndex = 99;
            this.buttonSaveOverlay.Text = "SaveOverlay";
            this.buttonSaveOverlay.UseVisualStyleBackColor = true;
            this.buttonSaveOverlay.Click += new System.EventHandler(this.buttonSaveOverlay_Click);
            // 
            // buttonSavePointing
            // 
            this.buttonSavePointing.Font = new System.Drawing.Font("MS UI Gothic", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(128)));
            this.buttonSavePointing.Location = new System.Drawing.Point(124, 536);
            this.buttonSavePointing.Name = "buttonSavePointing";
            this.buttonSavePointing.Size = new System.Drawing.Size(120, 36);
            this.buttonSavePointing.TabIndex = 100;
            this.buttonSavePointing.Text = "設定保存";
            this.buttonSavePointing.Click += new System.EventHandler(this.buttonSavePointing_Click);
            // 
            // numericFocalLength
            // 
            this.numericFocalLength.DecimalPlaces = 2;
            this.numericFocalLength.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numericFocalLength.Location = new System.Drawing.Point(124, 505);
            this.numericFocalLength.Name = "numericFocalLength";
            this.numericFocalLength.Size = new System.Drawing.Size(120, 19);
            this.numericFocalLength.TabIndex = 201;
            this.numericFocalLength.Value = new decimal(new int[] {
            27,
            0,
            0,
            65536});
            this.numericFocalLength.ValueChanged += new System.EventHandler(this.numericFocalLength_ValueChanged);
            // 
            // labelFocalLength
            // 
            this.labelFocalLength.Location = new System.Drawing.Point(12, 505);
            this.labelFocalLength.Name = "labelFocalLength";
            this.labelFocalLength.Size = new System.Drawing.Size(100, 23);
            this.labelFocalLength.TabIndex = 202;
            this.labelFocalLength.Text = "FL(mm)";
            // 
            // labelContrast
            // 
            this.labelContrast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelContrast.AutoSize = true;
            this.labelContrast.Location = new System.Drawing.Point(286, 481);
            this.labelContrast.Name = "labelContrast";
            this.labelContrast.Size = new System.Drawing.Size(49, 12);
            this.labelContrast.TabIndex = 203;
            this.labelContrast.Text = "Contrast";
            // 
            // trackBarContrast
            // 
            this.trackBarContrast.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarContrast.Location = new System.Drawing.Point(481, 476);
            this.trackBarContrast.Maximum = 300;
            this.trackBarContrast.Minimum = 50;
            this.trackBarContrast.Name = "trackBarContrast";
            this.trackBarContrast.Size = new System.Drawing.Size(160, 69);
            this.trackBarContrast.TabIndex = 204;
            this.trackBarContrast.TickFrequency = 25;
            this.trackBarContrast.Value = 100;
            // 
            // labelBrightness
            // 
            this.labelBrightness.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.labelBrightness.AutoSize = true;
            this.labelBrightness.Location = new System.Drawing.Point(286, 554);
            this.labelBrightness.Name = "labelBrightness";
            this.labelBrightness.Size = new System.Drawing.Size(60, 12);
            this.labelBrightness.TabIndex = 205;
            this.labelBrightness.Text = "Brightness";
            // 
            // trackBarBrightness
            // 
            this.trackBarBrightness.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.trackBarBrightness.Location = new System.Drawing.Point(481, 546);
            this.trackBarBrightness.Maximum = 100;
            this.trackBarBrightness.Minimum = -100;
            this.trackBarBrightness.Name = "trackBarBrightness";
            this.trackBarBrightness.Size = new System.Drawing.Size(160, 69);
            this.trackBarBrightness.TabIndex = 206;
            this.trackBarBrightness.TickFrequency = 20;
            // 
            // numericUpDownContrast
            // 
            this.numericUpDownContrast.Location = new System.Drawing.Point(404, 481);
            this.numericUpDownContrast.Name = "numericUpDownContrast";
            this.numericUpDownContrast.Size = new System.Drawing.Size(79, 19);
            this.numericUpDownContrast.TabIndex = 207;
            // 
            // numericUpDownBrightness
            // 
            this.numericUpDownBrightness.Location = new System.Drawing.Point(404, 554);
            this.numericUpDownBrightness.Name = "numericUpDownBrightness";
            this.numericUpDownBrightness.Size = new System.Drawing.Size(79, 19);
            this.numericUpDownBrightness.TabIndex = 208;
            // 
            // numericUpDown1
            // 
            this.numericUpDown1.Increment = new decimal(new int[] {
            100,
            0,
            0,
            0});
            this.numericUpDown1.Location = new System.Drawing.Point(160, 834);
            this.numericUpDown1.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numericUpDown1.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown1.Name = "numericUpDown1";
            this.numericUpDown1.Size = new System.Drawing.Size(84, 19);
            this.numericUpDown1.TabIndex = 223;
            this.numericUpDown1.Value = new decimal(new int[] {
            500,
            0,
            0,
            0});
            // 
            // numericUpDown2
            // 
            this.numericUpDown2.DecimalPlaces = 1;
            this.numericUpDown2.Location = new System.Drawing.Point(399, 707);
            this.numericUpDown2.Maximum = new decimal(new int[] {
            1000,
            0,
            0,
            0});
            this.numericUpDown2.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numericUpDown2.Name = "numericUpDown2";
            this.numericUpDown2.Size = new System.Drawing.Size(84, 19);
            this.numericUpDown2.TabIndex = 224;
            this.numericUpDown2.Value = new decimal(new int[] {
            30,
            0,
            0,
            0});
            // 
            // Form1
            // 
            this.ClientSize = new System.Drawing.Size(1564, 1132);
            this.Controls.Add(this.numericUpDown2);
            this.Controls.Add(this.numericUpDown1);
            this.Controls.Add(this.labelFocalLength);
            this.Controls.Add(this.numericFocalLength);
            this.Controls.Add(this.label_mask);
            this.Controls.Add(this.numericUpDownExposureManual);
            this.Controls.Add(this.labelExposureValue);
            this.Controls.Add(this.numericUpDownGain);
            this.Controls.Add(this.labelGainValue);
            this.Controls.Add(this.numericUpDownFramerate);
            this.Controls.Add(this.labelFramerate);
            this.Controls.Add(this.checkBox_GainAuto);
            this.Controls.Add(this.checkBox_ExposureAuto);
            this.Controls.Add(this.buttonUserSetLoad);
            this.Controls.Add(this.button_test);
            this.Controls.Add(this.buttonDetectFromVideo);
            this.Controls.Add(this.button_mask);
            this.Controls.Add(this.numericUpDownStarCount);
            this.Controls.Add(this.checkBox_DispMode);
            this.Controls.Add(this.numericUpDown_dalt);
            this.Controls.Add(this.numericUpDown_daz);
            this.Controls.Add(this.buttonMove);
            this.Controls.Add(this.labelContrast);
            this.Controls.Add(this.trackBarContrast);
            this.Controls.Add(this.labelBrightness);
            this.Controls.Add(this.trackBarBrightness);
            this.Controls.Add(this.numericUpDownContrast);
            this.Controls.Add(this.numericUpDownBrightness);
            this.Controls.Add(this.buttonSaveOverlay);
            this.Controls.Add(this.checkBoxLoupe);
            this.Controls.Add(this.numericUpDownLoupeZoom);
            this.Controls.Add(this.numericUpDownLoupeSize);
            this.Controls.Add(this.labelDetBin);
            this.Controls.Add(this.numericUpDownDetBin);
            this.Controls.Add(this.labelDetThreshK);
            this.Controls.Add(this.numericUpDownDetThreshK);
            this.Controls.Add(this.labelDetMinTh);
            this.Controls.Add(this.numericUpDownDetMinTh);
            this.Controls.Add(this.labelDetMinArea);
            this.Controls.Add(this.numericUpDownDetMinArea);
            this.Controls.Add(this.labelDetDilate);
            this.Controls.Add(this.numericUpDownDetDilate);
            this.Controls.Add(this.labelGateRadiusPx);
            this.Controls.Add(this.numericUpDownGateRadiusPx);
            this.Controls.Add(this.checkBoxShowMaskOverlay);
            this.Controls.Add(this.checkBoxUseStarMask);
            this.Controls.Add(this.buttonSavePointing);
            this.Controls.Add(this.numericUpDownTiltY);
            this.Controls.Add(this.labelTiltY);
            this.Controls.Add(this.numericUpDownTiltX);
            this.Controls.Add(this.labelTiltX);
            this.Controls.Add(this.numericUpDownRoll);
            this.Controls.Add(this.labelRoll);
            this.Controls.Add(this.statusStrip1);
            this.Controls.Add(this.label_X2Y2);
            this.Controls.Add(this.checkBoxDispAvg);
            this.Controls.Add(this.checkBoxObsAuto);
            this.Controls.Add(this.numericUpDownStarMin);
            this.Controls.Add(this.ButtonSaveEnd);
            this.Controls.Add(this.buttonSave);
            this.Controls.Add(this.CloseButton);
            this.Controls.Add(this.ShowButton);
            this.Controls.Add(this.ObsEndButton);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.ObsStart);
            this.Name = "Form1";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.Form1_FormClosing);
            this.Load += new System.EventHandler(this.Form1_Load);
            this.Shown += new System.EventHandler(this.Form1_Shown);
            this.panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBoxLoupe)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStarMin)).EndInit();
            this.statusStrip1.ResumeLayout(false);
            this.statusStrip1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_daz)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown_dalt)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownStarCount)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownRoll)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTiltX)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownTiltY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLoupeZoom)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownLoupeSize)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetBin)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetThreshK)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetMinTh)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetMinArea)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownDetDilate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGateRadiusPx)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownFramerate)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownExposureManual)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownGain)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericFocalLength)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.trackBarBrightness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownContrast)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDownBrightness)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numericUpDown2)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Button ObsStart;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.RichTextBox richTextBox1;
        private System.Windows.Forms.Timer timerMTmonSend;
        private System.Windows.Forms.Timer timerSaveTimeOver;
        private System.Windows.Forms.Button ObsEndButton;
        private System.Windows.Forms.Button ShowButton;
        private System.Windows.Forms.Button CloseButton;
        private System.Windows.Forms.Button buttonSave;
        private System.Windows.Forms.Timer timerDisplay;
        private System.Windows.Forms.Timer timerSave;
        private System.Windows.Forms.Button ButtonSaveEnd;
        private System.Windows.Forms.NumericUpDown numericUpDownStarMin;
        private System.Windows.Forms.Timer timerSavePost;
        private System.Windows.Forms.CheckBox checkBoxObsAuto;
        private System.Windows.Forms.Timer timerWaitShutdown;
        private System.Windows.Forms.CheckBox checkBoxDispAvg;
        private System.Windows.Forms.Label label_X2Y2;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelFramerate;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelExposure;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelID;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelFailed;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelGain;
        private System.Windows.Forms.Button buttonMove;
        private System.Windows.Forms.NumericUpDown numericUpDown_daz;
        private System.Windows.Forms.NumericUpDown numericUpDown_dalt;
        private System.Windows.Forms.CheckBox checkBox_DispMode;
        private System.Windows.Forms.NumericUpDown numericUpDownStarCount;
        private System.Windows.Forms.NumericUpDown numericUpDownRoll;
        private System.Windows.Forms.Label labelRoll;
        private System.Windows.Forms.NumericUpDown numericUpDownTiltX;
        private System.Windows.Forms.Label labelTiltX;
        private System.Windows.Forms.NumericUpDown numericUpDownTiltY;
        private System.Windows.Forms.Label labelTiltY;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabelTemp;
        private System.Windows.Forms.Button button_mask;
        private System.Windows.Forms.Button button_test;
        private System.Windows.Forms.Timer timerObsOnOff;
        private System.Windows.Forms.Button buttonUserSetLoad;
        private System.Windows.Forms.Label labelDetBin;
        private System.Windows.Forms.NumericUpDown numericUpDownDetBin;
        private System.Windows.Forms.Label labelDetThreshK;
        private System.Windows.Forms.NumericUpDown numericUpDownDetThreshK;
        private System.Windows.Forms.Label labelDetMinTh;
        private System.Windows.Forms.NumericUpDown numericUpDownDetMinTh;
        private System.Windows.Forms.Label labelDetMinArea;
        private System.Windows.Forms.NumericUpDown numericUpDownDetMinArea;
        private System.Windows.Forms.Label labelDetDilate;
        private System.Windows.Forms.NumericUpDown numericUpDownDetDilate;
        private System.Windows.Forms.Button buttonSaveOverlay;
        private System.Windows.Forms.CheckBox checkBoxLoupe;
        private System.Windows.Forms.NumericUpDown numericUpDownLoupeZoom;
        private System.Windows.Forms.NumericUpDown numericFocalLength;
        private System.Windows.Forms.NumericUpDown numericUpDownLoupeSize;
        private System.Windows.Forms.PictureBox pictureBoxLoupe;
        private System.Windows.Forms.Button buttonSavePointing;
        private System.Windows.Forms.CheckBox checkBox_ExposureAuto;
        private System.Windows.Forms.NumericUpDown numericUpDownExposureManual;
        private System.Windows.Forms.Label labelExposureValue;
        private System.Windows.Forms.CheckBox checkBox_GainAuto;
        private System.Windows.Forms.NumericUpDown numericUpDownGain;
        private System.Windows.Forms.Label labelGainValue;
        private System.Windows.Forms.NumericUpDown numericUpDownFramerate;
        private System.Windows.Forms.Label labelFramerate;
        private System.Windows.Forms.Label label_mask;
        private System.Windows.Forms.Label labelContrast;
        private System.Windows.Forms.TrackBar trackBarContrast;
        private System.Windows.Forms.Label labelBrightness;
        private System.Windows.Forms.TrackBar trackBarBrightness;
        private System.Windows.Forms.NumericUpDown numericUpDownContrast;
        private System.Windows.Forms.NumericUpDown numericUpDownBrightness;
        private System.Windows.Forms.Label labelGateRadiusPx;
        private System.Windows.Forms.NumericUpDown numericUpDownGateRadiusPx;
         private System.Windows.Forms.CheckBox checkBoxShowMaskOverlay;
         private System.Windows.Forms.CheckBox checkBoxUseStarMask;
        private System.Windows.Forms.Label labelFocalLength;
        private System.Windows.Forms.CheckBox checkBoxGrid;
        private System.Windows.Forms.NumericUpDown numericUpDown1;
        private System.Windows.Forms.NumericUpDown numericUpDown2;
    }
}

