namespace VIZCore3DX.NET.Camera.CCTV.V2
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
            this.grpFile = new System.Windows.Forms.GroupBox();
            this.lblFileHint = new System.Windows.Forms.Label();
            this.btnImport = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();
            this.grpEffect = new System.Windows.Forms.GroupBox();
            this.chkEnvironmentLight = new System.Windows.Forms.CheckBox();
            this.chkShadingEffect = new System.Windows.Forms.CheckBox();
            this.chkRealtimeShadow = new System.Windows.Forms.CheckBox();
            this.chkSilhouetteEdge = new System.Windows.Forms.CheckBox();
            this.grpView = new System.Windows.Forms.GroupBox();
            this.chkMouseLook = new System.Windows.Forms.CheckBox();
            this.chkMiniView = new System.Windows.Forms.CheckBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.btnEnter = new System.Windows.Forms.Button();
            this.btnApplyDirection = new System.Windows.Forms.Button();
            this.txtDirZ = new System.Windows.Forms.TextBox();
            this.txtDirY = new System.Windows.Forms.TextBox();
            this.txtDirX = new System.Windows.Forms.TextBox();
            this.lblDirection = new System.Windows.Forms.Label();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.lblRotate = new System.Windows.Forms.Label();
            this.numFov = new System.Windows.Forms.NumericUpDown();
            this.tbFov = new System.Windows.Forms.TrackBar();
            this.lblFov = new System.Windows.Forms.Label();
            this.grpRegister = new System.Windows.Forms.GroupBox();
            this.lblRegisterHint = new System.Windows.Forms.Label();
            this.chkFigure = new System.Windows.Forms.CheckBox();
            this.chkRange = new System.Windows.Forms.CheckBox();
            this.chkMarker = new System.Windows.Forms.CheckBox();
            this.btnAddAt = new System.Windows.Forms.Button();
            this.btnFromCamera = new System.Windows.Forms.Button();
            this.numZ = new System.Windows.Forms.NumericUpDown();
            this.numY = new System.Windows.Forms.NumericUpDown();
            this.numX = new System.Windows.Forms.NumericUpDown();
            this.lblCoord = new System.Windows.Forms.Label();
            this.btnRegisterByAttribute = new System.Windows.Forms.Button();
            this.txtAttribute = new System.Windows.Forms.TextBox();
            this.lblAttribute = new System.Windows.Forms.Label();
            this.tmrRotate = new System.Windows.Forms.Timer(this.components);
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.lblKeyword = new System.Windows.Forms.Label();
            this.grpModel = new System.Windows.Forms.GroupBox();
            this.lblModelHint = new System.Windows.Forms.Label();
            this.btnOpenModel = new System.Windows.Forms.Button();
            this.grpCleanup = new System.Windows.Forms.GroupBox();
            this.btnClear = new System.Windows.Forms.Button();
            this.lblStatus = new System.Windows.Forms.Label();
            this.splitContainer2 = new System.Windows.Forms.SplitContainer();
            this.splitContainer3 = new System.Windows.Forms.SplitContainer();
            this.grpMiniView = new System.Windows.Forms.GroupBox();
            this.ucMiniView = new System.Windows.Forms.UserControl();
            this.lblMiniViewGuide = new System.Windows.Forms.Label();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.dgvCctv = new System.Windows.Forms.DataGridView();
            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.grpFile.SuspendLayout();
            this.grpEffect.SuspendLayout();
            this.grpView.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFov)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbFov)).BeginInit();
            this.grpRegister.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numZ)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numX)).BeginInit();
            this.grpModel.SuspendLayout();
            this.grpCleanup.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).BeginInit();
            this.splitContainer2.Panel2.SuspendLayout();
            this.splitContainer2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).BeginInit();
            this.splitContainer3.Panel1.SuspendLayout();
            this.splitContainer3.Panel2.SuspendLayout();
            this.splitContainer3.SuspendLayout();
            this.grpMiniView.SuspendLayout();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCctv)).BeginInit();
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
            this.splitContainer1.Panel1.Controls.Add(this.grpFile);
            this.splitContainer1.Panel1.Controls.Add(this.grpEffect);
            this.splitContainer1.Panel1.Controls.Add(this.grpView);
            this.splitContainer1.Panel1.Controls.Add(this.grpRegister);
            this.splitContainer1.Panel1.Controls.Add(this.grpModel);
            this.splitContainer1.Panel1.Controls.Add(this.grpCleanup);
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
            // grpFile
            //
            this.grpFile.Controls.Add(this.lblFileHint);
            this.grpFile.Controls.Add(this.btnImport);
            this.grpFile.Controls.Add(this.btnExport);
            this.grpFile.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpFile.Location = new System.Drawing.Point(8, 552);
            this.grpFile.Name = "grpFile";
            this.grpFile.Size = new System.Drawing.Size(344, 158);
            this.grpFile.TabIndex = 4;
            this.grpFile.TabStop = false;
            this.grpFile.Text = "5. 파일";
            //
            // lblFileHint
            //
            this.lblFileHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblFileHint.Location = new System.Drawing.Point(12, 56);
            this.lblFileHint.Name = "lblFileHint";
            this.lblFileHint.Size = new System.Drawing.Size(320, 32);
            this.lblFileHint.TabIndex = 2;
            this.lblFileHint.Text = "가져온 뒤 이름으로 노드를 다시 찾아 표식을 복원합니다.";
            //
            // btnImport
            //
            this.btnImport.Location = new System.Drawing.Point(168, 24);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(150, 23);
            this.btnImport.TabIndex = 1;
            this.btnImport.Text = "가져오기 (JSON)";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);
            //
            // btnExport
            //
            this.btnExport.Location = new System.Drawing.Point(12, 24);
            this.btnExport.Name = "btnExport";
            this.btnExport.Size = new System.Drawing.Size(150, 23);
            this.btnExport.TabIndex = 0;
            this.btnExport.Text = "내보내기 (JSON)";
            this.btnExport.UseVisualStyleBackColor = true;
            this.btnExport.Click += new System.EventHandler(this.btnExport_Click);
            //
            // grpEffect
            //
            this.grpEffect.Controls.Add(this.chkEnvironmentLight);
            this.grpEffect.Controls.Add(this.chkShadingEffect);
            this.grpEffect.Controls.Add(this.chkRealtimeShadow);
            this.grpEffect.Controls.Add(this.chkSilhouetteEdge);
            this.grpEffect.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpEffect.Location = new System.Drawing.Point(8, 480);
            this.grpEffect.Name = "grpEffect";
            this.grpEffect.Size = new System.Drawing.Size(344, 72);
            this.grpEffect.TabIndex = 3;
            this.grpEffect.TabStop = false;
            this.grpEffect.Text = "4. 표시 효과";
            //
            // chkEnvironmentLight
            //
            this.chkEnvironmentLight.AutoSize = true;
            this.chkEnvironmentLight.Location = new System.Drawing.Point(172, 46);
            this.chkEnvironmentLight.Name = "chkEnvironmentLight";
            this.chkEnvironmentLight.Size = new System.Drawing.Size(60, 16);
            this.chkEnvironmentLight.TabIndex = 3;
            this.chkEnvironmentLight.Text = "환경광";
            this.chkEnvironmentLight.UseVisualStyleBackColor = true;
            this.chkEnvironmentLight.CheckedChanged += new System.EventHandler(this.chkEnvironmentLight_CheckedChanged);
            //
            // chkShadingEffect
            //
            this.chkShadingEffect.AutoSize = true;
            this.chkShadingEffect.Location = new System.Drawing.Point(12, 46);
            this.chkShadingEffect.Name = "chkShadingEffect";
            this.chkShadingEffect.Size = new System.Drawing.Size(76, 16);
            this.chkShadingEffect.TabIndex = 2;
            this.chkShadingEffect.Text = "음영 효과";
            this.chkShadingEffect.UseVisualStyleBackColor = true;
            this.chkShadingEffect.CheckedChanged += new System.EventHandler(this.chkShadingEffect_CheckedChanged);
            //
            // chkRealtimeShadow
            //
            this.chkRealtimeShadow.AutoSize = true;
            this.chkRealtimeShadow.Location = new System.Drawing.Point(172, 24);
            this.chkRealtimeShadow.Name = "chkRealtimeShadow";
            this.chkRealtimeShadow.Size = new System.Drawing.Size(100, 16);
            this.chkRealtimeShadow.TabIndex = 1;
            this.chkRealtimeShadow.Text = "실시간 그림자";
            this.chkRealtimeShadow.UseVisualStyleBackColor = true;
            this.chkRealtimeShadow.CheckedChanged += new System.EventHandler(this.chkRealtimeShadow_CheckedChanged);
            //
            // chkSilhouetteEdge
            //
            this.chkSilhouetteEdge.AutoSize = true;
            this.chkSilhouetteEdge.Location = new System.Drawing.Point(12, 24);
            this.chkSilhouetteEdge.Name = "chkSilhouetteEdge";
            this.chkSilhouetteEdge.Size = new System.Drawing.Size(88, 16);
            this.chkSilhouetteEdge.TabIndex = 0;
            this.chkSilhouetteEdge.Text = "실루엣 에지";
            this.chkSilhouetteEdge.UseVisualStyleBackColor = true;
            this.chkSilhouetteEdge.CheckedChanged += new System.EventHandler(this.chkSilhouetteEdge_CheckedChanged);
            //
            // grpView
            //
            this.grpView.Controls.Add(this.chkMouseLook);
            this.grpView.Controls.Add(this.chkMiniView);
            this.grpView.Controls.Add(this.btnExit);
            this.grpView.Controls.Add(this.btnEnter);
            this.grpView.Controls.Add(this.btnApplyDirection);
            this.grpView.Controls.Add(this.txtDirZ);
            this.grpView.Controls.Add(this.txtDirY);
            this.grpView.Controls.Add(this.txtDirX);
            this.grpView.Controls.Add(this.lblDirection);
            this.grpView.Controls.Add(this.btnRight);
            this.grpView.Controls.Add(this.btnDown);
            this.grpView.Controls.Add(this.btnUp);
            this.grpView.Controls.Add(this.btnLeft);
            this.grpView.Controls.Add(this.lblRotate);
            this.grpView.Controls.Add(this.numFov);
            this.grpView.Controls.Add(this.tbFov);
            this.grpView.Controls.Add(this.lblFov);
            this.grpView.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpView.Location = new System.Drawing.Point(8, 310);
            this.grpView.Name = "grpView";
            this.grpView.Size = new System.Drawing.Size(344, 170);
            this.grpView.TabIndex = 2;
            this.grpView.TabStop = false;
            this.grpView.Text = "3. 시점";
            //
            // chkMouseLook
            //
            this.chkMouseLook.AutoSize = true;
            this.chkMouseLook.Checked = true;
            this.chkMouseLook.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMouseLook.Location = new System.Drawing.Point(172, 144);
            this.chkMouseLook.Name = "chkMouseLook";
            this.chkMouseLook.Size = new System.Drawing.Size(144, 16);
            this.chkMouseLook.TabIndex = 15;
            this.chkMouseLook.Text = "마우스로 시선 돌리기";
            this.chkMouseLook.UseVisualStyleBackColor = true;
            this.chkMouseLook.CheckedChanged += new System.EventHandler(this.chkMouseLook_CheckedChanged);
            //
            // chkMiniView
            //
            this.chkMiniView.AutoSize = true;
            this.chkMiniView.Checked = true;
            this.chkMiniView.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkMiniView.Location = new System.Drawing.Point(12, 144);
            this.chkMiniView.Name = "chkMiniView";
            this.chkMiniView.Size = new System.Drawing.Size(140, 16);
            this.chkMiniView.TabIndex = 14;
            this.chkMiniView.Text = "시점 중 3인칭 미니뷰";
            this.chkMiniView.UseVisualStyleBackColor = true;
            this.chkMiniView.CheckedChanged += new System.EventHandler(this.chkMiniView_CheckedChanged);
            //
            // btnExit
            //
            this.btnExit.Enabled = false;
            this.btnExit.Location = new System.Drawing.Point(116, 112);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 23);
            this.btnExit.TabIndex = 13;
            this.btnExit.Text = "시점 종료";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            //
            // btnEnter
            //
            this.btnEnter.Location = new System.Drawing.Point(12, 112);
            this.btnEnter.Name = "btnEnter";
            this.btnEnter.Size = new System.Drawing.Size(100, 23);
            this.btnEnter.TabIndex = 12;
            this.btnEnter.Text = "시점 진입";
            this.btnEnter.UseVisualStyleBackColor = true;
            this.btnEnter.Click += new System.EventHandler(this.btnEnter_Click);
            //
            // btnApplyDirection
            //
            this.btnApplyDirection.Location = new System.Drawing.Point(280, 81);
            this.btnApplyDirection.Name = "btnApplyDirection";
            this.btnApplyDirection.Size = new System.Drawing.Size(52, 23);
            this.btnApplyDirection.TabIndex = 17;
            this.btnApplyDirection.Text = "적용";
            this.btnApplyDirection.UseVisualStyleBackColor = true;
            this.btnApplyDirection.Click += new System.EventHandler(this.btnApplyDirection_Click);
            //
            // txtDirZ
            //
            this.txtDirZ.Location = new System.Drawing.Point(214, 82);
            this.txtDirZ.Name = "txtDirZ";
            this.txtDirZ.Size = new System.Drawing.Size(60, 21);
            this.txtDirZ.DoubleClick += new System.EventHandler(this.txtDirection_DoubleClick);
            this.txtDirZ.TabIndex = 11;
            //
            // txtDirY
            //
            this.txtDirY.Location = new System.Drawing.Point(150, 82);
            this.txtDirY.Name = "txtDirY";
            this.txtDirY.Size = new System.Drawing.Size(60, 21);
            this.txtDirY.DoubleClick += new System.EventHandler(this.txtDirection_DoubleClick);
            this.txtDirY.TabIndex = 10;
            //
            // txtDirX
            //
            this.txtDirX.Location = new System.Drawing.Point(86, 82);
            this.txtDirX.Name = "txtDirX";
            this.txtDirX.Size = new System.Drawing.Size(60, 21);
            this.txtDirX.DoubleClick += new System.EventHandler(this.txtDirection_DoubleClick);
            this.txtDirX.TabIndex = 9;
            //
            // lblDirection
            //
            this.lblDirection.AutoSize = true;
            this.lblDirection.Location = new System.Drawing.Point(12, 86);
            this.lblDirection.Name = "lblDirection";
            this.lblDirection.Size = new System.Drawing.Size(65, 12);
            this.lblDirection.TabIndex = 8;
            this.lblDirection.Text = "방향 X/Y/Z";
            //
            // btnRight
            //
            this.btnRight.Location = new System.Drawing.Point(218, 53);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(40, 23);
            this.btnRight.TabIndex = 7;
            this.btnRight.Text = "▶";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRight_MouseDown);
            this.btnRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRotate_MouseUp);
            //
            // btnDown
            //
            this.btnDown.Location = new System.Drawing.Point(174, 53);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(40, 23);
            this.btnDown.TabIndex = 6;
            this.btnDown.Text = "▼";
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnDown_MouseDown);
            this.btnDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRotate_MouseUp);
            //
            // btnUp
            //
            this.btnUp.Location = new System.Drawing.Point(130, 53);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(40, 23);
            this.btnUp.TabIndex = 5;
            this.btnUp.Text = "▲";
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnUp_MouseDown);
            this.btnUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRotate_MouseUp);
            //
            // btnLeft
            //
            this.btnLeft.Location = new System.Drawing.Point(86, 53);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(40, 23);
            this.btnLeft.TabIndex = 4;
            this.btnLeft.Text = "◀";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnLeft_MouseDown);
            this.btnLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRotate_MouseUp);
            //
            // lblRotate
            //
            this.lblRotate.AutoSize = true;
            this.lblRotate.Location = new System.Drawing.Point(12, 58);
            this.lblRotate.Name = "lblRotate";
            this.lblRotate.Size = new System.Drawing.Size(29, 12);
            this.lblRotate.TabIndex = 3;
            this.lblRotate.Text = "회전";
            //
            // tbFov
            //
            this.tbFov.AutoSize = false;
            this.tbFov.Location = new System.Drawing.Point(86, 22);
            this.tbFov.Maximum = 120;
            this.tbFov.Minimum = 1;
            this.tbFov.Name = "tbFov";
            this.tbFov.Size = new System.Drawing.Size(180, 24);
            this.tbFov.TabIndex = 1;
            this.tbFov.TickStyle = System.Windows.Forms.TickStyle.None;
            this.tbFov.Value = 60;
            this.tbFov.ValueChanged += new System.EventHandler(this.tbFov_ValueChanged);
            //
            // tmrRotate
            //
            this.tmrRotate.Interval = 30;
            this.tmrRotate.Tick += new System.EventHandler(this.tmrRotate_Tick);
            //
            // numFov
            //
            this.numFov.Location = new System.Drawing.Point(272, 24);
            this.numFov.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numFov.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numFov.Name = "numFov";
            this.numFov.Size = new System.Drawing.Size(60, 21);
            this.numFov.TabIndex = 2;
            this.numFov.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numFov.ValueChanged += new System.EventHandler(this.numFov_ValueChanged);
            //
            // lblFov
            //
            this.lblFov.AutoSize = true;
            this.lblFov.Location = new System.Drawing.Point(12, 28);
            this.lblFov.Name = "lblFov";
            this.lblFov.Size = new System.Drawing.Size(80, 12);
            this.lblFov.TabIndex = 0;
            this.lblFov.Text = "수직 화각(°)";
            //
            // grpRegister
            //
            this.grpRegister.Controls.Add(this.lblRegisterHint);
            this.grpRegister.Controls.Add(this.chkFigure);
            this.grpRegister.Controls.Add(this.chkRange);
            this.grpRegister.Controls.Add(this.chkMarker);
            this.grpRegister.Controls.Add(this.btnAddAt);
            this.grpRegister.Controls.Add(this.btnFromCamera);
            this.grpRegister.Controls.Add(this.numZ);
            this.grpRegister.Controls.Add(this.numY);
            this.grpRegister.Controls.Add(this.numX);
            this.grpRegister.Controls.Add(this.lblCoord);
            this.grpRegister.Controls.Add(this.btnRegisterByAttribute);
            this.grpRegister.Controls.Add(this.txtAttribute);
            this.grpRegister.Controls.Add(this.lblAttribute);
            this.grpRegister.Controls.Add(this.btnRegister);
            this.grpRegister.Controls.Add(this.txtKeyword);
            this.grpRegister.Controls.Add(this.lblKeyword);
            this.grpRegister.Dock = System.Windows.Forms.DockStyle.Top;
            this.grpRegister.Location = new System.Drawing.Point(8, 104);
            this.grpRegister.Name = "grpRegister";
            this.grpRegister.Size = new System.Drawing.Size(344, 206);
            this.grpRegister.TabIndex = 1;
            this.grpRegister.TabStop = false;
            this.grpRegister.Text = "2. CCTV 등록";
            //
            // lblRegisterHint
            //
            this.lblRegisterHint.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblRegisterHint.Location = new System.Drawing.Point(12, 184);
            this.lblRegisterHint.Name = "lblRegisterHint";
            this.lblRegisterHint.Size = new System.Drawing.Size(320, 16);
            this.lblRegisterHint.TabIndex = 11;
            this.lblRegisterHint.Text = "CCTV 는 모델 중심을 바라보도록 등록됩니다.";
            //
            // btnAddAt
            //
            this.btnAddAt.Location = new System.Drawing.Point(226, 107);
            this.btnAddAt.Name = "btnAddAt";
            this.btnAddAt.Size = new System.Drawing.Size(106, 23);
            this.btnAddAt.TabIndex = 8;
            this.btnAddAt.Text = "좌표로 등록";
            this.btnAddAt.UseVisualStyleBackColor = true;
            this.btnAddAt.Click += new System.EventHandler(this.btnAddAt_Click);
            //
            // btnFromCamera
            //
            this.btnFromCamera.Location = new System.Drawing.Point(70, 107);
            this.btnFromCamera.Name = "btnFromCamera";
            this.btnFromCamera.Size = new System.Drawing.Size(150, 23);
            this.btnFromCamera.TabIndex = 7;
            this.btnFromCamera.Text = "현재 카메라 위치 채우기";
            this.btnFromCamera.UseVisualStyleBackColor = true;
            this.btnFromCamera.Click += new System.EventHandler(this.btnFromCamera_Click);
            //
            // numZ
            //
            this.numZ.Location = new System.Drawing.Point(250, 80);
            this.numZ.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numZ.Minimum = new decimal(new int[] {
            100000000,
            0,
            0,
            -2147483648});
            this.numZ.Name = "numZ";
            this.numZ.Size = new System.Drawing.Size(82, 21);
            this.numZ.TabIndex = 6;
            //
            // numY
            //
            this.numY.Location = new System.Drawing.Point(160, 80);
            this.numY.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numY.Minimum = new decimal(new int[] {
            100000000,
            0,
            0,
            -2147483648});
            this.numY.Name = "numY";
            this.numY.Size = new System.Drawing.Size(82, 21);
            this.numY.TabIndex = 5;
            //
            // numX
            //
            this.numX.Location = new System.Drawing.Point(70, 80);
            this.numX.Maximum = new decimal(new int[] {
            100000000,
            0,
            0,
            0});
            this.numX.Minimum = new decimal(new int[] {
            100000000,
            0,
            0,
            -2147483648});
            this.numX.Name = "numX";
            this.numX.Size = new System.Drawing.Size(82, 21);
            this.numX.TabIndex = 4;
            //
            // lblCoord
            //
            this.lblCoord.AutoSize = true;
            this.lblCoord.Location = new System.Drawing.Point(12, 84);
            this.lblCoord.Name = "lblCoord";
            this.lblCoord.Size = new System.Drawing.Size(53, 12);
            this.lblCoord.TabIndex = 3;
            this.lblCoord.Text = "좌표 XYZ";
            //
            // btnRegisterByAttribute
            //
            this.btnRegisterByAttribute.Location = new System.Drawing.Point(226, 51);
            this.btnRegisterByAttribute.Name = "btnRegisterByAttribute";
            this.btnRegisterByAttribute.Size = new System.Drawing.Size(106, 23);
            this.btnRegisterByAttribute.TabIndex = 14;
            this.btnRegisterByAttribute.Text = "속성으로 등록";
            this.btnRegisterByAttribute.UseVisualStyleBackColor = true;
            this.btnRegisterByAttribute.Click += new System.EventHandler(this.btnRegisterByAttribute_Click);
            //
            // txtAttribute
            //
            this.txtAttribute.Location = new System.Drawing.Point(70, 52);
            this.txtAttribute.Name = "txtAttribute";
            this.txtAttribute.Size = new System.Drawing.Size(150, 21);
            this.txtAttribute.TabIndex = 13;
            this.txtAttribute.Text = "PURPOSE=CAMERA";
            //
            // lblAttribute
            //
            this.lblAttribute.AutoSize = true;
            this.lblAttribute.Location = new System.Drawing.Point(12, 56);
            this.lblAttribute.Name = "lblAttribute";
            this.lblAttribute.Size = new System.Drawing.Size(53, 12);
            this.lblAttribute.TabIndex = 12;
            this.lblAttribute.Text = "이름=값";
            //
            // chkFigure
            //
            this.chkFigure.AutoSize = true;
            this.chkFigure.Location = new System.Drawing.Point(12, 162);
            this.chkFigure.Name = "chkFigure";
            this.chkFigure.Size = new System.Drawing.Size(108, 16);
            this.chkFigure.TabIndex = 15;
            this.chkFigure.Text = "CCTV 형상 표시";
            this.chkFigure.UseVisualStyleBackColor = true;
            this.chkFigure.CheckedChanged += new System.EventHandler(this.chkFigure_CheckedChanged);
            //
            // chkRange
            //
            this.chkRange.AutoSize = true;
            this.chkRange.Location = new System.Drawing.Point(200, 140);
            this.chkRange.Name = "chkRange";
            this.chkRange.Size = new System.Drawing.Size(72, 16);
            this.chkRange.TabIndex = 10;
            this.chkRange.Text = "범위 표시";
            this.chkRange.UseVisualStyleBackColor = true;
            this.chkRange.CheckedChanged += new System.EventHandler(this.chkRange_CheckedChanged);
            //
            // chkMarker
            //
            this.chkMarker.AutoSize = true;
            this.chkMarker.Location = new System.Drawing.Point(12, 140);
            this.chkMarker.Name = "chkMarker";
            this.chkMarker.Size = new System.Drawing.Size(164, 16);
            this.chkMarker.TabIndex = 9;
            this.chkMarker.Text = "위치 표식 (가려져도 보임)";
            this.chkMarker.UseVisualStyleBackColor = true;
            this.chkMarker.CheckedChanged += new System.EventHandler(this.chkMarker_CheckedChanged);
            //
            // btnRegister
            //
            this.btnRegister.Location = new System.Drawing.Point(226, 23);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(106, 23);
            this.btnRegister.TabIndex = 2;
            this.btnRegister.Text = "검색해서 등록";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            //
            // txtKeyword
            //
            this.txtKeyword.Location = new System.Drawing.Point(70, 24);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(150, 21);
            this.txtKeyword.TabIndex = 1;
            this.txtKeyword.Text = "CCTV_CAMERA";
            //
            // lblKeyword
            //
            this.lblKeyword.AutoSize = true;
            this.lblKeyword.Location = new System.Drawing.Point(12, 28);
            this.lblKeyword.Name = "lblKeyword";
            this.lblKeyword.Size = new System.Drawing.Size(41, 12);
            this.lblKeyword.TabIndex = 0;
            this.lblKeyword.Text = "검색어";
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
            this.lblModelHint.Text = "CCTV 노드가 들어 있는 모델을 엽니다.\r\n등록한 CCTV 는 오른쪽 목록에 나타납니다.";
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
            // grpCleanup
            //
            this.grpCleanup.Controls.Add(this.btnClear);
            this.grpCleanup.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.grpCleanup.Location = new System.Drawing.Point(8, 710);
            this.grpCleanup.Name = "grpCleanup";
            this.grpCleanup.Size = new System.Drawing.Size(344, 60);
            this.grpCleanup.TabIndex = 4;
            this.grpCleanup.TabStop = false;
            this.grpCleanup.Text = "6. 정리";
            //
            // btnClear
            //
            this.btnClear.Location = new System.Drawing.Point(12, 24);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(100, 23);
            this.btnClear.TabIndex = 0;
            this.btnClear.Text = "전부 삭제";
            this.btnClear.UseVisualStyleBackColor = true;
            this.btnClear.Click += new System.EventHandler(this.btnClear_Click);
            //
            // lblStatus
            //
            this.lblStatus.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblStatus.Location = new System.Drawing.Point(8, 770);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(344, 22);
            this.lblStatus.TabIndex = 5;
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // splitContainer2
            //
            this.splitContainer2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer2.FixedPanel = System.Windows.Forms.FixedPanel.Panel2;
            this.splitContainer2.Location = new System.Drawing.Point(0, 0);
            this.splitContainer2.Name = "splitContainer2";
            //
            // splitContainer2.Panel2
            //
            this.splitContainer2.Panel2.Controls.Add(this.splitContainer3);
            this.splitContainer2.Size = new System.Drawing.Size(1036, 800);
            this.splitContainer2.SplitterDistance = 712;
            this.splitContainer2.TabIndex = 0;
            //
            // splitContainer3
            //
            this.splitContainer3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer3.FixedPanel = System.Windows.Forms.FixedPanel.Panel1;
            this.splitContainer3.Location = new System.Drawing.Point(0, 0);
            this.splitContainer3.Name = "splitContainer3";
            this.splitContainer3.Orientation = System.Windows.Forms.Orientation.Horizontal;
            //
            // splitContainer3.Panel1
            //
            this.splitContainer3.Panel1.Controls.Add(this.grpMiniView);
            this.splitContainer3.Panel1.Padding = new System.Windows.Forms.Padding(8);
            //
            // splitContainer3.Panel2
            //
            this.splitContainer3.Panel2.Controls.Add(this.grpList);
            this.splitContainer3.Panel2.Padding = new System.Windows.Forms.Padding(8);
            this.splitContainer3.Size = new System.Drawing.Size(320, 800);
            this.splitContainer3.SplitterDistance = 320;
            this.splitContainer3.TabIndex = 0;
            //
            // grpMiniView
            //
            this.grpMiniView.Controls.Add(this.lblMiniViewGuide);
            this.grpMiniView.Controls.Add(this.ucMiniView);
            this.grpMiniView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpMiniView.Location = new System.Drawing.Point(8, 8);
            this.grpMiniView.Name = "grpMiniView";
            this.grpMiniView.Size = new System.Drawing.Size(304, 304);
            this.grpMiniView.TabIndex = 0;
            this.grpMiniView.TabStop = false;
            this.grpMiniView.Text = "3인칭 미니뷰";
            //
            // ucMiniView
            //
            this.ucMiniView.Dock = System.Windows.Forms.DockStyle.Fill;
            this.ucMiniView.Location = new System.Drawing.Point(3, 17);
            this.ucMiniView.Name = "ucMiniView";
            this.ucMiniView.Size = new System.Drawing.Size(298, 284);
            this.ucMiniView.TabIndex = 0;
            //
            // lblMiniViewGuide
            //
            this.lblMiniViewGuide.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblMiniViewGuide.Location = new System.Drawing.Point(3, 17);
            this.lblMiniViewGuide.Name = "lblMiniViewGuide";
            this.lblMiniViewGuide.Size = new System.Drawing.Size(298, 284);
            this.lblMiniViewGuide.TabIndex = 1;
            this.lblMiniViewGuide.Text = "시점에 들어가면 CCTV 를 3인칭으로 보여 줍니다.";
            this.lblMiniViewGuide.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            //
            // grpList
            //
            this.grpList.Controls.Add(this.dgvCctv);
            this.grpList.Dock = System.Windows.Forms.DockStyle.Fill;
            this.grpList.Location = new System.Drawing.Point(8, 8);
            this.grpList.Name = "grpList";
            this.grpList.Size = new System.Drawing.Size(304, 460);
            this.grpList.TabIndex = 0;
            this.grpList.TabStop = false;
            this.grpList.Text = "CCTV 목록";
            //
            // dgvCctv
            //
            this.dgvCctv.AllowUserToAddRows = false;
            this.dgvCctv.AllowUserToDeleteRows = false;
            this.dgvCctv.AllowUserToResizeRows = false;
            this.dgvCctv.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvCctv.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCctv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colId,
            this.colName,
            this.colNode});
            this.dgvCctv.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvCctv.Location = new System.Drawing.Point(3, 17);
            this.dgvCctv.MultiSelect = true;
            this.dgvCctv.Name = "dgvCctv";
            this.dgvCctv.ReadOnly = true;
            this.dgvCctv.RowHeadersVisible = false;
            this.dgvCctv.RowTemplate.Height = 23;
            this.dgvCctv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvCctv.Size = new System.Drawing.Size(298, 440);
            this.dgvCctv.TabIndex = 0;
            this.dgvCctv.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCctv_CellClick);
            this.dgvCctv.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvCctv_CellDoubleClick);
            this.dgvCctv.SelectionChanged += new System.EventHandler(this.dgvCctv_SelectionChanged);
            //
            // colId
            //
            this.colId.FillWeight = 30F;
            this.colId.HeaderText = "ID";
            this.colId.Name = "colId";
            this.colId.ReadOnly = true;
            this.colId.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colName
            //
            this.colName.FillWeight = 100F;
            this.colName.HeaderText = "이름";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            this.colName.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // colNode
            //
            this.colNode.FillWeight = 50F;
            this.colNode.HeaderText = "노드";
            this.colNode.Name = "colNode";
            this.colNode.ReadOnly = true;
            this.colNode.SortMode = System.Windows.Forms.DataGridViewColumnSortMode.NotSortable;
            //
            // FrmMain
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1400, 800);
            this.Controls.Add(this.splitContainer1);
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VIZCore3DX.NET.Camera.CCTV.V2";
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.grpFile.ResumeLayout(false);
            this.grpEffect.ResumeLayout(false);
            this.grpEffect.PerformLayout();
            this.grpView.ResumeLayout(false);
            this.grpView.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numFov)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.tbFov)).EndInit();
            this.grpRegister.ResumeLayout(false);
            this.grpRegister.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numZ)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numY)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numX)).EndInit();
            this.grpModel.ResumeLayout(false);
            this.grpCleanup.ResumeLayout(false);
            this.splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer2)).EndInit();
            this.splitContainer2.ResumeLayout(false);
            this.splitContainer3.Panel1.ResumeLayout(false);
            this.splitContainer3.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer3)).EndInit();
            this.splitContainer3.ResumeLayout(false);
            this.grpMiniView.ResumeLayout(false);
            this.grpList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvCctv)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox grpModel;
        private System.Windows.Forms.Button btnOpenModel;
        private System.Windows.Forms.Label lblModelHint;
        private System.Windows.Forms.GroupBox grpRegister;
        private System.Windows.Forms.Label lblKeyword;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.CheckBox chkMarker;
        private System.Windows.Forms.CheckBox chkRange;
        private System.Windows.Forms.CheckBox chkFigure;
        private System.Windows.Forms.Label lblRegisterHint;
        private System.Windows.Forms.GroupBox grpView;
        private System.Windows.Forms.Label lblFov;
        private System.Windows.Forms.NumericUpDown numFov;
        private System.Windows.Forms.Button btnEnter;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.CheckBox chkMiniView;
        private System.Windows.Forms.CheckBox chkMouseLook;
        private System.Windows.Forms.Label lblAttribute;
        private System.Windows.Forms.TextBox txtAttribute;
        private System.Windows.Forms.Button btnRegisterByAttribute;
        private System.Windows.Forms.Label lblCoord;
        private System.Windows.Forms.NumericUpDown numX;
        private System.Windows.Forms.NumericUpDown numY;
        private System.Windows.Forms.NumericUpDown numZ;
        private System.Windows.Forms.Button btnFromCamera;
        private System.Windows.Forms.Button btnAddAt;
        private System.Windows.Forms.TrackBar tbFov;
        private System.Windows.Forms.Label lblRotate;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Label lblDirection;
        private System.Windows.Forms.TextBox txtDirX;
        private System.Windows.Forms.TextBox txtDirY;
        private System.Windows.Forms.TextBox txtDirZ;
        private System.Windows.Forms.Button btnApplyDirection;
        private System.Windows.Forms.Timer tmrRotate;
        private System.Windows.Forms.GroupBox grpEffect;
        private System.Windows.Forms.CheckBox chkSilhouetteEdge;
        private System.Windows.Forms.CheckBox chkRealtimeShadow;
        private System.Windows.Forms.CheckBox chkShadingEffect;
        private System.Windows.Forms.CheckBox chkEnvironmentLight;
        private System.Windows.Forms.GroupBox grpFile;
        private System.Windows.Forms.Button btnExport;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.Label lblFileHint;
        private System.Windows.Forms.GroupBox grpCleanup;
        private System.Windows.Forms.Button btnClear;
        private System.Windows.Forms.Label lblStatus;
        private System.Windows.Forms.SplitContainer splitContainer2;
        private System.Windows.Forms.SplitContainer splitContainer3;
        private System.Windows.Forms.GroupBox grpMiniView;
        private System.Windows.Forms.UserControl ucMiniView;
        private System.Windows.Forms.Label lblMiniViewGuide;
        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvCctv;
        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNode;
    }
}
