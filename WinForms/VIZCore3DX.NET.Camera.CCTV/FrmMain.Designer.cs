namespace VIZCore3DX.NET.Camera.CCTV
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmMain));
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.btnRegister = new System.Windows.Forms.Button();
            this.txtKeyword = new System.Windows.Forms.TextBox();
            this.lvList = new System.Windows.Forms.ListView();
            this.columnHeader1 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader3 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.columnHeader4 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.groupBox5 = new System.Windows.Forms.GroupBox();
            this.lblHide = new System.Windows.Forms.Label();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnHideBetween = new System.Windows.Forms.Button();
            this.ckShowCctv = new System.Windows.Forms.CheckBox();
            this.ckHideCrossing = new System.Windows.Forms.CheckBox();
            this.ckHideBehind = new System.Windows.Forms.CheckBox();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.txtDirZ = new System.Windows.Forms.TextBox();
            this.txtDirY = new System.Windows.Forms.TextBox();
            this.txtDirX = new System.Windows.Forms.TextBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.btnDown = new System.Windows.Forms.Button();
            this.btnUp = new System.Windows.Forms.Button();
            this.btnRight = new System.Windows.Forms.Button();
            this.btnLeft = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.ckEnvironmentLight = new System.Windows.Forms.CheckBox();
            this.ckShadingEffect = new System.Windows.Forms.CheckBox();
            this.ckRealtimeShadow = new System.Windows.Forms.CheckBox();
            this.ckSilhouetteEdge = new System.Windows.Forms.CheckBox();
            this.numFOV = new System.Windows.Forms.NumericUpDown();
            this.tbFOV = new System.Windows.Forms.TrackBar();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox5.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbFOV)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFOV)).BeginInit();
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
            this.splitContainer1.Panel1.Controls.Add(this.groupBox5);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox3);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox4);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox2);
            this.splitContainer1.Panel1.Controls.Add(this.groupBox1);
            this.splitContainer1.Size = new System.Drawing.Size(1330, 829);
            this.splitContainer1.SplitterDistance = 321;
            this.splitContainer1.TabIndex = 0;
            // 
            // groupBox3
            // 
            this.groupBox3.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox3.Controls.Add(this.btnRegister);
            this.groupBox3.Controls.Add(this.txtKeyword);
            this.groupBox3.Controls.Add(this.lvList);
            this.groupBox3.Location = new System.Drawing.Point(12, 357);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(294, 309);
            this.groupBox3.TabIndex = 2;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "CCTV";
            // 
            // btnRegister
            // 
            this.btnRegister.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnRegister.Location = new System.Drawing.Point(200, 19);
            this.btnRegister.Name = "btnRegister";
            this.btnRegister.Size = new System.Drawing.Size(80, 23);
            this.btnRegister.TabIndex = 1;
            this.btnRegister.Text = "노드 등록";
            this.btnRegister.UseVisualStyleBackColor = true;
            this.btnRegister.Click += new System.EventHandler(this.btnRegister_Click);
            // 
            // txtKeyword
            // 
            this.txtKeyword.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.txtKeyword.Location = new System.Drawing.Point(6, 20);
            this.txtKeyword.Name = "txtKeyword";
            this.txtKeyword.Size = new System.Drawing.Size(188, 21);
            this.txtKeyword.TabIndex = 0;
            this.txtKeyword.Text = "CCTV_CAMERA";
            // 
            // lvList
            // 
            this.lvList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lvList.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.columnHeader1,
            this.columnHeader2,
            this.columnHeader3,
            this.columnHeader4});
            this.lvList.FullRowSelect = true;
            this.lvList.GridLines = true;
            this.lvList.HideSelection = false;
            this.lvList.Location = new System.Drawing.Point(6, 48);
            this.lvList.Name = "lvList";
            this.lvList.Size = new System.Drawing.Size(274, 243);
            this.lvList.TabIndex = 2;
            this.lvList.UseCompatibleStateImageBehavior = false;
            this.lvList.View = System.Windows.Forms.View.Details;
            this.lvList.DoubleClick += new System.EventHandler(this.lvList_MouseDoubleClick);
            // 
            // columnHeader1
            // 
            this.columnHeader1.Text = "Name";
            // 
            // columnHeader2
            // 
            this.columnHeader2.Text = "X";
            this.columnHeader2.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // columnHeader3
            // 
            this.columnHeader3.Text = "Y";
            this.columnHeader3.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // columnHeader4
            // 
            this.columnHeader4.Text = "Z";
            this.columnHeader4.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // groupBox5
            // 
            this.groupBox5.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox5.Controls.Add(this.lblHide);
            this.groupBox5.Controls.Add(this.btnRestore);
            this.groupBox5.Controls.Add(this.btnHideBetween);
            this.groupBox5.Controls.Add(this.ckShowCctv);
            this.groupBox5.Controls.Add(this.ckHideCrossing);
            this.groupBox5.Controls.Add(this.ckHideBehind);
            this.groupBox5.Location = new System.Drawing.Point(12, 672);
            this.groupBox5.Name = "groupBox5";
            this.groupBox5.Size = new System.Drawing.Size(294, 145);
            this.groupBox5.TabIndex = 4;
            this.groupBox5.TabStop = false;
            this.groupBox5.Text = "Hide";
            // 
            // lblHide
            // 
            this.lblHide.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblHide.Location = new System.Drawing.Point(12, 121);
            this.lblHide.Name = "lblHide";
            this.lblHide.Size = new System.Drawing.Size(268, 14);
            this.lblHide.TabIndex = 5;
            // 
            // btnRestore
            // 
            this.btnRestore.Location = new System.Drawing.Point(200, 90);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(80, 23);
            this.btnRestore.TabIndex = 4;
            this.btnRestore.Text = "복원";
            this.btnRestore.UseVisualStyleBackColor = true;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnHideBetween
            // 
            this.btnHideBetween.Location = new System.Drawing.Point(12, 90);
            this.btnHideBetween.Name = "btnHideBetween";
            this.btnHideBetween.Size = new System.Drawing.Size(182, 23);
            this.btnHideBetween.TabIndex = 3;
            this.btnHideBetween.Text = "카메라 ~ CCTV 사이 숨김";
            this.btnHideBetween.UseVisualStyleBackColor = true;
            this.btnHideBetween.Click += new System.EventHandler(this.btnHideBetween_Click);
            // 
            // ckShowCctv
            // 
            this.ckShowCctv.AutoSize = true;
            this.ckShowCctv.Checked = true;
            this.ckShowCctv.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckShowCctv.Location = new System.Drawing.Point(12, 66);
            this.ckShowCctv.Name = "ckShowCctv";
            this.ckShowCctv.Size = new System.Drawing.Size(84, 16);
            this.ckShowCctv.TabIndex = 2;
            this.ckShowCctv.Text = "CCTV 표시";
            this.ckShowCctv.UseVisualStyleBackColor = true;
            this.ckShowCctv.CheckedChanged += new System.EventHandler(this.ckShowCctv_CheckedChanged);
            // 
            // ckHideCrossing
            // 
            this.ckHideCrossing.AutoSize = true;
            this.ckHideCrossing.Location = new System.Drawing.Point(30, 44);
            this.ckHideCrossing.Name = "ckHideCrossing";
            this.ckHideCrossing.Size = new System.Drawing.Size(124, 16);
            this.ckHideCrossing.TabIndex = 1;
            this.ckHideCrossing.Text = "걸친 부재도 숨김";
            this.ckHideCrossing.UseVisualStyleBackColor = true;
            this.ckHideCrossing.CheckedChanged += new System.EventHandler(this.ckHideCrossing_CheckedChanged);
            // 
            // ckHideBehind
            // 
            this.ckHideBehind.AutoSize = true;
            this.ckHideBehind.Checked = true;
            this.ckHideBehind.CheckState = System.Windows.Forms.CheckState.Checked;
            this.ckHideBehind.Location = new System.Drawing.Point(12, 22);
            this.ckHideBehind.Name = "ckHideBehind";
            this.ckHideBehind.Size = new System.Drawing.Size(216, 16);
            this.ckHideBehind.TabIndex = 0;
            this.ckHideBehind.Text = "CCTV 뒤쪽 숨김 (이동할 때 적용)";
            this.ckHideBehind.UseVisualStyleBackColor = true;
            this.ckHideBehind.CheckedChanged += new System.EventHandler(this.ckHideBehind_CheckedChanged);
            // 
            // groupBox4
            // 
            this.groupBox4.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox4.Controls.Add(this.txtDirZ);
            this.groupBox4.Controls.Add(this.txtDirY);
            this.groupBox4.Controls.Add(this.txtDirX);
            this.groupBox4.Location = new System.Drawing.Point(12, 294);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(294, 57);
            this.groupBox4.TabIndex = 3;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Direction";
            // 
            // txtDirZ
            // 
            this.txtDirZ.Location = new System.Drawing.Point(210, 22);
            this.txtDirZ.Name = "txtDirZ";
            this.txtDirZ.Size = new System.Drawing.Size(70, 21);
            this.txtDirZ.TabIndex = 2;
            // 
            // txtDirY
            // 
            this.txtDirY.Location = new System.Drawing.Point(109, 22);
            this.txtDirY.Name = "txtDirY";
            this.txtDirY.Size = new System.Drawing.Size(70, 21);
            this.txtDirY.TabIndex = 1;
            // 
            // txtDirX
            // 
            this.txtDirX.Location = new System.Drawing.Point(6, 22);
            this.txtDirX.Name = "txtDirX";
            this.txtDirX.Size = new System.Drawing.Size(70, 21);
            this.txtDirX.TabIndex = 0;
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.btnDown);
            this.groupBox2.Controls.Add(this.btnUp);
            this.groupBox2.Controls.Add(this.btnRight);
            this.groupBox2.Controls.Add(this.btnLeft);
            this.groupBox2.Location = new System.Drawing.Point(12, 169);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(294, 118);
            this.groupBox2.TabIndex = 1;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Controller";
            // 
            // btnDown
            // 
            this.btnDown.Location = new System.Drawing.Point(109, 79);
            this.btnDown.Name = "btnDown";
            this.btnDown.Size = new System.Drawing.Size(75, 23);
            this.btnDown.TabIndex = 3;
            this.btnDown.Text = "DOWN";
            this.btnDown.UseVisualStyleBackColor = true;
            this.btnDown.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnDown_MouseDown);
            this.btnDown.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnDown_MouseUp);
            // 
            // btnUp
            // 
            this.btnUp.Location = new System.Drawing.Point(109, 21);
            this.btnUp.Name = "btnUp";
            this.btnUp.Size = new System.Drawing.Size(75, 23);
            this.btnUp.TabIndex = 2;
            this.btnUp.Text = "UP";
            this.btnUp.UseVisualStyleBackColor = true;
            this.btnUp.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnUp_MouseDown);
            this.btnUp.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnUp_MouseUp);
            // 
            // btnRight
            // 
            this.btnRight.Location = new System.Drawing.Point(173, 50);
            this.btnRight.Name = "btnRight";
            this.btnRight.Size = new System.Drawing.Size(75, 23);
            this.btnRight.TabIndex = 1;
            this.btnRight.Text = "RIGHT";
            this.btnRight.UseVisualStyleBackColor = true;
            this.btnRight.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnRight_MouseDown);
            this.btnRight.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnRight_MouseUp);
            // 
            // btnLeft
            // 
            this.btnLeft.Location = new System.Drawing.Point(44, 50);
            this.btnLeft.Name = "btnLeft";
            this.btnLeft.Size = new System.Drawing.Size(75, 23);
            this.btnLeft.TabIndex = 0;
            this.btnLeft.Text = "LEFT";
            this.btnLeft.UseVisualStyleBackColor = true;
            this.btnLeft.MouseDown += new System.Windows.Forms.MouseEventHandler(this.btnLeft_MouseDown);
            this.btnLeft.MouseUp += new System.Windows.Forms.MouseEventHandler(this.btnLeft_MouseUp);
            // 
            // groupBox1
            // 
            this.groupBox1.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox1.Controls.Add(this.ckEnvironmentLight);
            this.groupBox1.Controls.Add(this.ckShadingEffect);
            this.groupBox1.Controls.Add(this.ckRealtimeShadow);
            this.groupBox1.Controls.Add(this.ckSilhouetteEdge);
            this.groupBox1.Controls.Add(this.numFOV);
            this.groupBox1.Controls.Add(this.tbFOV);
            this.groupBox1.Controls.Add(this.label1);
            this.groupBox1.Location = new System.Drawing.Point(12, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(294, 151);
            this.groupBox1.TabIndex = 0;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Option";
            // 
            // ckEnvironmentLight
            // 
            this.ckEnvironmentLight.AutoSize = true;
            this.ckEnvironmentLight.Location = new System.Drawing.Point(25, 115);
            this.ckEnvironmentLight.Name = "ckEnvironmentLight";
            this.ckEnvironmentLight.Size = new System.Drawing.Size(72, 16);
            this.ckEnvironmentLight.TabIndex = 6;
            this.ckEnvironmentLight.Text = "환경조명";
            this.ckEnvironmentLight.UseVisualStyleBackColor = true;
            this.ckEnvironmentLight.CheckedChanged += new System.EventHandler(this.ckEnvironmentLight_CheckedChanged);
            // 
            // ckShadingEffect
            // 
            this.ckShadingEffect.AutoSize = true;
            this.ckShadingEffect.Location = new System.Drawing.Point(188, 81);
            this.ckShadingEffect.Name = "ckShadingEffect";
            this.ckShadingEffect.Size = new System.Drawing.Size(48, 16);
            this.ckShadingEffect.TabIndex = 5;
            this.ckShadingEffect.Text = "음영";
            this.ckShadingEffect.UseVisualStyleBackColor = true;
            this.ckShadingEffect.CheckedChanged += new System.EventHandler(this.ckShadingEffect_CheckedChanged);
            // 
            // ckRealtimeShadow
            // 
            this.ckRealtimeShadow.AutoSize = true;
            this.ckRealtimeShadow.Location = new System.Drawing.Point(109, 81);
            this.ckRealtimeShadow.Name = "ckRealtimeShadow";
            this.ckRealtimeShadow.Size = new System.Drawing.Size(60, 16);
            this.ckRealtimeShadow.TabIndex = 4;
            this.ckRealtimeShadow.Text = "그림자";
            this.ckRealtimeShadow.UseVisualStyleBackColor = true;
            this.ckRealtimeShadow.CheckedChanged += new System.EventHandler(this.ckRealtimeShadow_CheckedChanged);
            // 
            // ckSilhouetteEdge
            // 
            this.ckSilhouetteEdge.AutoSize = true;
            this.ckSilhouetteEdge.Location = new System.Drawing.Point(25, 81);
            this.ckSilhouetteEdge.Name = "ckSilhouetteEdge";
            this.ckSilhouetteEdge.Size = new System.Drawing.Size(48, 16);
            this.ckSilhouetteEdge.TabIndex = 3;
            this.ckSilhouetteEdge.Text = "윤곽";
            this.ckSilhouetteEdge.UseVisualStyleBackColor = true;
            this.ckSilhouetteEdge.CheckedChanged += new System.EventHandler(this.ckSilhouetteEdge_CheckedChanged);
            // 
            // numFOV
            // 
            this.numFOV.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.numFOV.Location = new System.Drawing.Point(220, 50);
            this.numFOV.Maximum = new decimal(new int[] {
            120,
            0,
            0,
            0});
            this.numFOV.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            0});
            this.numFOV.Name = "numFOV";
            this.numFOV.Size = new System.Drawing.Size(60, 21);
            this.numFOV.TabIndex = 2;
            this.numFOV.Value = new decimal(new int[] {
            60,
            0,
            0,
            0});
            this.numFOV.ValueChanged += new System.EventHandler(this.numFOV_ValueChanged);
            // 
            // tbFOV
            // 
            this.tbFOV.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.tbFOV.Location = new System.Drawing.Point(58, 20);
            this.tbFOV.Maximum = 120;
            this.tbFOV.Minimum = 1;
            this.tbFOV.Name = "tbFOV";
            this.tbFOV.Size = new System.Drawing.Size(230, 45);
            this.tbFOV.TabIndex = 1;
            this.tbFOV.TickFrequency = 10;
            this.tbFOV.Value = 60;
            this.tbFOV.ValueChanged += new System.EventHandler(this.tbFOV_ValueChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(23, 27);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(29, 12);
            this.label1.TabIndex = 0;
            this.label1.Text = "FOV";
            // 
            // FrmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 12F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1330, 829);
            this.Controls.Add(this.splitContainer1);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FrmMain";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "VIZCore3DX.NET.Camera.CCTV";
            this.splitContainer1.Panel1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox5.ResumeLayout(false);
            this.groupBox5.PerformLayout();
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.tbFOV)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numFOV)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.CheckBox ckEnvironmentLight;
        private System.Windows.Forms.CheckBox ckShadingEffect;
        private System.Windows.Forms.CheckBox ckRealtimeShadow;
        private System.Windows.Forms.CheckBox ckSilhouetteEdge;
        private System.Windows.Forms.NumericUpDown numFOV;
        private System.Windows.Forms.TrackBar tbFOV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.TextBox txtDirZ;
        private System.Windows.Forms.TextBox txtDirY;
        private System.Windows.Forms.TextBox txtDirX;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnDown;
        private System.Windows.Forms.Button btnUp;
        private System.Windows.Forms.Button btnRight;
        private System.Windows.Forms.Button btnLeft;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListView lvList;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.TextBox txtKeyword;
        private System.Windows.Forms.Button btnRegister;
        private System.Windows.Forms.GroupBox groupBox5;
        private System.Windows.Forms.CheckBox ckHideBehind;
        private System.Windows.Forms.CheckBox ckHideCrossing;
        private System.Windows.Forms.CheckBox ckShowCctv;
        private System.Windows.Forms.Button btnHideBetween;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Label lblHide;
    }
}

