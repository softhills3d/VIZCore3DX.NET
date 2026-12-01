using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace VIZCore3DX.NET.Camera.CCTV.V2
{
    public partial class FrmMain : Form
    {
        // VIZCore3DX.NET 선언
        private VIZCore3DX.NET.VIZCore3DXControl vizcore3dx;

        // 위치 표식(형상)의 분류 이름과 색
        private const string MarkerCategory = "CCTV_MARKER";
        private static readonly System.Drawing.Color MarkerColor = System.Drawing.Color.OrangeRed;

        // 3인칭 미니뷰 카메라 거리·확대 배율
        private const float ThirdPersonBackScale = 0.75f;
        private const float ThirdPersonZoomScale = 4f;
        private const float ThirdPersonFallbackSize = 500f;

        // CCTV 위치에서 모델 중심까지 이보다 가까우면 방향을 정할 수 없어 건너뜁니다.
        private const float MinDirectionLength = 1f;

        // 회전 버튼을 누르고 있는 동안 한 번에 도는 각(도)
        private const double RotateStepDeg = 0.6;

        // 누르고 있는 회전 버튼의 좌우·상하 각 (+ 는 왼쪽 / 위쪽)
        private double _rotateYaw;
        private double _rotatePitch;

        // 수평 화각의 허용 범위(도)
        private const double HorizontalAngleMin = 1.0;
        private const double HorizontalAngleMax = 170.0;

        // 옵저버 ID ↔ CCTV 노드
        private Dictionary<int, VIZCore3DX.NET.Data.Node> _nodes = new Dictionary<int, VIZCore3DX.NET.Data.Node>();

        // 목록 행 ↔ 옵저버 ID (표와 같은 순서)
        private List<int> _rowIds = new List<int>();

        // 목록 갱신 중에는 선택 이벤트를 되돌려 보내지 않습니다.
        private bool _syncing;

        // 선택이 바뀐 클릭을 선택 이벤트에서 이미 처리했는지
        private bool _selectionHandled;

        // 여러 개를 한꺼번에 등록하는 동안에는 항목이 생길 때마다 표를 다시 그리지 않습니다.
        private bool _batching;

        // 표식 하나에 묶는 노드 수
        private const int MarkerBatchSize = 64;

        // 속성으로 등록할 때 찾는 속성 분류
        private const string AttributeCategory = "GENERAL";

        // 3인칭 미니뷰를 보여 주는 중인지
        private bool _miniViewShown;

        public FrmMain()
        {
            InitializeComponent();

            // Initialize VIZCore3DX.NET
            VIZCore3DX.NET.ModuleInitializer.Run();

            // Construction
            vizcore3dx = new VIZCore3DX.NET.VIZCore3DXControl();
            vizcore3dx.Dock = DockStyle.Fill;
            splitContainer2.Panel1.Controls.Add(vizcore3dx);

            // Event
            vizcore3dx.OnInitializedVIZCore3DX += VIZCore3DX_OnInitializedVIZCore3DX;
        }

        private void VIZCore3DX_OnInitializedVIZCore3DX(object sender, EventArgs e)
        {
            // ================================================================
            // Example
            // ================================================================

            // 라이선스 파일을 통한 인증
            //VIZCore3DX.NET.Data.LicenseResults result = vizcore3dx.License.LicenseFile("C:\\Temp\\VIZCore3DX.NET.lic");

            // 라이선스 서버를 통한 인증
            VIZCore3DX.NET.Data.LicenseResults result = vizcore3dx.License.LicenseServer("127.0.0.1", 8901);

            // ================================================================
            // License
            // ================================================================

            if (result != VIZCore3DX.NET.Data.LicenseResults.SUCCESS)
            {
                MessageBox.Show(string.Format("LICENSE CODE : {0}", result.ToString()), "VIZCore3DX.NET", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            InitializeVIZCore3DX();
            InitializeVIZCore3DXEvent();
        }

        private void InitializeVIZCore3DX()
        {
            // 리본 UI 를 기본으로 켜고, 이 예제가 다루는 리본·패널 탭만 남깁니다.
            vizcore3dx.RibbonMode = true;
            ShowRibbonTabs(VIZCore3DX.NET.Data.ToolbarKind.Observer);
            ShowAttributeTabs();

            // 표시 효과 체크는 뷰어의 현재 값에서 시작합니다.
            _syncing = true;
            chkSilhouetteEdge.Checked = vizcore3dx.View.SilhouetteEdge;
            chkRealtimeShadow.Checked = vizcore3dx.View.RealtimeShadow;
            chkShadingEffect.Checked = vizcore3dx.View.ShadingEffect;
            chkEnvironmentLight.Checked = vizcore3dx.View.EnvironmentLight;
            _syncing = false;

            // CCTV 자리에 그려지는 CCTV 형상은 숨긴 채로 시작합니다. "CCTV 형상 표시" 로 켭니다.
            vizcore3dx.Observer.Style.ShowFigure = chkFigure.Checked;

            // 시점 중 왼쪽 버튼으로 끌어 시선을 돌리는 기능은 켠 채로 시작합니다.
            vizcore3dx.Observer.IsViewMouseLookEnabled = chkMouseLook.Checked;

            SetStatus("모델을 열어 주세요.");
        }

        // CCTV 목록은 뷰어가 소유하므로, 변경 이벤트를 받아 표를 다시 그립니다.
        // 내장 옵저버 탭·우클릭 메뉴로 바뀐 것도 같은 이벤트로 들어옵니다.
        private void InitializeVIZCore3DXEvent()
        {
            vizcore3dx.Model.OnModelOpenedEvent -= Model_OnModelOpenedEvent;
            vizcore3dx.Model.OnModelOpenedEvent += Model_OnModelOpenedEvent;
            vizcore3dx.Observer.OnObserverCreatedEvent -= Observer_OnObserverCreatedEvent;
            vizcore3dx.Observer.OnObserverCreatedEvent += Observer_OnObserverCreatedEvent;
            vizcore3dx.Observer.OnObserverDeletedEvent -= Observer_OnObserverDeletedEvent;
            vizcore3dx.Observer.OnObserverDeletedEvent += Observer_OnObserverDeletedEvent;
            vizcore3dx.Observer.OnObserverClearedEvent -= Observer_OnObserverClearedEvent;
            vizcore3dx.Observer.OnObserverClearedEvent += Observer_OnObserverClearedEvent;
            vizcore3dx.Observer.OnObserverChangedEvent -= Observer_OnObserverChangedEvent;
            vizcore3dx.Observer.OnObserverChangedEvent += Observer_OnObserverChangedEvent;
            vizcore3dx.Observer.OnObserverSelectedChangedEvent -= Observer_OnObserverSelectedChangedEvent;
            vizcore3dx.Observer.OnObserverSelectedChangedEvent += Observer_OnObserverSelectedChangedEvent;
            vizcore3dx.Observer.OnObserverVisibleChangedEvent -= Observer_OnObserverVisibleChangedEvent;
            vizcore3dx.Observer.OnObserverVisibleChangedEvent += Observer_OnObserverVisibleChangedEvent;
            vizcore3dx.Observer.OnObserverViewChangedEvent -= Observer_OnObserverViewChangedEvent;
            vizcore3dx.Observer.OnObserverViewChangedEvent += Observer_OnObserverViewChangedEvent;
        }

        // 창을 닫기 전에 이벤트 구독을 먼저 풉니다.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            tmrRotate.Stop();
            vizcore3dx.Model.OnModelOpenedEvent -= Model_OnModelOpenedEvent;

            vizcore3dx.Observer.OnObserverCreatedEvent -= Observer_OnObserverCreatedEvent;
            vizcore3dx.Observer.OnObserverDeletedEvent -= Observer_OnObserverDeletedEvent;
            vizcore3dx.Observer.OnObserverClearedEvent -= Observer_OnObserverClearedEvent;
            vizcore3dx.Observer.OnObserverChangedEvent -= Observer_OnObserverChangedEvent;
            vizcore3dx.Observer.OnObserverSelectedChangedEvent -= Observer_OnObserverSelectedChangedEvent;
            vizcore3dx.Observer.OnObserverVisibleChangedEvent -= Observer_OnObserverVisibleChangedEvent;
            vizcore3dx.Observer.OnObserverViewChangedEvent -= Observer_OnObserverViewChangedEvent;

            base.OnFormClosing(e);
        }

        // 모델이 열리면 미니뷰를 미리 붙여 둡니다. 리본의 모델 열기로 열어도 같습니다.
        private void Model_OnModelOpenedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ModelOpendEventArgs e)
        {
            RunOnUi(AttachMiniView);
        }

        private void Observer_OnObserverCreatedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ObserverEventArgs e)
        {
            if (_batching) return;
            RunOnUi(RefreshList);
        }

        // 삭제된 CCTV 는 노드 연결과 위치 표식도 함께 지웁니다.
        private void Observer_OnObserverDeletedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ObserverEventArgs e)
        {
            List<int> ids = e.IDs ?? new List<int>();
            RunOnUi(() => DropNodes(ids));
        }

        private void Observer_OnObserverClearedEvent(object sender, EventArgs e)
        {
            RunOnUi(() => DropNodes(null));
        }

        // 방향이 바뀌면(회전 버튼·방향키) 방향 표시만 고치고, 이름이 바뀌면 표를 다시 그립니다.
        private void Observer_OnObserverChangedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ObserverChangedEventArgs e)
        {
            if (e.Reason == VIZCore3DX.NET.Data.ObserverChangeReason.Direction) RunOnUi(() => { ShowDirection(); FollowMiniView(); });
            else if (e.Reason == VIZCore3DX.NET.Data.ObserverChangeReason.Name) RunOnUi(RefreshList);
        }

        // 뷰에서 표식을 우클릭해도 선택이 바뀌므로 표의 선택 행을 맞춥니다.
        private void Observer_OnObserverSelectedChangedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ObserverEventArgs e)
        {
            RunOnUi(SyncSelectionFromViewer);
        }

        private void Observer_OnObserverVisibleChangedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ObserverEventArgs e)
        {
            RunOnUi(RefreshList);
        }

        // 시점에 들어가고 나올 때 버튼·미니뷰·상태 문구를 맞춥니다. 나오면 진입 전 카메라는 자동으로 돌아옵니다.
        private void Observer_OnObserverViewChangedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ObserverViewChangedEventArgs e)
        {
            int id = e.ID;
            RunOnUi(() => ApplyViewState(id));
        }

        #region 1. 모델
        // CCTV 노드가 들어 있는 모델을 엽니다. 이전 모델의 노드 연결과 표식은 비웁니다.
        private void btnOpenModel_Click(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.OpenFileDialog() == false) return;

            _nodes.Clear();
            vizcore3dx.Shape.Delete(MarkerCategory);
            HideMiniView();
            RefreshList();
            SetStatus("모델을 열었습니다.");
        }
        #endregion

        #region 2. CCTV 등록
        // 이름으로 CCTV 노드를 찾아 노드마다 CCTV 센서를 등록하고, 가려져도 보이는 위치 표식을 그립니다.
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (string.IsNullOrWhiteSpace(txtKeyword.Text)) { SetStatus("검색어를 입력하세요."); return; }

            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            List<VIZCore3DX.NET.Data.Node> nodes = vizcore3dx.Object3D.Find.QuickSearch(txtKeyword.Text, false);
            if (nodes.Count == 0)
            {
                SetStatus(string.Format("'{0}' 이(가) 들어간 노드가 없습니다.", txtKeyword.Text));
                return;
            }

            RegisterAll(nodes, watch.ElapsedMilliseconds);
        }

        // 속성(이름=값)이 일치하는 노드를 찾아 CCTV 로 등록합니다. 이름 검색보다 정확하게 CCTV 만 고릅니다.
        private void btnRegisterByAttribute_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            string[] pair = txtAttribute.Text.Split(new char[] { '=' }, 2);
            if (pair.Length != 2 || pair[0].Trim().Length == 0 || pair[1].Trim().Length == 0)
            {
                SetStatus("속성을 '이름=값' 으로 입력하세요. (예: PURPOSE=CAMERA)");
                return;
            }

            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            List<VIZCore3DX.NET.Data.Node> nodes = vizcore3dx.Object3D.UDA.GetCategoryNameValueNodes(AttributeCategory, pair[0].Trim(), pair[1].Trim(), true);
            if (nodes.Count == 0)
            {
                SetStatus(string.Format("속성 '{0}' 인 노드가 없습니다.", txtAttribute.Text));
                return;
            }

            RegisterAll(nodes, watch.ElapsedMilliseconds);
        }

        // 지금 보고 있는 카메라 위치를 좌표 입력에 채웁니다.
        private void btnFromCamera_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            VIZCore3DX.NET.Data.CameraData camera = vizcore3dx.View.GetCameraData();
            if (camera == null || camera.EyePosition == null) return;

            numX.Value = Clamp(numX, camera.EyePosition.X);
            numY.Value = Clamp(numY, camera.EyePosition.Y);
            numZ.Value = Clamp(numZ, camera.EyePosition.Z);
        }

        // 노드 없이 입력한 좌표에 CCTV 를 등록합니다. 방향은 모델 중심을 향합니다.
        private void btnAddAt_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            VIZCore3DX.NET.Data.Vector3D position = new VIZCore3DX.NET.Data.Vector3D((float)numX.Value, (float)numY.Value, (float)numZ.Value);
            VIZCore3DX.NET.Data.BoundBox3D model = vizcore3dx.Model.BoundBox;
            VIZCore3DX.NET.Data.Vector3D direction = new VIZCore3DX.NET.Data.Vector3D(model.CenterX, model.CenterY, model.CenterZ) - position;
            if (direction.Length() < MinDirectionLength) { SetStatus("모델 중심과 같은 자리에는 등록할 수 없습니다."); return; }

            string name = string.Format("CCTV #{0}", vizcore3dx.Observer.Count + 1);
            int id = vizcore3dx.Observer.AddSensor(VIZCore3DX.NET.Data.ObserverSensorType.Cctv, position, direction.GetNormalized(), name);
            if (id < 0) { SetStatus(string.Format("등록하지 못했습니다 : {0}", vizcore3dx.Observer.LastOperationResult)); return; }

            // 추가할 때는 설치면에서 조금 띄워 놓으므로, 입력한 좌표 그대로 두려면 위치를 한 번 더 넣습니다.
            vizcore3dx.Observer.GetItem(id).Position = position;

            RefreshRanges();
            RefreshList();
            vizcore3dx.Observer.SetSelectedOnly(id);
            vizcore3dx.Observer.FitCameraTo(id);
            SetStatus(string.Format("{0} 등록 — 좌표 ({1}, {2}, {3})", name, numX.Value, numY.Value, numZ.Value));
        }

        // 위치 표식을 켜고 끕니다. 켜면 등록한 CCTV 노드마다 다시 그립니다.
        private void chkMarker_CheckedChanged(object sender, EventArgs e)
        {
            int failed = RefreshMarkers();
            if (failed > 0) SetStatus(string.Format("표식을 만들지 못한 노드 {0}개", failed));
        }

        // CCTV 자리에 그려지는 CCTV 형상을 켜고 끕니다. 끄면 모델에 있는 CCTV 만 보입니다.
        private void chkFigure_CheckedChanged(object sender, EventArgs e)
        {
            vizcore3dx.Observer.Style.ShowFigure = chkFigure.Checked;
        }

        // 등록한 CCTV 의 시야 범위를 켜고 끕니다.
        private void chkRange_CheckedChanged(object sender, EventArgs e)
        {
            RefreshRanges();
        }
        #endregion

        #region 3. 시점
        // 표에서 고른 행을 뷰어의 선택 상태로 보내고, 한 행이면 그 CCTV 가 보이도록 카메라를 옮깁니다.
        private void dgvCctv_SelectionChanged(object sender, EventArgs e)
        {
            if (_syncing) return;

            _selectionHandled = true;
            SelectFromGrid();
        }

        // 같은 행을 다시 클릭해도 카메라를 그 CCTV 로 옮깁니다. 선택이 바뀐 클릭은 위에서 이미 처리했으므로 건너뜁니다.
        private void dgvCctv_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || _syncing) return;
            if (_selectionHandled) { _selectionHandled = false; return; }

            SelectFromGrid();
        }

        // 행을 더블클릭하면 그 CCTV 의 시점으로 들어갑니다. 이미 그 CCTV 의 시점이면 나옵니다.
        private void dgvCctv_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _rowIds.Count) return;
            if (!IsModelOpened()) return;

            int id = _rowIds[e.RowIndex];
            if (vizcore3dx.Observer.ViewID == id) { vizcore3dx.Observer.ExitView(); return; }

            if (vizcore3dx.Observer.EnterView(id) == false)
                SetStatus(string.Format("시점에 들어가지 못했습니다 : {0}", vizcore3dx.Observer.LastOperationResult));
        }

        // 방향 입력을 더블클릭하면 지금 보고 있는 카메라의 방향을 채웁니다. [적용] 을 눌러야 CCTV 에 들어갑니다.
        private void txtDirection_DoubleClick(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            VIZCore3DX.NET.Data.CameraData camera = vizcore3dx.View.GetCameraData();
            if (camera == null || camera.CameraDirection == null) return;

            txtDirX.Text = camera.CameraDirection.X.ToString("F4");
            txtDirY.Text = camera.CameraDirection.Y.ToString("F4");
            txtDirZ.Text = camera.CameraDirection.Z.ToString("F4");
        }

        // 입력한 X/Y/Z 를 CCTV 가 보는 방향으로 넣습니다. 길이는 자동으로 1 로 맞춰지고, 시점 중이면 화면도 그 방향으로 돕니다.
        // 방향은 CCTV 항목에 기록되므로 JSON 으로 내보낼 때 함께 저장됩니다.
        private void btnApplyDirection_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            int id = CurrentId();
            if (id < 0) { SetStatus("목록에서 CCTV 를 하나 선택하세요."); return; }

            float x, y, z;
            if (!float.TryParse(txtDirX.Text, out x) || !float.TryParse(txtDirY.Text, out y) || !float.TryParse(txtDirZ.Text, out z))
            {
                SetStatus("방향 X/Y/Z 에 숫자를 입력하세요.");
                return;
            }

            VIZCore3DX.NET.Data.Vector3D direction = new VIZCore3DX.NET.Data.Vector3D(x, y, z);
            if (direction.Length() < 1e-6f) { SetStatus("방향이 (0, 0, 0) 일 수는 없습니다."); return; }

            vizcore3dx.Observer.GetItem(id).Direction = direction.GetNormalized();
            ShowDirection();
            SetStatus("CCTV 방향을 바꿨습니다.");
        }

        // 슬라이더 값을 숫자 입력으로 보냅니다. 화각 적용은 numFov_ValueChanged 가 합니다.
        private void tbFov_ValueChanged(object sender, EventArgs e)
        {
            if (numFov.Value != tbFov.Value) numFov.Value = tbFov.Value;
        }

        // 왼쪽으로 돌립니다. 누르고 있는 동안 계속 돕니다.
        private void btnLeft_MouseDown(object sender, MouseEventArgs e)
        {
            StartRotate(RotateStepDeg, 0);
        }

        // 오른쪽으로 돌립니다.
        private void btnRight_MouseDown(object sender, MouseEventArgs e)
        {
            StartRotate(-RotateStepDeg, 0);
        }

        // 위로 돌립니다.
        private void btnUp_MouseDown(object sender, MouseEventArgs e)
        {
            StartRotate(0, RotateStepDeg);
        }

        // 아래로 돌립니다.
        private void btnDown_MouseDown(object sender, MouseEventArgs e)
        {
            StartRotate(0, -RotateStepDeg);
        }

        // 버튼에서 손을 떼면 회전을 멈춥니다.
        private void btnRotate_MouseUp(object sender, MouseEventArgs e)
        {
            tmrRotate.Stop();
        }

        // CCTV 의 시선을 돌립니다. 그 CCTV 의 시점으로 보고 있으면 화면도 함께 돕니다.
        private void tmrRotate_Tick(object sender, EventArgs e)
        {
            int id = CurrentId();
            if (id < 0 || !vizcore3dx.Model.IsOpen()) { tmrRotate.Stop(); return; }

            vizcore3dx.Observer.Rotate(id, _rotateYaw, _rotatePitch);
        }

        // 선택한 CCTV 의 수직 화각을 바꿉니다. 시점 중이면 화면에 바로 반영됩니다. 수평 화각은 4:3 비율로 맞춥니다.
        private void numFov_ValueChanged(object sender, EventArgs e)
        {
            tbFov.Value = (int)Math.Max(tbFov.Minimum, Math.Min(tbFov.Maximum, numFov.Value));

            if (_syncing) return;
            if (!IsModelOpened()) return;

            double vertical = (double)numFov.Value;
            double horizontal = Math.Max(HorizontalAngleMin, Math.Min(HorizontalAngleMax, vertical * 4.0 / 3.0));

            List<int> ids = SelectedIds();
            int viewId = vizcore3dx.Observer.ViewID;
            if (viewId >= 0 && !ids.Contains(viewId)) ids.Add(viewId);

            vizcore3dx.BeginUpdate();
            try
            {
                foreach (int id in ids)
                {
                    VIZCore3DX.NET.Data.ObserverItem item = vizcore3dx.Observer.GetItem(id);
                    if (item == null) continue;

                    item.VerticalAngleDeg = vertical;
                    item.HorizontalAngleDeg = horizontal;
                }
            }
            finally
            {
                vizcore3dx.EndUpdate();
            }
        }

        // 선택한 CCTV 의 자리에서 보는 시점으로 들어갑니다.
        private void btnEnter_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            List<int> ids = SelectedIds();
            if (ids.Count != 1) { SetStatus("목록에서 CCTV 를 하나 선택하세요."); return; }

            if (vizcore3dx.Observer.EnterView(ids[0]) == false)
                SetStatus(string.Format("시점에 들어가지 못했습니다 : {0}", vizcore3dx.Observer.LastOperationResult));
        }

        // 시점에서 나옵니다. 카메라는 진입 전 화면으로 돌아갑니다.
        private void btnExit_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            vizcore3dx.Observer.ExitView();
        }

        // 시점 중 왼쪽 버튼으로 끌어 시선을 돌릴 수 있게 합니다. 돌린 시선은 CCTV 의 방향에 반영됩니다. 휠과 이동은 계속 막힙니다.
        private void chkMouseLook_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            vizcore3dx.Observer.IsViewMouseLookEnabled = chkMouseLook.Checked;
        }

        // 시점 중이면 3인칭 미니뷰를 바로 보이거나 숨깁니다.
        private void chkMiniView_CheckedChanged(object sender, EventArgs e)
        {
            int id = vizcore3dx.Observer.ViewID;
            if (id < 0) return;

            if (chkMiniView.Checked) ShowMiniView(id);
            else HideMiniView();
        }
        #endregion

        #region 4. 표시 효과
        // 실루엣 에지를 켜고 끕니다.
        private void chkSilhouetteEdge_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            vizcore3dx.View.SilhouetteEdge = chkSilhouetteEdge.Checked;
        }

        // 실시간 그림자를 켜고 끕니다.
        private void chkRealtimeShadow_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            vizcore3dx.View.RealtimeShadow = chkRealtimeShadow.Checked;
        }

        // 음영 효과를 켜고 끕니다.
        private void chkShadingEffect_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            vizcore3dx.View.ShadingEffect = chkShadingEffect.Checked;
        }

        // 환경광을 켜고 끕니다.
        private void chkEnvironmentLight_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            vizcore3dx.View.EnvironmentLight = chkEnvironmentLight.Checked;
        }
        #endregion

        #region 5. 파일
        // CCTV 전체를 JSON 파일로 저장합니다. 노드 연결은 이름으로 남습니다.
        private void btnExport_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (vizcore3dx.Observer.Count == 0) { SetStatus("저장할 CCTV 가 없습니다."); return; }

            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Filter = "CCTV JSON (*.json)|*.json";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                bool ok = vizcore3dx.Observer.Export(dialog.FileName);
                SetStatus(ok ? "CCTV 를 저장했습니다." : string.Format("저장하지 못했습니다 : {0}", vizcore3dx.Observer.LastOperationResult));
            }
        }

        // JSON 파일의 CCTV 를 덧붙이고, 이름이 같은 노드를 다시 찾아 표식을 복원합니다.
        // 이미 등록된 노드의 CCTV 가 들어 있으면 어느 쪽을 남길지 묻습니다.
        private void btnImport_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Filter = "CCTV JSON (*.json)|*.json";
                if (dialog.ShowDialog(this) != DialogResult.OK) return;

                Dictionary<long, int> before = IdsByNode();
                List<int> ids = new List<int>();
                int mapped = 0;

                // 등록과 같이 화면·목록 갱신은 끝에 한 번만 합니다.
                RunBatch(() =>
                {
                    ids = vizcore3dx.Observer.Import(dialog.FileName, VIZCore3DX.NET.Data.ObserverImportMode.Append);
                    mapped = RemapNodes(ids);
                });

                int overlapped = ResolveImported(ids, before);

                RunBatch(() =>
                {
                    RefreshMarkers();
                    RefreshRanges();
                });

                RefreshList();
                SetStatus(string.Format("가져오기 {0}개, 노드 연결 {1}개{2}", ids.Count, mapped,
                    overlapped > 0 ? string.Format(", 이미 등록된 노드와 겹침 {0}개", overlapped) : string.Empty));
            }
        }
        #endregion

        #region 6. 정리
        // 시점에서 나온 뒤 CCTV·위치 표식·노드 연결을 모두 지웁니다.
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            if (vizcore3dx.Observer.ViewID >= 0) vizcore3dx.Observer.ExitView();

            vizcore3dx.Observer.Clear();
            vizcore3dx.Shape.Delete(MarkerCategory);
            _nodes.Clear();
            HideMiniView();
            RefreshList();
            SetStatus("CCTV 를 모두 삭제했습니다.");
        }
        #endregion

        #region Helpers
        // 모델이 열려 있지 않으면 상태 문구를 남기고 false 를 돌려줍니다.
        private bool IsModelOpened()
        {
            if (vizcore3dx.Model.IsOpen()) return true;

            SetStatus("먼저 모델을 여세요.");
            return false;
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        private void RunOnUi(Action action)
        {
            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        // 회전·방향 표시의 대상 : 시점 중이면 그 CCTV, 아니면 목록에서 하나만 고른 CCTV (없으면 -1)
        private int CurrentId()
        {
            int viewId = vizcore3dx.Observer.ViewID;
            if (viewId >= 0) return viewId;

            List<int> ids = SelectedIds();
            return ids.Count == 1 ? ids[0] : -1;
        }

        private void StartRotate(double yaw, double pitch)
        {
            if (!IsModelOpened()) return;
            if (CurrentId() < 0) { SetStatus("목록에서 CCTV 를 하나 선택하세요."); return; }

            _rotateYaw = yaw;
            _rotatePitch = pitch;
            tmrRotate.Start();
        }

        // 대상 CCTV 가 보는 방향을 표시합니다.
        private void ShowDirection()
        {
            int id = CurrentId();
            VIZCore3DX.NET.Data.ObserverItem item = id < 0 ? null : vizcore3dx.Observer.GetItem(id);
            bool has = item != null && item.Direction != null;

            txtDirX.Text = has ? item.Direction.X.ToString("F4") : string.Empty;
            txtDirY.Text = has ? item.Direction.Y.ToString("F4") : string.Empty;
            txtDirZ.Text = has ? item.Direction.Z.ToString("F4") : string.Empty;
        }

        // 찾은 노드를 한꺼번에 등록합니다. CCTV 가 많아도 느려지지 않도록
        // 화면 갱신은 끝에 한 번, 목록도 끝에 한 번, 표식은 새로 등록한 노드만 묶어서 만듭니다.
        private void RegisterAll(List<VIZCore3DX.NET.Data.Node> nodes, long searchMs)
        {
            List<VIZCore3DX.NET.Data.Node> top = TopmostOnly(nodes);

            // 이미 등록된 CCTV 가 섞여 있으면 지우고 다시 등록할지 묻습니다.
            List<int> existing = ExistingIds(top);
            DialogResult answer = existing.Count == 0 ? DialogResult.No : AskReplace(top.Count, existing.Count);
            if (answer == DialogResult.Cancel) { SetStatus("등록을 취소했습니다."); return; }
            bool replace = answer == DialogResult.Yes;

            System.Diagnostics.Stopwatch watch = System.Diagnostics.Stopwatch.StartNew();
            List<VIZCore3DX.NET.Data.Node> added = new List<VIZCore3DX.NET.Data.Node>();
            long registerMs = 0;
            int failed = 0;

            RunBatch(() =>
            {
                if (replace) DeleteItems(existing);
                RegisterNodes(top, added);
                registerMs = watch.ElapsedMilliseconds;

                watch.Restart();
                if (replace) failed = RefreshMarkers();
                else if (chkMarker.Checked) failed = CreateMarkers(added);
                RefreshRanges();
            });

            RefreshList();
            SetStatus(string.Format("CCTV {0}개 등록 (검색 {1} ms · 등록 {2} ms · 표식 {3} ms{4})", added.Count, searchMs, registerMs,
                watch.ElapsedMilliseconds, failed > 0 ? string.Format(" · 표식 실패 {0}개", failed) : string.Empty));
        }

        // 여러 개를 한꺼번에 바꾸는 동안 화면 갱신과 목록 다시 그리기를 미뤄 둡니다.
        private void RunBatch(Action work)
        {
            _batching = true;
            vizcore3dx.BeginUpdate();
            try
            {
                work();
            }
            finally
            {
                vizcore3dx.EndUpdate();
                _batching = false;
            }
        }

        // 노드 → 그 노드에 연결된 CCTV 아이디
        private Dictionary<long, int> IdsByNode()
        {
            Dictionary<long, int> map = new Dictionary<long, int>();
            foreach (KeyValuePair<int, VIZCore3DX.NET.Data.Node> pair in _nodes) map[NodeKey(pair.Value)] = pair.Key;
            return map;
        }

        // 찾은 노드 가운데 이미 CCTV 로 등록된 것의 아이디
        private List<int> ExistingIds(List<VIZCore3DX.NET.Data.Node> nodes)
        {
            Dictionary<long, int> map = IdsByNode();
            List<int> ids = new List<int>();
            foreach (VIZCore3DX.NET.Data.Node node in nodes)
            {
                int id;
                if (map.TryGetValue(NodeKey(node), out id)) ids.Add(id);
            }
            return ids;
        }

        // 이미 등록된 CCTV 를 지우고 다시 등록할지 묻습니다. 기본 선택은 [아니요](그대로 두기)입니다.
        private DialogResult AskReplace(int found, int existing)
        {
            string message = string.Format("찾은 CCTV {0}개 중 {1}개는 이미 등록되어 있습니다.\r\n\r\n"
                + "[예] 지우고 다시 등록합니다. 그동안 맞춘 방향과 화각은 처음 값으로 돌아갑니다.\r\n"
                + "[아니요] 그대로 두고 새로 찾은 것만 등록합니다.\r\n"
                + "[취소] 등록하지 않습니다.", found, existing);
            return MessageBox.Show(this, message, Text, MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2);
        }

        // CCTV 를 지우고 노드 연결도 뺍니다.
        private void DeleteItems(List<int> ids)
        {
            vizcore3dx.Observer.Delete(ids);
            foreach (int id in ids) _nodes.Remove(id);
        }

        // 가져온 CCTV 가 이미 등록된 노드와 겹치면 어느 쪽을 남길지 묻고 한쪽을 지웁니다. 지운 개수를 돌려줍니다.
        private int ResolveImported(List<int> imported, Dictionary<long, int> before)
        {
            List<int> oldIds = new List<int>();
            List<int> newIds = new List<int>();
            foreach (int id in imported)
            {
                VIZCore3DX.NET.Data.Node node;
                int oldId;
                if (!_nodes.TryGetValue(id, out node) || !before.TryGetValue(NodeKey(node), out oldId)) continue;

                oldIds.Add(oldId);
                newIds.Add(id);
            }
            if (newIds.Count == 0) return 0;

            string message = string.Format("가져온 CCTV 중 {0}개는 이미 등록된 노드의 것입니다.\r\n\r\n"
                + "[예] 가져온 값(저장해 둔 방향·화각)으로 바꿉니다.\r\n"
                + "[아니요] 지금 등록된 것을 그대로 둡니다.", newIds.Count);
            bool useImported = MessageBox.Show(this, message, Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;

            RunBatch(() => DeleteItems(useImported ? oldIds : newIds));
            return newIds.Count;
        }

        // 찾은 노드 가운데 가장 위 노드만 남깁니다. CCTV 어셈블리와 그 하위 부품이 함께 찾아지면
        // (이름에 같은 검색어가 들어간 경우) 하위 부품은 빼서 CCTV 한 대가 한 번만 등록되게 합니다.
        private static List<VIZCore3DX.NET.Data.Node> TopmostOnly(List<VIZCore3DX.NET.Data.Node> nodes)
        {
            HashSet<long> found = new HashSet<long>();
            foreach (VIZCore3DX.NET.Data.Node node in nodes) found.Add(NodeKey(node));

            // 상위 노드 → "그 노드나 그 위에 찾은 노드가 있는지" 를 기억해 같은 상위를 다시 올라가지 않습니다.
            Dictionary<long, bool> memo = new Dictionary<long, bool>();
            List<VIZCore3DX.NET.Data.Node> result = new List<VIZCore3DX.NET.Data.Node>();
            foreach (VIZCore3DX.NET.Data.Node node in nodes)
                if (!HasAncestorIn(node, found, memo)) result.Add(node);
            return result;
        }

        // 상위 노드를 따라 올라가며 찾은 노드에 들어 있는지 봅니다. 최상위 노드는 상위가 자기 자신으로 나오므로 거기서 멈춥니다.
        private static bool HasAncestorIn(VIZCore3DX.NET.Data.Node node, HashSet<long> found, Dictionary<long, bool> memo)
        {
            List<long> path = new List<long>();
            bool result = false;
            long key = NodeKey(node);
            for (VIZCore3DX.NET.Data.Node parent = node.GetParent(); parent != null; parent = parent.GetParent())
            {
                long parentKey = NodeKey(parent);
                if (parentKey == key) break;
                if (memo.TryGetValue(parentKey, out result)) break;

                path.Add(parentKey);
                if (found.Contains(parentKey)) { result = true; break; }
                key = parentKey;
            }

            foreach (long visited in path) memo[visited] = result;
            return result;
        }

        // 노드마다 CCTV 센서를 추가합니다. 위치는 노드 중심, 방향은 모델 중심을 향합니다. 이미 등록한 노드는 건너뜁니다.
        private void RegisterNodes(List<VIZCore3DX.NET.Data.Node> nodes, List<VIZCore3DX.NET.Data.Node> added)
        {
            HashSet<long> mapped = new HashSet<long>();
            foreach (VIZCore3DX.NET.Data.Node node in _nodes.Values) mapped.Add(NodeKey(node));

            VIZCore3DX.NET.Data.BoundBox3D model = vizcore3dx.Model.BoundBox;
            VIZCore3DX.NET.Data.Vector3D target = new VIZCore3DX.NET.Data.Vector3D(model.CenterX, model.CenterY, model.CenterZ);

            foreach (VIZCore3DX.NET.Data.Node node in nodes)
            {
                if (!mapped.Add(NodeKey(node))) continue;

                VIZCore3DX.NET.Data.BoundBox3D box = node.GetBoundBox();
                VIZCore3DX.NET.Data.Vector3D position = new VIZCore3DX.NET.Data.Vector3D(box.CenterX, box.CenterY, box.CenterZ);
                VIZCore3DX.NET.Data.Vector3D direction = target - position;
                if (direction.Length() < MinDirectionLength) continue;

                int id = vizcore3dx.Observer.AddSensor(VIZCore3DX.NET.Data.ObserverSensorType.Cctv, position, direction.GetNormalized(), node.NodeName);
                if (id < 0) continue;

                _nodes[id] = node;
                added.Add(node);
            }
        }

        // 같은 노드인지 비교하는 키 (EntityID, Index)
        private static long NodeKey(VIZCore3DX.NET.Data.Node node)
        {
            return ((long)node.EntityID << 32) | (uint)node.Index;
        }

        // 가져온 CCTV 의 이름과 똑같은 노드를 한 번의 검색으로 찾아 다시 연결합니다.
        private int RemapNodes(List<int> ids)
        {
            Dictionary<int, string> names = new Dictionary<int, string>();
            foreach (int id in ids)
            {
                VIZCore3DX.NET.Data.ObserverItem item = vizcore3dx.Observer.GetItem(id);
                if (item != null && !string.IsNullOrEmpty(item.Name)) names[id] = item.Name;
            }
            if (names.Count == 0) return 0;

            // 이름 → 노드 (같은 이름이 여럿이면 처음 찾은 노드)
            Dictionary<string, VIZCore3DX.NET.Data.Node> found = new Dictionary<string, VIZCore3DX.NET.Data.Node>();
            List<string> keywords = new List<string>(new HashSet<string>(names.Values));
            foreach (VIZCore3DX.NET.Data.Node node in vizcore3dx.Object3D.Find.BulkQuickSearch(keywords, fullMatch: true))
                if (!found.ContainsKey(node.NodeName)) found[node.NodeName] = node;

            int mapped = 0;
            foreach (KeyValuePair<int, string> pair in names)
            {
                VIZCore3DX.NET.Data.Node node;
                if (!found.TryGetValue(pair.Value, out node)) continue;

                _nodes[pair.Key] = node;
                mapped++;
            }
            return mapped;
        }

        // 삭제된 CCTV 의 노드 연결을 빼고 표식과 표를 다시 그립니다. ids 가 null 이면 전부 뺍니다.
        // 한꺼번에 처리하는 중이면 연결만 빼고, 다시 그리기는 그 처리가 끝날 때 한 번 합니다.
        private void DropNodes(List<int> ids)
        {
            bool removed = ids == null && _nodes.Count > 0;
            if (ids == null) _nodes.Clear();
            else foreach (int id in ids) removed |= _nodes.Remove(id);

            if (_batching) return;

            if (removed) RefreshMarkers();
            RefreshList();
        }

        // 등록한 CCTV 노드마다 노드 모양 그대로의 메시 표식을 그립니다. 만들지 못한 노드 수를 돌려줍니다.
        private int RefreshMarkers()
        {
            vizcore3dx.Shape.Delete(MarkerCategory);
            if (!chkMarker.Checked) return 0;

            int failed;
            vizcore3dx.BeginUpdate();
            try
            {
                failed = CreateMarkers(new List<VIZCore3DX.NET.Data.Node>(_nodes.Values));
            }
            finally
            {
                vizcore3dx.EndUpdate();
            }
            return failed;
        }

        // 노드를 묶음 단위로 나눠 묶음마다 표식 하나를 만듭니다. 만들지 못한 노드 수를 돌려줍니다.
        private int CreateMarkers(List<VIZCore3DX.NET.Data.Node> nodes)
        {
            int failed = 0;
            for (int start = 0; start < nodes.Count; start += MarkerBatchSize)
                failed += CreateMarker(nodes.GetRange(start, Math.Min(MarkerBatchSize, nodes.Count - start)));
            return failed;
        }

        // 여러 노드를 표식 하나로 만듭니다. 한 표식에 담을 수 있는 정점 수를 넘으면 절반으로 나눠 다시 만듭니다.
        private int CreateMarker(List<VIZCore3DX.NET.Data.Node> nodes)
        {
            VIZCore3DX.NET.Data.ShapeItem.MeshShape marker = vizcore3dx.Shape.CreateMeshShape(nodes, MarkerColor);
            if (marker == null)
            {
                if (nodes.Count == 1) return 1;

                int half = nodes.Count / 2;
                return CreateMarker(nodes.GetRange(0, half)) + CreateMarker(nodes.GetRange(half, nodes.Count - half));
            }

            // 깊이 검사를 끄면 벽 뒤에 가려진 CCTV 도 보입니다.
            marker.IsDepthTestEnabled = false;
            marker.IsPickingDepthTestEnabled = false;
            marker.Category = MarkerCategory;
            return 0;
        }

        // 등록한 CCTV 의 시야 범위를 체크 상태에 맞춰 보이거나 숨깁니다.
        private void RefreshRanges()
        {
            List<int> ids = new List<int>();
            foreach (VIZCore3DX.NET.Data.ObserverItem item in vizcore3dx.Observer.Items) ids.Add(item.ID);
            if (ids.Count == 0) return;

            if (chkRange.Checked) vizcore3dx.Observer.ShowRange(ids);
            else vizcore3dx.Observer.HideRange(ids);
        }

        // 표에서 고른 행을 뷰어로 보내고, 첫 행의 수직 화각을 입력에 보여 줍니다.
        private void SelectFromGrid()
        {
            List<int> ids = SelectedIds();

            _syncing = true;
            try
            {
                if (ids.Count == 1) vizcore3dx.Observer.SetSelectedOnly(ids[0]);
                else
                {
                    vizcore3dx.Observer.SetSelected(_rowIds, false);
                    vizcore3dx.Observer.SetSelected(ids, true);
                }

                if (ids.Count > 0) LoadFov(ids[0]);
            }
            finally
            {
                _syncing = false;
            }

            ShowDirection();
            if (ids.Count == 1) FocusNode(ids[0]);

            // 시점 중에는 카메라가 CCTV 자리를 지켜야 하므로 옮기지 않습니다.
            if (ids.Count == 1 && vizcore3dx.Observer.ViewID < 0) vizcore3dx.Observer.FitCameraTo(ids[0]);
        }

        // CCTV 에 연결된 노드를 선택하고 모델 트리에서 보이도록 옮깁니다. 좌표로 등록한 CCTV 는 노드가 없어 건너뜁니다.
        private void FocusNode(int id)
        {
            VIZCore3DX.NET.Data.Node node;
            if (!_nodes.TryGetValue(id, out node)) return;

            vizcore3dx.Object3D.Select(VIZCore3DX.NET.Data.Object3dSelectionModes.DESELECT_ALL);
            vizcore3dx.Object3D.Select(node, true, false);
            vizcore3dx.ModelTree.Focus(node);
        }

        // CCTV 의 수직 화각을 입력 범위 안으로 맞춰 보여 줍니다.
        private void LoadFov(int id)
        {
            VIZCore3DX.NET.Data.ObserverItem item = vizcore3dx.Observer.GetItem(id);
            if (item == null) return;

            double vertical = item.VerticalAngleDeg;
            if (double.IsNaN(vertical) || double.IsInfinity(vertical)) return;

            numFov.Value = Clamp(numFov, (decimal)vertical);
        }

        private static decimal Clamp(NumericUpDown control, decimal value)
        {
            return Math.Max(control.Minimum, Math.Min(control.Maximum, value));
        }

        // 좌표처럼 범위를 벗어나거나 숫자가 아닐 수 있는 값은 입력 범위 안으로 맞춥니다.
        private static decimal Clamp(NumericUpDown control, float value)
        {
            if (float.IsNaN(value) || float.IsInfinity(value)) return control.Value;
            if (value <= (float)control.Minimum) return control.Minimum;
            if (value >= (float)control.Maximum) return control.Maximum;
            return Math.Round((decimal)value);
        }

        // 시점 상태에 맞춰 버튼·미니뷰·상태 문구를 바꿉니다.
        private void ApplyViewState(int id)
        {
            bool inView = id >= 0;
            btnEnter.Enabled = !inView;
            btnExit.Enabled = inView;
            ShowDirection();

            if (!inView)
            {
                HideMiniView();
                SetStatus("시점 종료");
                return;
            }

            VIZCore3DX.NET.Data.ObserverItem item = vizcore3dx.Observer.GetItem(id);
            SetStatus(string.Format("CCTV 시점 : {0} — 종료하면 진입 전 화면으로 돌아갑니다", item == null ? id.ToString() : item.Name));

            if (chkMiniView.Checked) ShowMiniView(id);
        }

        // 미니뷰를 화면 안의 컨트롤에 붙여 둡니다. 모델을 열었을 때와 시점에서 나왔을 때 미리 해 둡니다.
        // 붙인 직후에는 미니뷰가 모델 전체에 맞춰지므로, 시점에 들어가는 순간에 붙이면 그 맞춤이 CCTV 구도를 덮어씁니다.
        private void AttachMiniView()
        {
            // [선택 1] 화면 안의 컨트롤(ucMiniView)에 미니뷰를 붙입니다. 이 예제가 쓰는 방식입니다.
            // 홈 탭의 미니뷰 버튼을 누르면 미니뷰가 따로 뜨는 창으로 옮겨 가므로, 시점에서 나올 때마다 다시 붙여 둡니다.
            vizcore3dx.View.MiniView.SetMiniViewContainer(ucMiniView, VIZCore3DX.NET.Data.CameraDirection.Z_PLUS);

            // [선택 2] 미니뷰를 따로 뜨는 창(팝업)으로 띄우려면 위 한 줄 대신 아래 한 줄을 씁니다.
            //          인자는 창 너비, 높이, 처음 보는 방향, 항상 위에 둘지 여부입니다.
            //          팝업은 아래의 입력 막기(ucMiniView.Enabled = false)가 적용되지 않으므로,
            //          팝업에서 주 화면 카메라 표시를 끌면 CCTV 시점 화면이 함께 움직입니다.
            //vizcore3dx.View.MiniView.ShowDialog(400, 400, VIZCore3DX.NET.Data.CameraDirection.Z_PLUS, true);

            // 미니뷰 입력을 막습니다. 미니뷰에 표시되는 주 화면 카메라 표시를 끌면 주 화면 카메라가 함께 움직이는데,
            // CCTV 시점 중에는 화면이 CCTV 자리에서 벗어나면 안 되기 때문입니다.
            ucMiniView.Enabled = false;
        }

        // CCTV 를 바로 뒤에서 바라보는 3인칭 미니뷰를 보여 줍니다. 미니뷰는 안내 문구 뒤에 늘 붙어 있고, 문구를 걷어 내면 보입니다.
        private void ShowMiniView(int id)
        {
            lblMiniViewGuide.Visible = false;
            _miniViewShown = true;

            VIZCore3DX.NET.Data.CameraData camera = BuildThirdPersonCamera(id);
            if (camera != null) vizcore3dx.View.MiniView.SetCameraData(camera);
        }

        // 미니뷰를 안내 문구로 가립니다. 보여 주던 중이었다면 다음 시점을 위해 다시 붙여 둡니다.
        private void HideMiniView()
        {
            bool wasShown = _miniViewShown;
            _miniViewShown = false;

            lblMiniViewGuide.Visible = true;
            lblMiniViewGuide.BringToFront();

            if (wasShown && vizcore3dx.Model.IsOpen()) AttachMiniView();
        }

        // 시점 중 CCTV 방향이 바뀌면 미니뷰도 CCTV 뒤쪽을 따라갑니다.
        private void FollowMiniView()
        {
            int id = vizcore3dx.Observer.ViewID;
            if (id < 0 || !_miniViewShown) return;

            VIZCore3DX.NET.Data.CameraData camera = BuildThirdPersonCamera(id);
            if (camera != null) vizcore3dx.View.MiniView.SetCameraData(camera);
        }

        // CCTV 바로 뒤에서 CCTV 가 보는 방향으로 바라보는 카메라를 만듭니다.
        private VIZCore3DX.NET.Data.CameraData BuildThirdPersonCamera(int id)
        {
            VIZCore3DX.NET.Data.CameraData camera = vizcore3dx.View.GetCameraData();
            if (camera == null) return null;

            VIZCore3DX.NET.Data.ObserverItem item = vizcore3dx.Observer.GetItem(id);
            if (item == null || item.Position == null || item.Direction == null) return null;

            float size = ThirdPersonFallbackSize;
            VIZCore3DX.NET.Data.Node node;
            if (_nodes.TryGetValue(id, out node)) size = node.GetBoundBox().Distance;

            // CCTV 가 보는 방향의 반대쪽으로 조금만 물러나 같은 방향을 봅니다.
            // 멀리 물러나면 CCTV 가 달린 벽이나 외판 바깥으로 나가 CCTV 가 가려집니다.
            float back = size * ThirdPersonBackScale;
            VIZCore3DX.NET.Data.Vector3D position = item.Position;
            VIZCore3DX.NET.Data.Vector3D look = item.Direction;
            VIZCore3DX.NET.Data.Vector3D eye = position - look * back;

            camera.EyePosition = new VIZCore3DX.NET.Data.Vertex3D(eye.X, eye.Y, eye.Z);
            camera.CameraDirection = new VIZCore3DX.NET.Data.Vertex3D(look.X, look.Y, look.Z);
            // 위 방향은 시선과 직교하도록 자동 보정되므로 대략 (0, 0, 1) 이면 됩니다.
            camera.UpDirection = new VIZCore3DX.NET.Data.Vertex3D(0, 0, 1);
            camera.PivotPosition = new VIZCore3DX.NET.Data.Vertex3D(position.X, position.Y, position.Z);
            // 직교 투영 미니뷰의 확대 값 — 클수록 넓게 보입니다.
            camera.Zoom = size * ThirdPersonZoomScale;
            return camera;
        }

        private List<int> SelectedIds()
        {
            List<int> ids = new List<int>();
            for (int i = 0; i < _rowIds.Count; i++)
                if (dgvCctv.Rows[i].Selected) ids.Add(_rowIds[i]);
            return ids;
        }

        // 뷰어의 옵저버 목록을 표에 다시 채우고, 뷰어의 선택 상태를 표에 맞춥니다.
        private void RefreshList()
        {
            _syncing = true;
            try
            {
                dgvCctv.Rows.Clear();
                _rowIds.Clear();

                List<DataGridViewRow> rows = new List<DataGridViewRow>();
                foreach (VIZCore3DX.NET.Data.ObserverItem item in vizcore3dx.Observer.Items)
                {
                    DataGridViewRow row = new DataGridViewRow();
                    row.CreateCells(dgvCctv, item.ID, item.Name, _nodes.ContainsKey(item.ID) ? "연결됨" : "없음");
                    rows.Add(row);
                    _rowIds.Add(item.ID);
                }
                dgvCctv.Rows.AddRange(rows.ToArray());
            }
            finally
            {
                _syncing = false;
            }

            SyncSelectionFromViewer();
        }

        private void SyncSelectionFromViewer()
        {
            if (_syncing) return;

            HashSet<int> selected = new HashSet<int>(vizcore3dx.Observer.GetSelected());

            _syncing = true;
            try
            {
                dgvCctv.ClearSelection();
                for (int i = 0; i < _rowIds.Count; i++)
                    if (selected.Contains(_rowIds[i])) dgvCctv.Rows[i].Selected = true;
            }
            finally
            {
                _syncing = false;
            }
        }

        // 지정한 탭만 남기고 나머지 툴바(=리본 탭)와 모델 트리 패널의 같은 탭을 숨깁니다. 홈 탭·모델 트리는 항상 표시합니다.
        private void ShowRibbonTabs(params VIZCore3DX.NET.Data.ToolbarKind[] keep)
        {
            foreach (VIZCore3DX.NET.Data.ToolbarKind kind in Enum.GetValues(typeof(VIZCore3DX.NET.Data.ToolbarKind)))
                vizcore3dx.Toolbar.SetVisible(kind, kind == VIZCore3DX.NET.Data.ToolbarKind.Main || Array.IndexOf(keep, kind) >= 0);

            // 남길 탭은 먼저 켜고(설정 파일로 꺼져 있을 수 있음), 그 다음 모델 트리를 뺀 나머지를 끕니다. 내장 탭 이름은 "tabPage" + 툴바 종류입니다.
            foreach (VIZCore3DX.NET.Data.ToolbarKind kind in keep)
                vizcore3dx.Panel.SetTabVisible(VIZCore3DX.NET.Data.PanelKind.ModelTree, "tabPage" + kind, true);

            foreach (string name in vizcore3dx.Panel.GetTabNames(VIZCore3DX.NET.Data.PanelKind.ModelTree))
            {
                if (name == "tabPageSceneTree") continue;
                bool show = Array.Exists(keep, kind => name == "tabPage" + kind);
                vizcore3dx.Panel.SetTabVisible(VIZCore3DX.NET.Data.PanelKind.ModelTree, name, show);
            }
        }

        // 속성 패널은 노드 특성·노드 속성만 기본으로 남기고, 예제가 다루는 탭만 켭니다.
        private void ShowAttributeTabs(bool attributeTree = false, bool nodeGroup = false, bool projection = false, bool pmi = false)
        {
            vizcore3dx.TabAttributeTreeEnabled = attributeTree;
            vizcore3dx.TabNodeGroupEnabled = nodeGroup;
            vizcore3dx.TabProjectionEnabled = projection;
            vizcore3dx.TabPmiEnabled = pmi;
            vizcore3dx.TabEnvironmentEnabled = false;
            vizcore3dx.TabGenericDataEnabled = false;
            vizcore3dx.AttributePanelVisible = attributeTree || nodeGroup || projection || pmi;
        }
        #endregion
    }
}
