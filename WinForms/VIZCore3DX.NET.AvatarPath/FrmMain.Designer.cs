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
            this.btnSavePath = new System.Windows.Forms.Button();
            this.chkShowPath = new System.Windows.Forms.CheckBox();
            this.lstWaypoints = new System.Windows.Forms.ListBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.btnRemove = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.grpAvatar = new System.Windows.Forms.GroupBox();
            this.lblAvatarHint = new System.Windows.Forms.Label();
            this.btnAvatarMode = new System.Windows.Forms.Button();
            this.btnPlace = new System.Windows.Forms.Button();
            this.grpModel = new System.Windows.Forms.GroupBox();
            this.lblModelHint = new System.Windows.Forms.Label();
            this.btnOpenModel = new System.Windows.Forms.Button();
            this.grpPlay = new System.Windows.Forms.GroupBox();
            this.chkCollision = new System.Windows.Forms.CheckBox();
            this.numSpeed = new System.Windows.Forms.NumericUpDown();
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
            this.grpPath.Controls.Add(this.chkShowPath);
            this.grpPath.Controls.Add(this.lstWaypoints);
            this.grpPath.Controls.Add(this.btnClear);
            this.grpPath.Controls.Add(this.btnRemove);
            this.grpPath.Controls.Add(this.btnAdd);
            this.grpPath.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpPath.Location = new System.Drawing.Point(8, 200);
            this.grpPath.Name = "grpPath";
            this.grpPath.Size = new System.Drawing.Size(344, 446);
            this.grpPath.TabIndex = 2;
            this.grpPath.TabStop = false;
            this.grpPath.Text = "3. 경로";
            //
            // btnOpenPath
            //
            this.btnOpenPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnOpenPath.Location = new System.Drawing.Point(176, 408);
            this.btnOpenPath.Name = "btnOpenPath";
            this.btnOpenPath.Size = new System.Drawing.Size(156, 23);
            this.btnOpenPath.TabIndex = 6;
            this.btnOpenPath.Text = "경로 열기";
            this.btnOpenPath.UseVisualStyleBackColor = true;
            this.btnOpenPath.Click += new System.EventHandler(this.btnOpenPath_Click);
            //
            // btnSavePath
            //
            this.btnSavePath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.btnSavePath.Location = new System.Drawing.Point(12, 408);
            this.btnSavePath.Name = "btnSavePath";
            this.btnSavePath.Size = new System.Drawing.Size(156, 23);
            this.btnSavePath.TabIndex = 5;
            this.btnSavePath.Text = "경로 저장";
            this.btnSavePath.UseVisualStyleBackColor = true;
            this.btnSavePath.Click += new System.EventHandler(this.btnSavePath_Click);
            //
            // chkShowPath
            //
            this.chkShowPath.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.chkShowPath.AutoSize = true;
            this.chkShowPath.Checked = true;
            this.chkShowPath.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkShowPath.Location = new System.Drawing.Point(12, 380);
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
            this.lstWaypoints.Size = new System.Drawing.Size(320, 316);
            this.lstWaypoints.TabIndex = 3;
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
            this.grpAvatar.Controls.Add(this.btnAvatarMode);
            this.grpAvatar.Controls.Add(this.btnPlace);
            this.grpAvatar.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpAvatar.Location = new System.Drawing.Point(8, 104);
            this.grpAvatar.Name = "grpAvatar";
            this.grpAvatar.Size = new System.Drawing.Size(344, 96);
            this.grpAvatar.TabIndex = 1;
            this.grpAvatar.TabStop = false;
            this.grpAvatar.Text = "2. 아바타";
            //
            // lblAvatarHint
            //
            this.lblAvatarHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblAvatarHint.Location = new System.Drawing.Point(12, 54);
            this.lblAvatarHint.Name = "lblAvatarHint";
            this.lblAvatarHint.Size = new System.Drawing.Size(320, 32);
            this.lblAvatarHint.TabIndex = 2;
            this.lblAvatarHint.Text = "바닥을 클릭해 놓습니다(두 번째 클릭은 바라볼 방향).\r\n아바타 모드에서 걸어가 경유점 자리로 옮깁니다.";
            //
            // btnAvatarMode
            //
            this.btnAvatarMode.Location = new System.Drawing.Point(176, 24);
            this.btnAvatarMode.Name = "btnAvatarMode";
            this.btnAvatarMode.Size = new System.Drawing.Size(156, 23);
            this.btnAvatarMode.TabIndex = 1;
            this.btnAvatarMode.Text = "아바타 모드 켜기 / 끄기";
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
            this.grpPlay.Controls.Add(this.chkCollision);
            this.grpPlay.Controls.Add(this.numSpeed);
            this.grpPlay.Controls.Add(this.lblSpeed);
            this.grpPlay.Controls.Add(this.btnRewind);
            this.grpPlay.Controls.Add(this.btnPause);
            this.grpPlay.Controls.Add(this.btnPlay);
            this.grpPlay.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpPlay.Location = new System.Drawing.Point(8, 646);
            this.grpPlay.Name = "grpPlay";
            this.grpPlay.Size = new System.Drawing.Size(344, 124);
            this.grpPlay.TabIndex = 3;
            this.grpPlay.TabStop = false;
            this.grpPlay.Text = "4. 재생";
            //
            // chkCollision
            //
            this.chkCollision.AutoSize = true;
            this.chkCollision.Location = new System.Drawing.Point(12, 92);
            this.chkCollision.Name = "chkCollision";
            this.chkCollision.Size = new System.Drawing.Size(290, 16);
            this.chkCollision.TabIndex = 5;
            this.chkCollision.Text = "충돌 반영 (벽·턱을 따라 걷는 자리를 미리 계산)";
            this.chkCollision.UseVisualStyleBackColor = true;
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
            this.lblStatus.Location = new System.Drawing.Point(8, 770);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(344, 22);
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
            this.grpModel.ResumeLayout(false);
            this.grpPlay.ResumeLayout(false);
            this.grpPlay.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numSpeed)).EndInit();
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
        private System.Windows.Forms.Label lblAvatarHint;
        private System.Windows.Forms.GroupBox grpPath;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnRemove;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.ListBox lstWaypoints;
        private System.Windows.Forms.CheckBox chkShowPath;
        private System.Windows.Forms.Button btnSavePath;
        private System.Windows.Forms.Button btnOpenPath;
        private System.Windows.Forms.GroupBox grpPlay;
        private System.Windows.Forms.Button btnPlay;
        private System.Windows.Forms.Button btnPause;
        private System.Windows.Forms.Button btnRewind;
        private System.Windows.Forms.Label lblSpeed;
        private System.Windows.Forms.NumericUpDown numSpeed;
        private System.Windows.Forms.CheckBox chkCollision;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.Timer tmrPlay;
        private System.Windows.Forms.OpenFileDialog dlgOpenPath;
        private System.Windows.Forms.SaveFileDialog dlgSavePath;
    }
}
