namespace VIZCore3DX.NET.AvatarPath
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
            this.grpPath = new System.Windows.Forms.GroupBox();
            this.btnOpenPath = new System.Windows.Forms.Button();
            this.btnCorrect = new System.Windows.Forms.Button();
            this.btnSavePath = new System.Windows.Forms.Button();
            this.chkShowPath = new System.Windows.Forms.CheckBox();
            this.lstWaypoints = new System.Windows.Forms.ListBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpAvatar = new System.Windows.Forms.GroupBox();
            this.lblAvatarHint = new System.Windows.Forms.Label();
            this.chkAddOnRelocate = new System.Windows.Forms.CheckBox();
            this.btnRelocate = new System.Windows.Forms.Button();
            this.btnAvatarMode = new System.Windows.Forms.Button();
            this.btnPlace = new System.Windows.Forms.Button();
            this.grpModel = new System.Windows.Forms.GroupBox();
            this.lblModelHint = new System.Windows.Forms.Label();
            this.btnOpenModel = new System.Windows.Forms.Button();
            this.grpPlay = new System.Windows.Forms.GroupBox();
            this.chkFollow = new System.Windows.Forms.CheckBox();
            this.chkCollision = new System.Windows.Forms.CheckBox();
            this.numSpeed = new System.Windows.Forms.NumericUpDown();
            this.lblClimb = new System.Windows.Forms.Label();
            this.numClimb = new System.Windows.Forms.NumericUpDown();
            this.lblSlope = new System.Windows.Forms.Label();
            this.numSlope = new System.Windows.Forms.NumericUpDown();
            this.lblSpeed = new System.Windows.Forms.Label();
            this.btnRewind = new System.Windows.Forms.Button();
            this.btnPause = new System.Windows.Forms.Button();
            this.btnPlay = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.tmrPlay = new System.Windows.Forms.Timer(this.components);
            this.dlgOpenPath = new System.Windows.Forms.OpenFileDialog();
            this.dlgSavePath = new System.Windows.Forms.SaveFileDialog();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.grpPath.SuspendLayout();
            this.grpAvatar.SuspendLayout();
            this.grpModel.SuspendLayout();
            this.grpPlay.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClimb)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlope)).BeginInit();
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
            this.splitContainer1.Panel1.Controls.Add(this.grpAvatar);
            this.splitContainer1.Panel1.Controls.Add(this.grpModel);
            this.splitContainer1.Panel1.Controls.Add(this.grpPlay);
            this.splitContainer1.Panel1.Controls.Add(this.lblStatus);
            this.splitContainer1.Panel1.Padding = new System.Windows.Forms.Padding(8);
            this.splitContainer1.Size = new System.Drawing.Size(1400, 800);
            this.splitContainer1.SplitterDistance = 360;
            this.splitContainer1.TabIndex = 0;
            //
            // grpPath
            //
            this.grpPath.Controls.Add(this.btnOpenPath);
            this.grpPath.Controls.Add(this.btnSavePath);
            this.grpPath.Controls.Add(this.btnCorrect);
            this.grpPath.Controls.Add(this.chkShowPath);
            this.grpPath.Controls.Add(this.lstWaypoints);
            this.grpPath.Controls.Add(this.btnClear);
            this.grpPath.Controls.Add(this.btnRemove);
            this.grpPath.Controls.Add(this.btnAdd);
            this.grpPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPath.Location = new System.Drawing.Point(8, 229);
            this.grpPath.Name = "grpPath";
            this.grpPath.Size = new System.Drawing.Size(344, 379);
            this.grpPath.TabIndex = 2;
            this.grpPath.TabStop = false;
            this.grpPath.Text = "3. 경로";
            //
            // btnOpenPath
            //
            this.btnOpenPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenPath.Location = new System.Drawing.Point(176, 341);
            this.btnOpenPath.Name = "btnOpenPath";
            this.btnOpenPath.Size = new System.Drawing.Size(156, 23);
            this.btnOpenPath.TabIndex = 7;
            this.btnOpenPath.Text = "경로 열기";
            this.btnOpenPath.UseVisualStyleBackColor = true;
            this.btnOpenPath.Click += new System.EventHandler(this.btnOpenPath_Click);
            //
            // btnSavePath
            //
            this.btnSavePath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSavePath.Location = new System.Drawing.Point(12, 341);
            this.btnSavePath.Name = "btnSavePath";
            this.btnSavePath.Size = new System.Drawing.Size(156, 23);
            this.btnSavePath.TabIndex = 6;
            this.btnSavePath.Text = "경로 저장";
            this.btnSavePath.UseVisualStyleBackColor = true;
            this.btnSavePath.Click += new System.EventHandler(this.btnSavePath_Click);
            //
            // btnCorrect
            //
            this.btnCorrect.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnCorrect.Location = new System.Drawing.Point(176, 309);
            this.btnCorrect.Name = "btnCorrect";
            this.btnCorrect.Size = new System.Drawing.Size(156, 23);
            this.btnCorrect.TabIndex = 5;
            this.btnCorrect.Text = "보정 경로로 바꾸기";
            this.btnCorrect.UseVisualStyleBackColor = true;
            this.btnCorrect.Click += new System.EventHandler(this.btnCorrect_Click);
            //
            // chkShowPath
            //
            this.chkShowPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkShowPath.AutoSize = true;
            this.chkShowPath.Checked = true;
            this.chkShowPath.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowPath.Location = new System.Drawing.Point(12, 313);
            this.chkShowPath.Name = "chkShowPath";
            this.chkShowPath.Size = new System.Drawing.Size(72, 16);
            this.chkShowPath.TabIndex = 4;
            this.chkShowPath.Text = "경로 표시";
            this.chkShowPath.UseVisualStyleBackColor = true;
            this.chkShowPath.CheckedChanged += new System.EventHandler(this.chkShowPath_CheckedChanged);
            //
            // lstWaypoints
            //
            this.lstWaypoints.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lstWaypoints.FormattingEnabled = true;
            this.lstWaypoints.IntegralHeight = false;
            this.lstWaypoints.ItemHeight = 12;
            this.lstWaypoints.Location = new System.Drawing.Point(12, 54);
            this.lstWaypoints.Name = "lstWaypoints";
            this.lstWaypoints.Size = new System.Drawing.Size(320, 249);
            this.lstWaypoints.TabIndex = 3;
            this.lstWaypoints.SelectedIndexChanged += new System.EventHandler(this.lstWaypoints_SelectedIndexChanged);
            this.lstWaypoints.DoubleClick += new System.EventHandler(this.lstWaypoints_DoubleClick);
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(258, 24);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(74, 23);
            this.btnClear.TabIndex = 2;
            this.btnClear.Text = "전체 삭제";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // btnRemove
            //
            this.btnRemove.Location = new System.Drawing.Point(176, 24);
            this.btnRemove.Name = "btnRemove";
            this.btnRemove.Size = new System.Drawing.Size(74, 23);
            this.btnRemove.TabIndex = 1;
            this.btnRemove.Text = "삭제";
            this.btnRemove.UseVisualStyleBackColor = true;
            this.btnRemove.Click += new System.EventHandler(this.btnRemove_Click);
            //
            // btnAdd
            //
            this.btnAdd.Location = new System.Drawing.Point(12, 24);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(156, 23);
            this.btnAdd.TabIndex = 0;
            this.btnAdd.Text = "현재 위치 추가";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);
            //
            // grpAvatar
            //
            this.grpAvatar.Controls.Add(this.lblAvatarHint);
            this.grpAvatar.Controls.Add(this.chkAddOnRelocate);
            this.grpAvatar.Controls.Add(this.btnRelocate);
            this.grpAvatar.Controls.Add(this.btnAvatarMode);
            this.grpAvatar.Controls.Add(this.btnPlace);
            this.grpAvatar.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAvatar.Location = new System.Drawing.Point(8, 104);
            this.grpAvatar.Name = "grpAvatar";
            this.grpAvatar.Size = new System.Drawing.Size(344, 125);
            this.grpAvatar.TabIndex = 1;
            this.grpAvatar.TabStop = false;
            this.grpAvatar.Text = "2. 아바타";
            //
            // lblAvatarHint
            //
            this.lblAvatarHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAvatarHint.Location = new System.Drawing.Point(12, 83);
            this.lblAvatarHint.Name = "lblAvatarHint";
            this.lblAvatarHint.Size = new System.Drawing.Size(320, 32);
            this.lblAvatarHint.TabIndex = 4;
            this.lblAvatarHint.Text = "바닥을 클릭해 놓습니다(설정에 따라 방향도 클릭).\r\n아바타 모드로 걷거나 [위치 다시 지정]으로 옮깁니다.";
            //
            // chkAddOnRelocate
            //
            this.chkAddOnRelocate.AutoSize = true;
            this.chkAddOnRelocate.Location = new System.Drawing.Point(178, 57);
            this.chkAddOnRelocate.Name = "chkAddOnRelocate";
            this.chkAddOnRelocate.Size = new System.Drawing.Size(132, 16);
            this.chkAddOnRelocate.TabIndex = 3;
            this.chkAddOnRelocate.Text = "옮기면 경유점 추가";
            this.chkAddOnRelocate.UseVisualStyleBackColor = true;
            this.chkAddOnRelocate.CheckedChanged += new System.EventHandler(this.chkAddOnRelocate_CheckedChanged);
            //
            // btnRelocate
            //
            this.btnRelocate.Location = new System.Drawing.Point(12, 53);
            this.btnRelocate.Name = "btnRelocate";
            this.btnRelocate.Size = new System.Drawing.Size(156, 23);
            this.btnRelocate.TabIndex = 2;
            this.btnRelocate.Text = "위치 다시 지정";
            this.btnRelocate.UseVisualStyleBackColor = true;
            this.btnRelocate.Click += new System.EventHandler(this.btnRelocate_Click);
            //
            // btnAvatarMode
            //
            this.btnAvatarMode.Location = new System.Drawing.Point(176, 24);
            this.btnAvatarMode.Name = "btnAvatarMode";
            this.btnAvatarMode.Size = new System.Drawing.Size(156, 23);
            this.btnAvatarMode.TabIndex = 1;
            this.btnAvatarMode.Text = "아바타 모드 켜기";
            this.btnAvatarMode.UseVisualStyleBackColor = true;
            this.btnAvatarMode.Click += new System.EventHandler(this.btnAvatarMode_Click);
            //
            // btnPlace
            //
            this.btnPlace.Location = new System.Drawing.Point(12, 24);
            this.btnPlace.Name = "btnPlace";
            this.btnPlace.Size = new System.Drawing.Size(156, 23);
            this.btnPlace.TabIndex = 0;
            this.btnPlace.Text = "아바타 놓기 (화면 클릭)";
            this.btnPlace.UseVisualStyleBackColor = true;
            this.btnPlace.Click += new System.EventHandler(this.btnPlace_Click);
            //
            // grpModel
            //
            this.grpModel.Controls.Add(this.lblModelHint);
            this.grpModel.Controls.Add(this.btnOpenModel);
            this.grpModel.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpModel.Location = new System.Drawing.Point(8, 8);
            this.grpModel.Name = "grpModel";
            this.grpModel.Size = new System.Drawing.Size(344, 96);
            this.grpModel.TabIndex = 0;
            this.grpModel.TabStop = false;
            this.grpModel.Text = "1. 모델";
            //
            // lblModelHint
            //
            this.lblModelHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblModelHint.Location = new System.Drawing.Point(12, 54);
            this.lblModelHint.Name = "lblModelHint";
            this.lblModelHint.Size = new System.Drawing.Size(320, 32);
            this.lblModelHint.TabIndex = 1;
            this.lblModelHint.Text = "모델을 열고 아바타를 놓은 뒤, 아바타 모드로 걸어가며\r\n경유점을 추가하고 재생합니다.";
            //
            // btnOpenModel
            //
            this.btnOpenModel.Location = new System.Drawing.Point(12, 24);
            this.btnOpenModel.Name = "btnOpenModel";
            this.btnOpenModel.Size = new System.Drawing.Size(120, 23);
            this.btnOpenModel.TabIndex = 0;
            this.btnOpenModel.Text = "모델 열기";
            this.btnOpenModel.UseVisualStyleBackColor = true;
            this.btnOpenModel.Click += new System.EventHandler(this.btnOpenModel_Click);
            //
            // grpPlay
            //
            this.grpPlay.Controls.Add(this.chkFollow);
            this.grpPlay.Controls.Add(this.numSlope);
            this.grpPlay.Controls.Add(this.lblSlope);
            this.grpPlay.Controls.Add(this.numClimb);
            this.grpPlay.Controls.Add(this.lblClimb);
            this.grpPlay.Controls.Add(this.chkCollision);
            this.grpPlay.Controls.Add(this.numSpeed);
            this.grpPlay.Controls.Add(this.lblSpeed);
            this.grpPlay.Controls.Add(this.btnRewind);
            this.grpPlay.Controls.Add(this.btnPause);
            this.grpPlay.Controls.Add(this.btnPlay);
            this.grpPlay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpPlay.Location = new System.Drawing.Point(8, 608);
            this.grpPlay.Name = "grpPlay";
            this.grpPlay.Size = new System.Drawing.Size(344, 150);
            this.grpPlay.TabIndex = 3;
            this.grpPlay.TabStop = false;
            this.grpPlay.Text = "4. 재생";
            //
            // chkFollow
            //
            this.chkFollow.AutoSize = true;
            this.chkFollow.Checked = true;
            this.chkFollow.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkFollow.Location = new System.Drawing.Point(190, 60);
            this.chkFollow.Name = "chkFollow";
            this.chkFollow.Size = new System.Drawing.Size(112, 16);
            this.chkFollow.TabIndex = 6;
            this.chkFollow.Text = "카메라 따라가기";
            this.chkFollow.UseVisualStyleBackColor = true;
            this.chkFollow.CheckedChanged += new System.EventHandler(this.chkFollow_CheckedChanged);
            //
            // chkCollision
            //
            this.chkCollision.AutoSize = true;
            this.chkCollision.Checked = true;
            this.chkCollision.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkCollision.Location = new System.Drawing.Point(12, 92);
            this.chkCollision.Name = "chkCollision";
            this.chkCollision.Size = new System.Drawing.Size(76, 16);
            this.chkCollision.TabIndex = 5;
            this.chkCollision.Text = "충돌 반영";
            this.chkCollision.UseVisualStyleBackColor = true;
            //
            // lblClimb
            //
            this.lblClimb.AutoSize = true;
            this.lblClimb.Location = new System.Drawing.Point(118, 94);
            this.lblClimb.Name = "lblClimb";
            this.lblClimb.Size = new System.Drawing.Size(121, 12);
            this.lblClimb.TabIndex = 7;
            this.lblClimb.Text = "오를 수 있는 턱 (mm)";
            //
            // numClimb
            //
            this.numClimb.Increment = new decimal(new int[] {
            50,
            0,
            0,
            0});
            this.numClimb.Location = new System.Drawing.Point(250, 90);
            this.numClimb.Maximum = new decimal(new int[] {
            2000,
            0,
            0,
            0});
            this.numClimb.Name = "numClimb";
            this.numClimb.Size = new System.Drawing.Size(82, 21);
            this.numClimb.TabIndex = 8;
            this.numClimb.ValueChanged += new System.EventHandler(this.numClimb_ValueChanged);
            //
            // lblSlope
            //
            this.lblSlope.AutoSize = true;
            this.lblSlope.Location = new System.Drawing.Point(118, 120);
            this.lblSlope.Name = "lblSlope";
            this.lblSlope.Size = new System.Drawing.Size(115, 12);
            this.lblSlope.TabIndex = 9;
            this.lblSlope.Text = "오를 수 있는 경사 (°)";
            //
            // numSlope
            //
            this.numSlope.Increment = new decimal(new int[] {
            5,
            0,
            0,
            0});
            this.numSlope.Location = new System.Drawing.Point(250, 116);
            this.numSlope.Maximum = new decimal(new int[] {
            89,
            0,
            0,
            0});
            this.numSlope.Name = "numSlope";
            this.numSlope.Size = new System.Drawing.Size(82, 21);
            this.numSlope.TabIndex = 10;
            this.numSlope.ValueChanged += new System.EventHandler(this.numSlope_ValueChanged);
            //
            // numSpeed
            //
            this.numSpeed.DecimalPlaces = 1;
            this.numSpeed.Increment = new decimal(new int[] {
            1,
            0,
            0,
            65536});
            this.numSpeed.Location = new System.Drawing.Point(96, 58);
            this.numSpeed.Maximum = new decimal(new int[] {
            3,
            0,
            0,
            0});
            this.numSpeed.Minimum = new decimal(new int[] {
            3,
            0,
            0,
            65536});
            this.numSpeed.Name = "numSpeed";
            this.numSpeed.Size = new System.Drawing.Size(70, 21);
            this.numSpeed.TabIndex = 4;
            this.numSpeed.Value = new decimal(new int[] {
            14,
            0,
            0,
            65536});
            //
            // lblSpeed
            //
            this.lblSpeed.AutoSize = true;
            this.lblSpeed.Location = new System.Drawing.Point(12, 62);
            this.lblSpeed.Name = "lblSpeed";
            this.lblSpeed.Size = new System.Drawing.Size(64, 12);
            this.lblSpeed.TabIndex = 3;
            this.lblSpeed.Text = "속도 (m/s)";
            //
            // btnRewind
            //
            this.btnRewind.Location = new System.Drawing.Point(230, 24);
            this.btnRewind.Name = "btnRewind";
            this.btnRewind.Size = new System.Drawing.Size(102, 23);
            this.btnRewind.TabIndex = 2;
            this.btnRewind.Text = "처음으로";
            this.btnRewind.UseVisualStyleBackColor = true;
            this.btnRewind.Click += new System.EventHandler(this.btnRewind_Click);
            //
            // btnPause
            //
            this.btnPause.Location = new System.Drawing.Point(121, 24);
            this.btnPause.Name = "btnPause";
            this.btnPause.Size = new System.Drawing.Size(102, 23);
            this.btnPause.TabIndex = 1;
            this.btnPause.Text = "일시정지";
            this.btnPause.UseVisualStyleBackColor = true;
            this.btnPause.Click += new System.EventHandler(this.btnPause_Click);
            //
            // btnPlay
            //
            this.btnPlay.Location = new System.Drawing.Point(12, 24);
            this.btnPlay.Name = "btnPlay";
            this.btnPlay.Size = new System.Drawing.Size(102, 23);
            this.btnPlay.TabIndex = 0;
            this.btnPlay.Text = "재생";
            this.btnPlay.UseVisualStyleBackColor = true;
            this.btnPlay.Click += new System.EventHandler(this.btnPlay_Click);
            //
            // lblStatus
            //
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(8, 758);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(344, 34);
            this.lblStatus.TabIndex = 4;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // tmrPlay
            //
            this.tmrPlay.Interval = 120;
            this.tmrPlay.Tick += new System.EventHandler(this.tmrPlay_Tick);
            //
            // dlgOpenPath
            //
            this.dlgOpenPath.Filter = "경로 파일 (*.json)|*.json";
            //
            // dlgSavePath
            //
            this.dlgSavePath.DefaultExt = "json";
            this.dlgSavePath.Filter = "경로 파일 (*.json)|*.json";
            //
            // FrmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VIZCore3DX.NET.AvatarPath";
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.grpPath.ResumeLayout(false);
            this.grpPath.PerformLayout();
            this.grpAvatar.ResumeLayout(false);
            this.grpAvatar.PerformLayout();
            this.grpModel.ResumeLayout(false);
            this.grpPlay.ResumeLayout(false);
            this.grpPlay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numClimb)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSlope)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox grpModel;
        private System.Windows.Forms.Button btnOpenModel;
        private System.Windows.Forms.Label lblModelHint;
        private System.Windows.Forms.GroupBox grpAvatar;
        private System.Windows.Forms.Button btnPlace;
        private System.Windows.Forms.Button btnAvatarMode;
        private System.Windows.Forms.Button btnRelocate;
        private System.Windows.Forms.CheckBox chkAddOnRelocate;
        private System.Windows.Forms.Label lblAvatarHint;
        private System.Windows.Forms.GroupBox grpPath;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox lstWaypoints;
        private System.Windows.Forms.CheckBox chkShowPath;
        private System.Windows.Forms.Button btnCorrect;
        private System.Windows.Forms.Button btnSavePath;
        private System.Windows.Forms.Button btnOpenPath;
        private System.Windows.Forms.GroupBox grpPlay;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnRewind;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.NumericUpDown numSpeed;
        private System.Windows.Forms.Label lblClimb;
        private System.Windows.Forms.NumericUpDown numClimb;
        private System.Windows.Forms.Label lblSlope;
        private System.Windows.Forms.NumericUpDown numSlope;
        private System.Windows.Forms.CheckBox chkCollision;
        private System.Windows.Forms.CheckBox chkFollow;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer tmrPlay;
        private System.Windows.Forms.OpenFileDialog dlgOpenPath;
        private System.Windows.Forms.SaveFileDialog dlgSavePath;
    }
}
