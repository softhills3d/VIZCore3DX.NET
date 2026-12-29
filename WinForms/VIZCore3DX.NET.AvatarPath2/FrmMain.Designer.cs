namespace VIZCore3DX.NET.AvatarPath2
{
    partial class FrmMain
    {
        /// <summary>
        /// 필수 디자이너 변수입니다.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 사용 중인 모든 리소스를 정리합니다.
        /// </summary>
        /// <param name="disposing">관리되는 리소스를 삭제해야 하면 true이고, 그렇지 않으면 false입니다.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        #region Windows Form 디자이너에서 생성한 코드

        /// <summary>
        /// 디자이너 지원에 필요한 메서드입니다.
        /// 이 메서드의 내용을 코드 편집기로 수정하지 마세요.
        /// </summary>
        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.grpModel = new System.Windows.Forms.GroupBox();
            this.grpAvatar = new System.Windows.Forms.GroupBox();
            this.grpBar = new System.Windows.Forms.GroupBox();
            this.grpPath = new System.Windows.Forms.GroupBox();
            this.btnOpenModel = new System.Windows.Forms.Button();
            this.btnOpenTimeline = new System.Windows.Forms.Button();
            this.btnSaveTimeline = new System.Windows.Forms.Button();
            this.btnAddAvatar = new System.Windows.Forms.Button();
            this.btnMoveHome = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.btnColor = new System.Windows.Forms.Button();
            this.btnRemoveAvatar = new System.Windows.Forms.Button();
            this.chkFollow = new System.Windows.Forms.CheckBox();
            this.lblStart = new System.Windows.Forms.Label();
            this.numStart = new System.Windows.Forms.NumericUpDown();
            this.lblDuration = new System.Windows.Forms.Label();
            this.numDuration = new System.Windows.Forms.NumericUpDown();
            this.lblStartPosture = new System.Windows.Forms.Label();
            this.cmbStartPosture = new System.Windows.Forms.ComboBox();
            this.lblPosture = new System.Windows.Forms.Label();
            this.cmbPosture = new System.Windows.Forms.ComboBox();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.btnNormalSpeed = new System.Windows.Forms.Button();
            this.chkAutoTime = new System.Windows.Forms.CheckBox();
            this.chkPick = new System.Windows.Forms.CheckBox();
            this.btnAddHere = new System.Windows.Forms.Button();
            this.lstPoints = new System.Windows.Forms.ListBox();
            this.btnRemovePoint = new System.Windows.Forms.Button();
            this.btnClearPoints = new System.Windows.Forms.Button();
            this.chkShowPath = new System.Windows.Forms.CheckBox();
            this.lblClimb = new System.Windows.Forms.Label();
            this.numClimb = new System.Windows.Forms.NumericUpDown();
            this.lblSlope = new System.Windows.Forms.Label();
            this.numSlope = new System.Windows.Forms.NumericUpDown();
            this.btnTrace = new System.Windows.Forms.Button();
            this.btnTraceAll = new System.Windows.Forms.Button();
            this.btnClearTrace = new System.Windows.Forms.Button();
            this.lblTrace = new System.Windows.Forms.Label();
            this.lblPathHint = new System.Windows.Forms.Label();
            this.btnPlay = new System.Windows.Forms.Button();
            this.btnRewind = new System.Windows.Forms.Button();
            this.lblTime = new System.Windows.Forms.Label();
            this.chkLoop = new System.Windows.Forms.CheckBox();
            this.btnAddMove = new System.Windows.Forms.Button();
            this.btnAddStay = new System.Windows.Forms.Button();
            this.btnDeleteBar = new System.Windows.Forms.Button();
            this.btnCopyBar = new System.Windows.Forms.Button();
            this.btnPasteBar = new System.Windows.Forms.Button();
            this.numGap = new System.Windows.Forms.NumericUpDown();
            this.lblGap = new System.Windows.Forms.Label();
            this.btnSpread = new System.Windows.Forms.Button();
            this.btnFit = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTransport = new System.Windows.Forms.Panel();
            this.dlgOpenTimeline = new System.Windows.Forms.OpenFileDialog();
            this.dlgSaveTimeline = new System.Windows.Forms.SaveFileDialog();
            this.dlgColor = new System.Windows.Forms.ColorDialog();
            this.timeline = new VIZCore3DX.NET.AvatarPath2.TimelineControl();
            this.tmrPlay = new System.Windows.Forms.Timer(this.components);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStart)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClimb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlope)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGap)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            this.grpModel.SuspendLayout();
            this.grpAvatar.SuspendLayout();
            this.grpBar.SuspendLayout();
            this.grpPath.SuspendLayout();
            this.pnlTransport.SuspendLayout();
            this.SuspendLayout();
            //
            // splitContainer1
            //
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer1.Location = new System.Drawing.Point(0, 0);
            this.splitContainer1.Name = "splitContainer1";
            //
            // splitContainer1.Panel1
            //
            this.splitContainer1.Panel1.Controls.Add(this.grpPath);
            this.splitContainer1.Panel1.Controls.Add(this.grpBar);
            this.splitContainer1.Panel1.Controls.Add(this.grpAvatar);
            this.splitContainer1.Panel1.Controls.Add(this.grpModel);
            this.splitContainer1.Panel1.Controls.Add(this.lblStatus);
            this.splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(8);
            //
            // splitContainer1.Panel2
            //
            this.splitContainer1.Panel2.Controls.Add(this.splitContainer2);
            this.splitContainer1.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.SplitterDistance = 360;
            this.splitContainer1.TabIndex = 0;
            //
            // splitContainer2
            //
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            this.splitContainer2.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitContainer2.Panel2
            //
            this.splitContainer2.Panel2.Controls.Add(this.timeline);
            this.splitContainer2.Panel2.Controls.Add(this.pnlTransport);
            this.splitContainer2.Size = new System.Drawing.Size(1036, 800);
            this.splitContainer2.SplitterDistance = 580;
            this.splitContainer2.TabIndex = 0;
            //
            // grpModel
            //
            this.grpModel.Controls.Add(this.btnSaveTimeline);
            this.grpModel.Controls.Add(this.btnOpenTimeline);
            this.grpModel.Controls.Add(this.btnOpenModel);
            this.grpModel.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpModel.Location = new System.Drawing.Point(8, 8);
            this.grpModel.Name = "grpModel";
            this.grpModel.Size = new System.Drawing.Size(344, 52);
            this.grpModel.TabIndex = 0;
            this.grpModel.TabStop = false;
            this.grpModel.Text = "1. 모델 · 파일";
            //
            // grpAvatar
            //
            this.grpAvatar.Controls.Add(this.chkFollow);
            this.grpAvatar.Controls.Add(this.btnRemoveAvatar);
            this.grpAvatar.Controls.Add(this.btnColor);
            this.grpAvatar.Controls.Add(this.txtName);
            this.grpAvatar.Controls.Add(this.lblName);
            this.grpAvatar.Controls.Add(this.btnMoveHome);
            this.grpAvatar.Controls.Add(this.btnAddAvatar);
            this.grpAvatar.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAvatar.Location = new System.Drawing.Point(8, 60);
            this.grpAvatar.Name = "grpAvatar";
            this.grpAvatar.Size = new System.Drawing.Size(344, 106);
            this.grpAvatar.TabIndex = 1;
            this.grpAvatar.TabStop = false;
            this.grpAvatar.Text = "2. 아바타";
            //
            // grpBar
            //
            this.grpBar.Controls.Add(this.chkAutoTime);
            this.grpBar.Controls.Add(this.btnNormalSpeed);
            this.grpBar.Controls.Add(this.lblSpeed);
            this.grpBar.Controls.Add(this.cmbPosture);
            this.grpBar.Controls.Add(this.lblPosture);
            this.grpBar.Controls.Add(this.cmbStartPosture);
            this.grpBar.Controls.Add(this.lblStartPosture);
            this.grpBar.Controls.Add(this.numDuration);
            this.grpBar.Controls.Add(this.lblDuration);
            this.grpBar.Controls.Add(this.numStart);
            this.grpBar.Controls.Add(this.lblStart);
            this.grpBar.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpBar.Location = new System.Drawing.Point(8, 166);
            this.grpBar.Name = "grpBar";
            this.grpBar.Size = new System.Drawing.Size(344, 168);
            this.grpBar.TabIndex = 2;
            this.grpBar.TabStop = false;
            this.grpBar.Text = "3. 막대";
            //
            // grpPath
            //
            this.grpPath.Controls.Add(this.lblPathHint);
            this.grpPath.Controls.Add(this.lblTrace);
            this.grpPath.Controls.Add(this.btnClearTrace);
            this.grpPath.Controls.Add(this.btnTraceAll);
            this.grpPath.Controls.Add(this.btnTrace);
            this.grpPath.Controls.Add(this.numSlope);
            this.grpPath.Controls.Add(this.lblSlope);
            this.grpPath.Controls.Add(this.numClimb);
            this.grpPath.Controls.Add(this.lblClimb);
            this.grpPath.Controls.Add(this.chkShowPath);
            this.grpPath.Controls.Add(this.btnClearPoints);
            this.grpPath.Controls.Add(this.btnRemovePoint);
            this.grpPath.Controls.Add(this.lstPoints);
            this.grpPath.Controls.Add(this.btnAddHere);
            this.grpPath.Controls.Add(this.chkPick);
            this.grpPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPath.Location = new System.Drawing.Point(8, 334);
            this.grpPath.Name = "grpPath";
            this.grpPath.Size = new System.Drawing.Size(344, 436);
            this.grpPath.TabIndex = 3;
            this.grpPath.TabStop = false;
            this.grpPath.Text = "4. 경로";
            //
            // pnlTransport
            //
            this.pnlTransport.Controls.Add(this.btnFit);
            this.pnlTransport.Controls.Add(this.btnSpread);
            this.pnlTransport.Controls.Add(this.lblGap);
            this.pnlTransport.Controls.Add(this.numGap);
            this.pnlTransport.Controls.Add(this.btnPasteBar);
            this.pnlTransport.Controls.Add(this.btnCopyBar);
            this.pnlTransport.Controls.Add(this.btnDeleteBar);
            this.pnlTransport.Controls.Add(this.btnAddStay);
            this.pnlTransport.Controls.Add(this.btnAddMove);
            this.pnlTransport.Controls.Add(this.chkLoop);
            this.pnlTransport.Controls.Add(this.lblTime);
            this.pnlTransport.Controls.Add(this.btnRewind);
            this.pnlTransport.Controls.Add(this.btnPlay);
            this.pnlTransport.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTransport.Location = new System.Drawing.Point(0, 0);
            this.pnlTransport.Name = "pnlTransport";
            this.pnlTransport.Size = new System.Drawing.Size(1036, 33);
            this.pnlTransport.TabIndex = 0;
            //
            // btnOpenModel
            //
            this.btnOpenModel.Location = new System.Drawing.Point(12, 19);
            this.btnOpenModel.Name = "btnOpenModel";
            this.btnOpenModel.Size = new System.Drawing.Size(100, 23);
            this.btnOpenModel.TabIndex = 0;
            this.btnOpenModel.Text = "모델 열기";
            this.btnOpenModel.UseVisualStyleBackColor = true;
            this.btnOpenModel.Click += new System.EventHandler(this.btnOpenModel_Click);
            //
            // btnOpenTimeline
            //
            this.btnOpenTimeline.Location = new System.Drawing.Point(122, 19);
            this.btnOpenTimeline.Name = "btnOpenTimeline";
            this.btnOpenTimeline.Size = new System.Drawing.Size(100, 23);
            this.btnOpenTimeline.TabIndex = 1;
            this.btnOpenTimeline.Text = "타임라인 열기";
            this.btnOpenTimeline.UseVisualStyleBackColor = true;
            this.btnOpenTimeline.Click += new System.EventHandler(this.btnOpenTimeline_Click);
            //
            // btnSaveTimeline
            //
            this.btnSaveTimeline.Location = new System.Drawing.Point(232, 19);
            this.btnSaveTimeline.Name = "btnSaveTimeline";
            this.btnSaveTimeline.Size = new System.Drawing.Size(100, 23);
            this.btnSaveTimeline.TabIndex = 2;
            this.btnSaveTimeline.Text = "타임라인 저장";
            this.btnSaveTimeline.UseVisualStyleBackColor = true;
            this.btnSaveTimeline.Click += new System.EventHandler(this.btnSaveTimeline_Click);
            //
            // btnAddAvatar
            //
            this.btnAddAvatar.Location = new System.Drawing.Point(12, 20);
            this.btnAddAvatar.Name = "btnAddAvatar";
            this.btnAddAvatar.Size = new System.Drawing.Size(156, 23);
            this.btnAddAvatar.TabIndex = 0;
            this.btnAddAvatar.Text = "아바타 추가 (화면 클릭)";
            this.btnAddAvatar.UseVisualStyleBackColor = true;
            this.btnAddAvatar.Click += new System.EventHandler(this.btnAddAvatar_Click);
            //
            // btnMoveHome
            //
            this.btnMoveHome.Location = new System.Drawing.Point(176, 20);
            this.btnMoveHome.Name = "btnMoveHome";
            this.btnMoveHome.Size = new System.Drawing.Size(156, 23);
            this.btnMoveHome.TabIndex = 1;
            this.btnMoveHome.Text = "시작 자리 옮기기";
            this.btnMoveHome.UseVisualStyleBackColor = true;
            this.btnMoveHome.Click += new System.EventHandler(this.btnMoveHome_Click);
            //
            // lblName
            //
            this.lblName.Location = new System.Drawing.Point(12, 49);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(34, 21);
            this.lblName.TabIndex = 2;
            this.lblName.Text = "이름";
            this.lblName.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // txtName
            //
            this.txtName.Location = new System.Drawing.Point(50, 49);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(118, 21);
            this.txtName.TabIndex = 3;
            this.txtName.TextChanged += new System.EventHandler(this.txtName_TextChanged);
            //
            // btnColor
            //
            this.btnColor.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnColor.Location = new System.Drawing.Point(176, 48);
            this.btnColor.Name = "btnColor";
            this.btnColor.Size = new System.Drawing.Size(74, 23);
            this.btnColor.TabIndex = 4;
            this.btnColor.Text = "색";
            this.btnColor.UseVisualStyleBackColor = false;
            this.btnColor.Click += new System.EventHandler(this.btnColor_Click);
            //
            // btnRemoveAvatar
            //
            this.btnRemoveAvatar.Location = new System.Drawing.Point(258, 48);
            this.btnRemoveAvatar.Name = "btnRemoveAvatar";
            this.btnRemoveAvatar.Size = new System.Drawing.Size(74, 23);
            this.btnRemoveAvatar.TabIndex = 5;
            this.btnRemoveAvatar.Text = "삭제";
            this.btnRemoveAvatar.UseVisualStyleBackColor = true;
            this.btnRemoveAvatar.Click += new System.EventHandler(this.btnRemoveAvatar_Click);
            //
            // chkFollow
            //
            this.chkFollow.Location = new System.Drawing.Point(12, 79);
            this.chkFollow.Name = "chkFollow";
            this.chkFollow.Size = new System.Drawing.Size(320, 18);
            this.chkFollow.TabIndex = 6;
            this.chkFollow.Text = "재생할 때 카메라가 고른 아바타를 따라가기";
            this.chkFollow.UseVisualStyleBackColor = true;
            this.chkFollow.CheckedChanged += new System.EventHandler(this.chkFollow_CheckedChanged);
            //
            // lblStart
            //
            this.lblStart.Location = new System.Drawing.Point(12, 20);
            this.lblStart.Name = "lblStart";
            this.lblStart.Size = new System.Drawing.Size(56, 21);
            this.lblStart.TabIndex = 0;
            this.lblStart.Text = "시작 (초)";
            this.lblStart.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numStart
            //
            this.numStart.DecimalPlaces = 1;
            this.numStart.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numStart.Location = new System.Drawing.Point(72, 20);
            this.numStart.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.numStart.Name = "numStart";
            this.numStart.Size = new System.Drawing.Size(90, 21);
            this.numStart.TabIndex = 1;
            this.numStart.Value = new decimal(new int[] {
            0,
            0,
            0,
            0});
            this.numStart.ValueChanged += new System.EventHandler(this.numTime_ValueChanged);
            //
            // lblDuration
            //
            this.lblDuration.Location = new System.Drawing.Point(176, 20);
            this.lblDuration.Name = "lblDuration";
            this.lblDuration.Size = new System.Drawing.Size(56, 21);
            this.lblDuration.TabIndex = 2;
            this.lblDuration.Text = "길이 (초)";
            this.lblDuration.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numDuration
            //
            this.numDuration.DecimalPlaces = 1;
            this.numDuration.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numDuration.Location = new System.Drawing.Point(236, 20);
            this.numDuration.Maximum = new decimal(new int[] {
            3600,
            0,
            0,
            0});
            this.numDuration.Minimum = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numDuration.Name = "numDuration";
            this.numDuration.Size = new System.Drawing.Size(96, 21);
            this.numDuration.TabIndex = 3;
            this.numDuration.Value = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numDuration.ValueChanged += new System.EventHandler(this.numTime_ValueChanged);
            //
            // lblStartPosture
            //
            this.lblStartPosture.Location = new System.Drawing.Point(12, 49);
            this.lblStartPosture.Name = "lblStartPosture";
            this.lblStartPosture.Size = new System.Drawing.Size(80, 21);
            this.lblStartPosture.TabIndex = 4;
            this.lblStartPosture.Text = "시작 전 자세";
            this.lblStartPosture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cmbStartPosture
            //
            this.cmbStartPosture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbStartPosture.Location = new System.Drawing.Point(96, 49);
            this.cmbStartPosture.Name = "cmbStartPosture";
            this.cmbStartPosture.Size = new System.Drawing.Size(236, 20);
            this.cmbStartPosture.TabIndex = 5;
            this.cmbStartPosture.SelectedIndexChanged += new System.EventHandler(this.cmbPosture_SelectedIndexChanged);
            //
            // lblPosture
            //
            this.lblPosture.Location = new System.Drawing.Point(12, 77);
            this.lblPosture.Name = "lblPosture";
            this.lblPosture.Size = new System.Drawing.Size(80, 21);
            this.lblPosture.TabIndex = 6;
            this.lblPosture.Text = "이동 자세";
            this.lblPosture.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // cmbPosture
            //
            this.cmbPosture.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPosture.Location = new System.Drawing.Point(96, 77);
            this.cmbPosture.Name = "cmbPosture";
            this.cmbPosture.Size = new System.Drawing.Size(236, 20);
            this.cmbPosture.TabIndex = 7;
            this.cmbPosture.SelectedIndexChanged += new System.EventHandler(this.cmbPosture_SelectedIndexChanged);
            //
            // lblSpeed
            //
            this.lblSpeed.Location = new System.Drawing.Point(12, 106);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(200, 21);
            this.lblSpeed.TabIndex = 8;
            this.lblSpeed.Text = "";
            this.lblSpeed.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnNormalSpeed
            //
            this.btnNormalSpeed.Location = new System.Drawing.Point(216, 105);
            this.btnNormalSpeed.Name = "btnNormalSpeed";
            this.btnNormalSpeed.Size = new System.Drawing.Size(116, 23);
            this.btnNormalSpeed.TabIndex = 9;
            this.btnNormalSpeed.Text = "보통 속도로 맞춤";
            this.btnNormalSpeed.UseVisualStyleBackColor = true;
            this.btnNormalSpeed.Click += new System.EventHandler(this.btnNormalSpeed_Click);
            //
            // chkAutoTime
            //
            this.chkAutoTime.Checked = true;
            this.chkAutoTime.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoTime.Location = new System.Drawing.Point(12, 138);
            this.chkAutoTime.Name = "chkAutoTime";
            this.chkAutoTime.Size = new System.Drawing.Size(320, 18);
            this.chkAutoTime.TabIndex = 10;
            this.chkAutoTime.Text = "경유점을 바꾸면 보통 속도로 길이 맞춤";
            this.chkAutoTime.UseVisualStyleBackColor = true;
            //
            // chkPick
            //
            this.chkPick.Appearance = System.Windows.Forms.Appearance.Button;
            this.chkPick.Location = new System.Drawing.Point(12, 20);
            this.chkPick.Name = "chkPick";
            this.chkPick.Size = new System.Drawing.Size(156, 23);
            this.chkPick.TabIndex = 0;
            this.chkPick.Text = "화면에서 찍기";
            this.chkPick.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.chkPick.UseVisualStyleBackColor = true;
            this.chkPick.CheckedChanged += new System.EventHandler(this.chkPick_CheckedChanged);
            //
            // btnAddHere
            //
            this.btnAddHere.Location = new System.Drawing.Point(176, 20);
            this.btnAddHere.Name = "btnAddHere";
            this.btnAddHere.Size = new System.Drawing.Size(156, 23);
            this.btnAddHere.TabIndex = 1;
            this.btnAddHere.Text = "아바타 자리 추가";
            this.btnAddHere.UseVisualStyleBackColor = true;
            this.btnAddHere.Click += new System.EventHandler(this.btnAddHere_Click);
            //
            // lstPoints
            //
            this.lstPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.lstPoints.FormattingEnabled = true;
            this.lstPoints.IntegralHeight = false;
            this.lstPoints.ItemHeight = 12;
            this.lstPoints.Location = new System.Drawing.Point(12, 51);
            this.lstPoints.Name = "lstPoints";
            this.lstPoints.Size = new System.Drawing.Size(320, 220);
            this.lstPoints.TabIndex = 2;
            this.lstPoints.SelectedIndexChanged += new System.EventHandler(this.lstPoints_SelectedIndexChanged);
            //
            // btnRemovePoint
            //
            this.btnRemovePoint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnRemovePoint.Location = new System.Drawing.Point(12, 279);
            this.btnRemovePoint.Name = "btnRemovePoint";
            this.btnRemovePoint.Size = new System.Drawing.Size(74, 23);
            this.btnRemovePoint.TabIndex = 3;
            this.btnRemovePoint.Text = "삭제";
            this.btnRemovePoint.UseVisualStyleBackColor = true;
            this.btnRemovePoint.Click += new System.EventHandler(this.btnRemovePoint_Click);
            //
            // btnClearPoints
            //
            this.btnClearPoints.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClearPoints.Location = new System.Drawing.Point(94, 279);
            this.btnClearPoints.Name = "btnClearPoints";
            this.btnClearPoints.Size = new System.Drawing.Size(74, 23);
            this.btnClearPoints.TabIndex = 4;
            this.btnClearPoints.Text = "전체 삭제";
            this.btnClearPoints.UseVisualStyleBackColor = true;
            this.btnClearPoints.Click += new System.EventHandler(this.btnClearPoints_Click);
            //
            // chkShowPath
            //
            this.chkShowPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkShowPath.Checked = true;
            this.chkShowPath.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowPath.Location = new System.Drawing.Point(184, 282);
            this.chkShowPath.Name = "chkShowPath";
            this.chkShowPath.Size = new System.Drawing.Size(148, 18);
            this.chkShowPath.TabIndex = 5;
            this.chkShowPath.Text = "경로 표시";
            this.chkShowPath.UseVisualStyleBackColor = true;
            this.chkShowPath.CheckedChanged += new System.EventHandler(this.chkShowPath_CheckedChanged);
            //
            // lblClimb
            //
            this.lblClimb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblClimb.Location = new System.Drawing.Point(12, 312);
            this.lblClimb.Name = "lblClimb";
            this.lblClimb.Size = new System.Drawing.Size(84, 21);
            this.lblClimb.TabIndex = 6;
            this.lblClimb.Text = "오를 턱 (mm)";
            this.lblClimb.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numClimb
            //
            this.numClimb.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numClimb.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numClimb.Location = new System.Drawing.Point(98, 312);
            this.numClimb.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numClimb.Name = "numClimb";
            this.numClimb.Size = new System.Drawing.Size(70, 21);
            this.numClimb.TabIndex = 7;
            this.numClimb.Value = new decimal(new int[] {
            400,
            0,
            0,
            0});
            //
            // lblSlope
            //
            this.lblSlope.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblSlope.Location = new System.Drawing.Point(176, 312);
            this.lblSlope.Name = "lblSlope";
            this.lblSlope.Size = new System.Drawing.Size(84, 21);
            this.lblSlope.TabIndex = 8;
            this.lblSlope.Text = "오를 경사 (도)";
            this.lblSlope.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // numSlope
            //
            this.numSlope.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.numSlope.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numSlope.Location = new System.Drawing.Point(262, 312);
            this.numSlope.Maximum = new decimal(new int[] {
            89,
            0,
            0,
            0});
            this.numSlope.Name = "numSlope";
            this.numSlope.Size = new System.Drawing.Size(70, 21);
            this.numSlope.TabIndex = 9;
            this.numSlope.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            //
            // btnTrace
            //
            this.btnTrace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTrace.Location = new System.Drawing.Point(12, 342);
            this.btnTrace.Name = "btnTrace";
            this.btnTrace.Size = new System.Drawing.Size(102, 23);
            this.btnTrace.TabIndex = 10;
            this.btnTrace.Text = "충돌 반영";
            this.btnTrace.UseVisualStyleBackColor = true;
            this.btnTrace.Click += new System.EventHandler(this.btnTrace_Click);
            //
            // btnTraceAll
            //
            this.btnTraceAll.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnTraceAll.Location = new System.Drawing.Point(121, 342);
            this.btnTraceAll.Name = "btnTraceAll";
            this.btnTraceAll.Size = new System.Drawing.Size(102, 23);
            this.btnTraceAll.TabIndex = 11;
            this.btnTraceAll.Text = "전체 충돌 반영";
            this.btnTraceAll.UseVisualStyleBackColor = true;
            this.btnTraceAll.Click += new System.EventHandler(this.btnTraceAll_Click);
            //
            // btnClearTrace
            //
            this.btnClearTrace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnClearTrace.Location = new System.Drawing.Point(230, 342);
            this.btnClearTrace.Name = "btnClearTrace";
            this.btnClearTrace.Size = new System.Drawing.Size(102, 23);
            this.btnClearTrace.TabIndex = 12;
            this.btnClearTrace.Text = "충돌 반영 풀기";
            this.btnClearTrace.UseVisualStyleBackColor = true;
            this.btnClearTrace.Click += new System.EventHandler(this.btnClearTrace_Click);
            //
            // lblTrace
            //
            this.lblTrace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTrace.Location = new System.Drawing.Point(12, 370);
            this.lblTrace.Name = "lblTrace";
            this.lblTrace.Size = new System.Drawing.Size(320, 21);
            this.lblTrace.TabIndex = 13;
            this.lblTrace.Text = "";
            this.lblTrace.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // lblPathHint
            //
            this.lblPathHint.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblPathHint.ForeColor = System.Drawing.SystemColors.GrayText;
            this.lblPathHint.Location = new System.Drawing.Point(12, 394);
            this.lblPathHint.Name = "lblPathHint";
            this.lblPathHint.Size = new System.Drawing.Size(320, 30);
            this.lblPathHint.TabIndex = 14;
            this.lblPathHint.Text = "경로는 앞 막대가 끝난 자리에서 이어집니다.\r\n타임라인 빈 곳을 더블클릭하면 막대가 생깁니다.";
            this.lblPathHint.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnPlay
            //
            this.btnPlay.Location = new System.Drawing.Point(8, 5);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(70, 23);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "재생";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            //
            // btnRewind
            //
            this.btnRewind.Location = new System.Drawing.Point(82, 5);
            this.btnRewind.Name = "btnRewind";
            this.btnRewind.Size = new System.Drawing.Size(64, 23);
            this.btnRewind.TabIndex = 1;
            this.btnRewind.Text = "처음으로";
            this.btnRewind.UseVisualStyleBackColor = true;
            this.btnRewind.Click += new System.EventHandler(this.btnRewind_Click);
            //
            // lblTime
            //
            this.lblTime.Location = new System.Drawing.Point(154, 6);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(96, 21);
            this.lblTime.TabIndex = 2;
            this.lblTime.Text = "0.0 / 0.0초";
            this.lblTime.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // chkLoop
            //
            this.chkLoop.Location = new System.Drawing.Point(254, 8);
            this.chkLoop.Name = "chkLoop";
            this.chkLoop.Size = new System.Drawing.Size(50, 18);
            this.chkLoop.TabIndex = 3;
            this.chkLoop.Text = "반복";
            this.chkLoop.UseVisualStyleBackColor = true;
            //
            // btnAddMove
            //
            this.btnAddMove.Location = new System.Drawing.Point(316, 5);
            this.btnAddMove.Name = "btnAddMove";
            this.btnAddMove.Size = new System.Drawing.Size(60, 23);
            this.btnAddMove.TabIndex = 4;
            this.btnAddMove.Text = "+ 이동";
            this.btnAddMove.UseVisualStyleBackColor = true;
            this.btnAddMove.Click += new System.EventHandler(this.btnAddMove_Click);
            //
            // btnAddStay
            //
            this.btnAddStay.Location = new System.Drawing.Point(380, 5);
            this.btnAddStay.Name = "btnAddStay";
            this.btnAddStay.Size = new System.Drawing.Size(60, 23);
            this.btnAddStay.TabIndex = 5;
            this.btnAddStay.Text = "+ 대기";
            this.btnAddStay.UseVisualStyleBackColor = true;
            this.btnAddStay.Click += new System.EventHandler(this.btnAddStay_Click);
            //
            // btnDeleteBar
            //
            this.btnDeleteBar.Location = new System.Drawing.Point(444, 5);
            this.btnDeleteBar.Name = "btnDeleteBar";
            this.btnDeleteBar.Size = new System.Drawing.Size(46, 23);
            this.btnDeleteBar.TabIndex = 6;
            this.btnDeleteBar.Text = "삭제";
            this.btnDeleteBar.UseVisualStyleBackColor = true;
            this.btnDeleteBar.Click += new System.EventHandler(this.btnDeleteBar_Click);
            //
            // btnCopyBar
            //
            this.btnCopyBar.Location = new System.Drawing.Point(494, 5);
            this.btnCopyBar.Name = "btnCopyBar";
            this.btnCopyBar.Size = new System.Drawing.Size(46, 23);
            this.btnCopyBar.TabIndex = 7;
            this.btnCopyBar.Text = "복사";
            this.btnCopyBar.UseVisualStyleBackColor = true;
            this.btnCopyBar.Click += new System.EventHandler(this.btnCopyBar_Click);
            //
            // btnPasteBar
            //
            this.btnPasteBar.Location = new System.Drawing.Point(544, 5);
            this.btnPasteBar.Name = "btnPasteBar";
            this.btnPasteBar.Size = new System.Drawing.Size(64, 23);
            this.btnPasteBar.TabIndex = 8;
            this.btnPasteBar.Text = "붙여넣기";
            this.btnPasteBar.UseVisualStyleBackColor = true;
            this.btnPasteBar.Click += new System.EventHandler(this.btnPasteBar_Click);
            //
            // numGap
            //
            this.numGap.DecimalPlaces = 1;
            this.numGap.Increment = new decimal(new int[] {
            5,
            0,
            0,
            65536});
            this.numGap.Location = new System.Drawing.Point(622, 6);
            this.numGap.Maximum = new decimal(new int[] {
            600,
            0,
            0,
            0});
            this.numGap.Name = "numGap";
            this.numGap.Size = new System.Drawing.Size(50, 21);
            this.numGap.TabIndex = 9;
            this.numGap.Value = new decimal(new int[] {
            2,
            0,
            0,
            0});
            //
            // lblGap
            //
            this.lblGap.Location = new System.Drawing.Point(676, 6);
            this.lblGap.Name = "lblGap";
            this.lblGap.Size = new System.Drawing.Size(70, 21);
            this.lblGap.TabIndex = 10;
            this.lblGap.Text = "초 간격으로";
            this.lblGap.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // btnSpread
            //
            this.btnSpread.Location = new System.Drawing.Point(748, 5);
            this.btnSpread.Name = "btnSpread";
            this.btnSpread.Size = new System.Drawing.Size(126, 23);
            this.btnSpread.TabIndex = 11;
            this.btnSpread.Text = "다른 아바타에 복사";
            this.btnSpread.UseVisualStyleBackColor = true;
            this.btnSpread.Click += new System.EventHandler(this.btnSpread_Click);
            //
            // btnFit
            //
            this.btnFit.Location = new System.Drawing.Point(882, 5);
            this.btnFit.Name = "btnFit";
            this.btnFit.Size = new System.Drawing.Size(76, 23);
            this.btnFit.TabIndex = 12;
            this.btnFit.Text = "전체 보기";
            this.btnFit.UseVisualStyleBackColor = true;
            this.btnFit.Click += new System.EventHandler(this.btnFit_Click);
            //
            // lblStatus
            //
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(8, 770);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(344, 22);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // timeline
            //
            this.timeline.Dock = System.Windows.Forms.DockStyle.Fill;
            this.timeline.Location = new System.Drawing.Point(0, 33);
            this.timeline.Name = "timeline";
            this.timeline.Size = new System.Drawing.Size(1036, 183);
            this.timeline.TabIndex = 1;
            this.timeline.SelectionChanged += new System.EventHandler(this.timeline_SelectionChanged);
            this.timeline.TimeChanged += new System.EventHandler(this.timeline_TimeChanged);
            this.timeline.BarChanging += new System.EventHandler(this.timeline_BarChanging);
            this.timeline.BarChanged += new System.EventHandler(this.timeline_BarChanged);
            this.timeline.DeleteRequested += new System.EventHandler(this.btnDeleteBar_Click);
            this.timeline.CopyRequested += new System.EventHandler(this.btnCopyBar_Click);
            this.timeline.PasteRequested += new System.EventHandler(this.btnPasteBar_Click);
            this.timeline.EmptyDoubleClick += new System.Action<double>(this.timeline_EmptyDoubleClick);
            //
            // tmrPlay
            //
            this.tmrPlay.Tick += new System.EventHandler(this.tmrPlay_Tick);
            //
            // dlgOpenTimeline
            //
            this.dlgOpenTimeline.DefaultExt = "xml";
            this.dlgOpenTimeline.Filter = "아바타 타임라인 (*.xml)|*.xml";
            //
            // dlgSaveTimeline
            //
            this.dlgSaveTimeline.DefaultExt = "xml";
            this.dlgSaveTimeline.Filter = "아바타 타임라인 (*.xml)|*.xml";
            //
            // dlgColor
            //
            this.dlgColor.FullOpen = true;
            //
            // FrmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VIZCore3DX.NET.AvatarPath2";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            this.splitContainer1.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            this.splitContainer2.ResumeLayout(false);
            this.grpModel.ResumeLayout(false);
            this.grpAvatar.ResumeLayout(false);
            this.grpBar.ResumeLayout(false);
            this.grpPath.ResumeLayout(false);
            this.pnlTransport.ResumeLayout(false);
            this.grpModel.PerformLayout();
            this.grpAvatar.PerformLayout();
            this.grpBar.PerformLayout();
            this.grpPath.PerformLayout();
            this.pnlTransport.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numStart)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDuration)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClimb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlope)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numGap)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.GroupBox grpModel;
        private System.Windows.Forms.GroupBox grpAvatar;
        private System.Windows.Forms.GroupBox grpBar;
        private System.Windows.Forms.GroupBox grpPath;
        private System.Windows.Forms.Button btnOpenModel;
        private System.Windows.Forms.Button btnOpenTimeline;
        private System.Windows.Forms.Button btnSaveTimeline;
        private System.Windows.Forms.Button btnAddAvatar;
        private System.Windows.Forms.Button btnMoveHome;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Button btnColor;
        private System.Windows.Forms.Button btnRemoveAvatar;
        private System.Windows.Forms.CheckBox chkFollow;
        private System.Windows.Forms.Label lblStart;
        private System.Windows.Forms.NumericUpDown numStart;
        private System.Windows.Forms.Label lblDuration;
        private System.Windows.Forms.NumericUpDown numDuration;
        private System.Windows.Forms.Label lblStartPosture;
        private System.Windows.Forms.ComboBox cmbStartPosture;
        private System.Windows.Forms.Label lblPosture;
        private System.Windows.Forms.ComboBox cmbPosture;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.Button btnNormalSpeed;
        private System.Windows.Forms.CheckBox chkAutoTime;
        private System.Windows.Forms.CheckBox chkPick;
        private System.Windows.Forms.Button btnAddHere;
        private System.Windows.Forms.ListBox lstPoints;
        private System.Windows.Forms.Button btnRemovePoint;
        private System.Windows.Forms.Button btnClearPoints;
        private System.Windows.Forms.CheckBox chkShowPath;
        private System.Windows.Forms.Label lblClimb;
        private System.Windows.Forms.NumericUpDown numClimb;
        private System.Windows.Forms.Label lblSlope;
        private System.Windows.Forms.NumericUpDown numSlope;
        private System.Windows.Forms.Button btnTrace;
        private System.Windows.Forms.Button btnTraceAll;
        private System.Windows.Forms.Button btnClearTrace;
        private System.Windows.Forms.Label lblTrace;
        private System.Windows.Forms.Label lblPathHint;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnRewind;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.CheckBox chkLoop;
        private System.Windows.Forms.Button btnAddMove;
        private System.Windows.Forms.Button btnAddStay;
        private System.Windows.Forms.Button btnDeleteBar;
        private System.Windows.Forms.Button btnCopyBar;
        private System.Windows.Forms.Button btnPasteBar;
        private System.Windows.Forms.NumericUpDown numGap;
        private System.Windows.Forms.Label lblGap;
        private System.Windows.Forms.Button btnSpread;
        private System.Windows.Forms.Button btnFit;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Panel pnlTransport;
        private VIZCore3DX.NET.AvatarPath2.TimelineControl timeline;
        private System.Windows.Forms.Timer tmrPlay;
        private System.Windows.Forms.OpenFileDialog dlgOpenTimeline;
        private System.Windows.Forms.SaveFileDialog dlgSaveTimeline;
        private System.Windows.Forms.ColorDialog dlgColor;
    }
}
