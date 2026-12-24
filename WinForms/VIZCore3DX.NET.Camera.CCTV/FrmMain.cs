using System;
using System.Collections.Generic;
using System.Windows.Forms;
using VIZCore3DX.NET.Data;
using VIZCore3DX.NET.Event;

namespace VIZCore3DX.NET.Camera.CCTV
{
    public partial class FrmMain : Form
    {
        private const float RotateDegree = 0.6f;

        // VIZCore3DX.NET 선언
        private VIZCore3DX.NET.VIZCore3DXControl vizcore3dx;

        // Timer
        private System.Windows.Forms.Timer loopTimer;

        // 회전 축 (0 : Right(상하), 1 : Up(좌우)) 과 각도
        private int rotateAxis;
        private float rotateAngle;

        // 숨김 기준면을 CCTV 쪽으로 당기는 여유값, 좌표만 있는 CCTV 를 상자로 볼 때의 한 변 길이
        private const float HideFaceMargin = 0f;
        private const float PointBoxSize = 100f;

        // 목록 항목 → CCTV 노드 (좌표로 추가한 항목은 들어 있지 않음)
        private Dictionary<ListViewItem, Node> cctvNodes = new Dictionary<ListViewItem, Node>();

        // 현재 CCTV : 노드, 경계 상자, 숨김 기준 축 (0 : X, 1 : Y, 2 : Z) 과 그 축에서 시선의 부호
        private Node cctvNode;
        private BoundBox3D cctvBox;
        private int hideAxis;
        private float hideSign;

        // 이 예제가 숨긴 노드 (복원할 때 이 노드만 다시 표시)
        private List<Node> hiddenNodes = new List<Node>();
        private List<Node> crossingNodes = new List<Node>();

        public FrmMain()
        {
            InitializeComponent();

            // Initialize VIZCore3DX.NET
            VIZCore3DX.NET.ModuleInitializer.Run();

            // Construction
            vizcore3dx = new VIZCore3DX.NET.VIZCore3DXControl();
            vizcore3dx.Dock = DockStyle.Fill;
            splitContainer1.Panel2.Controls.Add(vizcore3dx);

            //License
            vizcore3dx.OnInitializedVIZCore3DX += VIZCore3DX_OnInitializedVIZCore3DX;

            // Sample Position
            AddCctvItem("CCTV #1", new Vertex3D(18200, 4095, 17354));
            AddCctvItem("CCTV #2", new Vertex3D(18300, -7741, 12679));
            AddCctvItem("CCTV #3", new Vertex3D(18415, -5890, 17340));

            // Timer
            loopTimer = new System.Windows.Forms.Timer();
            loopTimer.Tick += LoopTimer_Tick;
        }

        private void AddCctvItem(string name, Vertex3D position)
        {
            ListViewItem item = new ListViewItem(new string[] { name, position.X.ToString(), position.Y.ToString(), position.Z.ToString() });
            item.Tag = position;
            lvList.Items.Add(item);
        }

        private void VIZCore3DX_OnInitializedVIZCore3DX(object sender, EventArgs e)
        {
            // ================================================================
            // Example
            // ================================================================
            // 라이선스 파일을 통한 인증
            //vizcore3dx.License.LicenseFile("C:\\Temp\\VIZCore3DX.NET.lic");

            // 라이선스 서버를 통한 인증
            VIZCore3DX.NET.Data.LicenseResults result = vizcore3dx.License.LicenseServer("127.0.0.1", 8901);

            // ================================================================
            // License
            // ================================================================
            // VIZCore3DX.NET.Data.LicenseResults result = vizcore3dx.License.LicenseFile("C:\\License\\VIZCore3DX.NET.lic");
            if (result != VIZCore3DX.NET.Data.LicenseResults.SUCCESS)
            {
                MessageBox.Show(string.Format("LICENSE CODE : {0}", result.ToString()), "VIZCore3DX.NET", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 모델 로드
            InitializeVIZCore3DX();
            InitializeVIZCore3DXEvent();
        }

        private void InitializeVIZCore3DX()
        {
            // ================================================================
            // 모델 열기 시, 3D 화면 Rendering 차단
            // ================================================================
            vizcore3dx.BeginUpdate();

            try
            {
                // ================================================================
                // 설정 - 툴바
                // ================================================================

                // 리본 UI 를 기본으로 켜고, 이 예제가 다루는 리본·패널 탭만 남깁니다.
                vizcore3dx.RibbonMode = true;
                ShowRibbonTabs();
                ShowAttributeTabs();

            }
            finally
            {
                // ================================================================
                // 모델 열기 시, 3D 화면 Rendering 재시작
                // ================================================================
                vizcore3dx.EndUpdate();
            }
        }

        private void InitializeVIZCore3DXEvent()
        {
            // 마우스로 개체 클릭했을 때
            vizcore3dx.Object3D.OnNodeClick -= Object3D_OnNodeClick;
            vizcore3dx.Object3D.OnNodeClick += Object3D_OnNodeClick;

            // 모델 열었을 때
            vizcore3dx.Model.OnModelOpenedEvent -= Model_OnModelOpenedEvent;
            vizcore3dx.Model.OnModelOpenedEvent += Model_OnModelOpenedEvent;
        }

        private void Model_OnModelOpenedEvent(object sender, EventManager.ModelOpendEventArgs e)
        {
            // 슬라이더 초기값(60)을 카메라 FOV에 반영
            tbFOV_ValueChanged(tbFOV, EventArgs.Empty);

            // 이전 모델의 CCTV 노드와 숨김 기록은 버림
            ResetCctvNodes();
        }

        private void Object3D_OnNodeClick(object sender, EventManager.NodeMouseEventArgs e)
        {
            // 클릭된 노드가 없는 경우 예외 처리
            if (e.Node == null) return;

            UpdateCameraDirection();
        }

        private void ckSilhouetteEdge_CheckedChanged(object sender, EventArgs e)
        {
            vizcore3dx.View.SilhouetteEdge = ckSilhouetteEdge.Checked;
        }

        private void ckRealtimeShadow_CheckedChanged(object sender, EventArgs e)
        {
            vizcore3dx.View.RealtimeShadow = ckRealtimeShadow.Checked;
        }

        private void ckShadingEffect_CheckedChanged(object sender, EventArgs e)
        {
            vizcore3dx.View.ShadingEffect = ckShadingEffect.Checked;
        }

        private void ckEnvironmentLight_CheckedChanged(object sender, EventArgs e)
        {
            vizcore3dx.View.EnvironmentLight = ckEnvironmentLight.Checked;
        }

        private void LoopTimer_Tick(object sender, EventArgs e)
        {
            if (vizcore3dx == null) return;
            if (vizcore3dx.Model.IsOpen() == false) return;

            RotateCamera();
            UpdateCameraDirection();
        }

        private void RotateCamera()
        {
            // 카메라 로컬축 (0 : Right, 1 : Up, 2 : 시선 방향)
            List<Vector3D> axis = vizcore3dx.View.GetCameraAxis();
            if (axis == null) return;

            // 카메라 위치 기준 회전
            vizcore3dx.View.RotateCamera(axis[rotateAxis], rotateAngle, TimeSpan.Zero);
        }

        private void lvList_MouseDoubleClick(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen() == false) return;
            if (lvList.SelectedItems.Count == 0) return;

            ListViewItem item = lvList.SelectedItems[0];
            Vertex3D cameraPosition = item.Tag as Vertex3D;

            // 모델 중심을 바라볼 대상으로 사용
            Vertex3D targetPosition = vizcore3dx.View.GetCameraData().ModelCenter;
            MoveCamera(cameraPosition, targetPosition);

            // 이동한 CCTV 를 숨김 기준으로 삼고, 옵션이 켜져 있으면 CCTV 뒤쪽을 숨김 (되돌리기와 숨기기를 한 번에 화면에 반영)
            vizcore3dx.BeginUpdate();

            try
            {
                SetCurrentCctv(item, cameraPosition, targetPosition);
                if (ckHideBehind.Checked == true) HideBehindCctv();
            }
            finally
            {
                vizcore3dx.EndUpdate();
            }
        }

        private void MoveCamera(Vertex3D cameraPosition, Vertex3D targetPosition)
        {
            // 카메라 이동 시 시점이 임의로 틀어지는 문제를 방지하기 위해 Perspective로 고정
            vizcore3dx.View.Projection = Projections.Perspective;

            // CCTV 위치 → 대상 방향
            Vector3D dir = (targetPosition.ToVector3D() - cameraPosition.ToVector3D()).GetNormalized();
            if (dir.IsZero() == true) return;

            // 화면이 기울지 않도록 월드 Z(수직으로 볼 때는 Y)를 기준으로 Up 계산
            Vector3D worldUp = Math.Abs(dir.Z) > 0.95f ? new Vector3D(0, 1, 0) : new Vector3D(0, 0, 1);
            Vector3D up = dir.Cross(worldUp).Cross(dir).GetNormalized();

            vizcore3dx.View.SetPerspectiveCamera(cameraPosition.ToVector3D(), dir, up);
            vizcore3dx.View.SetPivotPosition(targetPosition);

            // 카메라 이동 후 UI 값도 현재 상태와 맞춤
            UpdateCameraDirection();
        }

        private void EnableLoop(int axis, float angle)
        {
            rotateAxis = axis;
            rotateAngle = angle;
            loopTimer.Start();
        }

        private void DisableLoop()
        {
            loopTimer.Stop();
        }

        private void btnUp_MouseDown(object sender, MouseEventArgs e)
        {
            EnableLoop(0, RotateDegree);
        }

        private void btnUp_MouseUp(object sender, MouseEventArgs e)
        {
            DisableLoop();
        }

        private void btnLeft_MouseDown(object sender, MouseEventArgs e)
        {
            EnableLoop(1, RotateDegree);
        }

        private void btnLeft_MouseUp(object sender, MouseEventArgs e)
        {
            DisableLoop();
        }

        private void btnRight_MouseDown(object sender, MouseEventArgs e)
        {
            EnableLoop(1, -RotateDegree);
        }

        private void btnRight_MouseUp(object sender, MouseEventArgs e)
        {
            DisableLoop();
        }

        private void btnDown_MouseDown(object sender, MouseEventArgs e)
        {
            EnableLoop(0, -RotateDegree);
        }

        private void btnDown_MouseUp(object sender, MouseEventArgs e)
        {
            DisableLoop();
        }

        private void tbFOV_ValueChanged(object sender, EventArgs e)
        {
            numFOV.Value = tbFOV.Value;

            if (vizcore3dx.Model.IsOpen() == false) return;

            vizcore3dx.View.Projection = Projections.Perspective;
            vizcore3dx.View.SetFov(tbFOV.Value, false, TimeSpan.Zero);
        }

        private void numFOV_ValueChanged(object sender, EventArgs e)
        {
            // 입력값을 슬라이더에 반영 (FOV 적용은 tbFOV_ValueChanged 에서)
            tbFOV.Value = (int)numFOV.Value;
        }

        private void UpdateCameraDirection()
        {
            if (vizcore3dx == null) return;
            if (vizcore3dx.Model.IsOpen() == false) return;
            if (IsHandleCreated == false) return;

            // 렌더/카메라 반영 후 읽도록 UI 큐 뒤로 밀기
            BeginInvoke((MethodInvoker)UpdateCameraDirectionText);
        }

        private void UpdateCameraDirectionText()
        {
            CameraData camera = vizcore3dx.View.GetCameraData();

            if (camera == null || camera.CameraDirection == null) return;

            txtDirX.Text = camera.CameraDirection.X.ToString("F4");
            txtDirY.Text = camera.CameraDirection.Y.ToString("F4");
            txtDirZ.Text = camera.CameraDirection.Z.ToString("F4");
        }

        // 이름으로 CCTV 노드를 찾아 목록에 등록 (카메라 위치는 노드 경계 상자의 중심)
        private void btnRegister_Click(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen() == false) return;
            if (string.IsNullOrWhiteSpace(txtKeyword.Text) == true) return;

            List<Node> nodes = TopmostOnly(vizcore3dx.Object3D.Find.QuickSearch(txtKeyword.Text, false));

            HashSet<long> registered = new HashSet<long>();
            foreach (Node node in cctvNodes.Values) registered.Add(NodeKey(node));

            int count = 0;
            foreach (Node node in nodes)
            {
                // 이미 등록한 노드는 건너뜀
                if (registered.Add(NodeKey(node)) == false) continue;

                BoundBox3D box = node.GetBoundBox();
                AddCctvItem(node.NodeName, new Vertex3D(box.CenterX, box.CenterY, box.CenterZ));
                cctvNodes[lvList.Items[lvList.Items.Count - 1]] = node;
                count++;
            }

            lblHide.Text = string.Format("CCTV 노드 {0}개 등록", count);
        }

        // 켜면 지금 CCTV 의 뒤쪽을 숨기고, 끄면 숨긴 노드를 되돌림 (켜 두면 CCTV 로 이동할 때마다 적용)
        private void ckHideBehind_CheckedChanged(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen() == false) return;

            vizcore3dx.BeginUpdate();

            try
            {
                RestoreHidden();
                if (ckHideBehind.Checked == true) HideBehindCctv();
            }
            finally
            {
                vizcore3dx.EndUpdate();
            }
        }

        // 기준면에 걸친 부재만 숨기거나 되돌림 (이미 숨긴 뒤쪽 부재는 건드리지 않아 빠름)
        private void ckHideCrossing_CheckedChanged(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen() == false) return;
            if (ckHideBehind.Checked == false || cctvBox == null) return;

            vizcore3dx.BeginUpdate();

            try
            {
                if (ckHideCrossing.Checked == true) HideInBox(GetBehindBox(), BoundBoxSearchOption.IncludingPartOnly, crossingNodes);
                else ShowCrossing();
            }
            finally
            {
                vizcore3dx.EndUpdate();
            }
        }

        // CCTV 노드 자신을 보이거나 숨김
        private void ckShowCctv_CheckedChanged(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen() == false) return;

            ApplyCctvVisible();
        }

        // 지금 카메라 위치와 CCTV 사이에 있는 부재를 숨김 (CCTV 뒤로 물러난 뒤 누름)
        private void btnHideBetween_Click(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen() == false) return;
            if (cctvBox == null) { lblHide.Text = "목록에서 CCTV 를 먼저 더블클릭하세요."; return; }

            Vector3D eye = vizcore3dx.View.GetCameraEyePosition();
            if (eye == null) return;

            // 카메라가 기준면보다 뒤에 있을 때만 숨길 영역이 생김
            float[] position = { eye.X, eye.Y, eye.Z };
            float face = GetBackFace();
            bool behind = hideSign > 0 ? position[hideAxis] < face : position[hideAxis] > face;
            if (behind == false) { lblHide.Text = "카메라가 CCTV 뒤쪽에 있을 때 사용합니다."; return; }

            // 카메라 위치와 CCTV 를 감싸는 상자를 만들고, 기준 축에서는 기준면까지만 사용
            float[] min = { cctvBox.MinX, cctvBox.MinY, cctvBox.MinZ };
            float[] max = { cctvBox.MaxX, cctvBox.MaxY, cctvBox.MaxZ };
            for (int i = 0; i < 3; i++)
            {
                min[i] = Math.Min(min[i], position[i]);
                max[i] = Math.Max(max[i], position[i]);
            }
            if (hideSign > 0) max[hideAxis] = face; else min[hideAxis] = face;

            // 가는 상자라 벽 같은 큰 부재는 걸침으로만 잡힘
            vizcore3dx.BeginUpdate();

            try
            {
                HideInBox(new BoundBox3D(min[0], min[1], min[2], max[0], max[1], max[2]), BoundBoxSearchOption.IncludingPart, hiddenNodes);
            }
            finally
            {
                vizcore3dx.EndUpdate();
            }
        }

        // 이 예제가 숨긴 노드만 다시 표시
        private void btnRestore_Click(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen() == false) return;

            vizcore3dx.BeginUpdate();

            try
            {
                RestoreHidden();
            }
            finally
            {
                vizcore3dx.EndUpdate();
            }
        }

        // 이동한 CCTV 를 숨김 기준으로 지정 (이전 CCTV 에서 숨긴 것은 되돌림)
        private void SetCurrentCctv(ListViewItem item, Vertex3D position, Vertex3D target)
        {
            RestoreHidden();
            if (cctvNode != null) vizcore3dx.Object3D.Show(cctvNode, true);

            // 노드가 있으면 노드의 경계 상자, 좌표만 있으면 좌표를 중심으로 한 작은 상자
            cctvNodes.TryGetValue(item, out cctvNode);
            cctvBox = cctvNode != null ? cctvNode.GetBoundBox() : new BoundBox3D(position, PointBoxSize, PointBoxSize, PointBoxSize);

            // 시선 방향에서 성분이 가장 큰 축을 기준 축으로 사용 (경계 상자의 면은 축에 평행)
            Vector3D dir = target.ToVector3D() - position.ToVector3D();
            float[] axis = { dir.X, dir.Y, dir.Z };
            hideAxis = 0;
            for (int i = 1; i < 3; i++)
            {
                if (Math.Abs(axis[i]) > Math.Abs(axis[hideAxis])) hideAxis = i;
            }
            hideSign = axis[hideAxis] >= 0 ? 1f : -1f;

            ApplyCctvVisible();

            // 물러나서 볼 때 CCTV 를 알아보기 쉽게 선택 상태로 표시
            if (cctvNode == null) return;

            vizcore3dx.Object3D.Select(Object3dSelectionModes.DESELECT_ALL);
            vizcore3dx.Object3D.Select(cctvNode, true, false);

            // 물러난 뒤 마우스로 돌리면 CCTV 를 중심으로 돌도록 회전 중심(피봇)을 CCTV 노드로 옮김 (카메라 위치 · 방향 · Up 은 그대로)
            vizcore3dx.View.SetPivotPosition(new Vertex3D(cctvBox.CenterX, cctvBox.CenterY, cctvBox.CenterZ));
        }

        // 기준면 : CCTV 경계 상자에서 시선 방향으로 처음 만나는 면 (CCTV 의 뒤쪽 면)
        private float GetBackFace()
        {
            float[] min = { cctvBox.MinX, cctvBox.MinY, cctvBox.MinZ };
            float[] max = { cctvBox.MaxX, cctvBox.MaxY, cctvBox.MaxZ };

            return hideSign > 0 ? min[hideAxis] + HideFaceMargin : max[hideAxis] - HideFaceMargin;
        }

        // 모델 기준 : 기준면에서 모델 경계 끝까지를 숨김 (호출하는 쪽에서 BeginUpdate / EndUpdate 로 묶음)
        private void HideBehindCctv()
        {
            if (cctvBox == null) return;

            // 상자에 완전히 들어온 부재를 숨기고, 옵션이 켜져 있으면 기준면에 걸친 부재도 따로 숨김 (끄면 CCTV 가 붙은 큰 벽이 남음)
            BoundBox3D box = GetBehindBox();
            HideInBox(box, BoundBoxSearchOption.FullyContained, hiddenNodes);
            if (ckHideCrossing.Checked == true) HideInBox(box, BoundBoxSearchOption.IncludingPartOnly, crossingNodes);
        }

        // 기준면에서 모델 경계 끝까지의 상자
        private BoundBox3D GetBehindBox()
        {
            BoundBox3D model = vizcore3dx.Model.BoundBox;
            float[] min = { model.MinX - 1, model.MinY - 1, model.MinZ - 1 };
            float[] max = { model.MaxX + 1, model.MaxY + 1, model.MaxZ + 1 };
            if (hideSign > 0) max[hideAxis] = GetBackFace(); else min[hideAxis] = GetBackFace();

            return new BoundBox3D(min[0], min[1], min[2], max[0], max[1], max[2]);
        }

        // 상자 영역의 보이는 파트를 찾아 숨기고, 복원할 수 있게 기록
        private void HideInBox(BoundBox3D box, BoundBoxSearchOption option, List<Node> record)
        {
            List<Node> nodes = vizcore3dx.Object3D.FromZone(box, option, true, true);
            if (nodes.Count > 0)
            {
                vizcore3dx.Object3D.Show(nodes, false);
                record.AddRange(nodes);
            }

            // CCTV 노드가 함께 숨겨졌더라도 체크박스 상태대로 되돌림
            ApplyCctvVisible();

            lblHide.Text = string.Format("숨긴 노드 : {0}개", hiddenNodes.Count + crossingNodes.Count);
        }

        // 기준면에 걸쳐서 숨긴 부재만 다시 표시
        private void ShowCrossing()
        {
            if (crossingNodes.Count == 0) return;

            vizcore3dx.Object3D.Show(crossingNodes, true);
            crossingNodes.Clear();
            ApplyCctvVisible();

            lblHide.Text = string.Format("숨긴 노드 : {0}개", hiddenNodes.Count);
        }

        // 이 예제가 숨긴 노드를 모두 다시 표시
        private void RestoreHidden()
        {
            ShowCrossing();
            if (hiddenNodes.Count == 0) return;

            vizcore3dx.Object3D.Show(hiddenNodes, true);
            hiddenNodes.Clear();
            ApplyCctvVisible();

            lblHide.Text = "숨긴 노드를 되돌렸습니다.";
        }

        private void ApplyCctvVisible()
        {
            if (cctvNode == null) return;

            vizcore3dx.Object3D.Show(cctvNode, ckShowCctv.Checked);
        }

        private void ResetCctvNodes()
        {
            foreach (ListViewItem item in cctvNodes.Keys) lvList.Items.Remove(item);

            cctvNodes.Clear();
            hiddenNodes.Clear();
            crossingNodes.Clear();
            cctvNode = null;
            cctvBox = null;
        }

        // 찾은 노드 가운데 가장 위 노드만 남김 (CCTV 어셈블리와 하위 부품이 같은 이름으로 함께 찾아지는 경우)
        private static List<Node> TopmostOnly(List<Node> nodes)
        {
            HashSet<long> found = new HashSet<long>();
            foreach (Node node in nodes) found.Add(NodeKey(node));

            List<Node> result = new List<Node>();
            foreach (Node node in nodes)
            {
                if (HasAncestorIn(node, found) == false) result.Add(node);
            }

            return result;
        }

        // 상위 노드를 따라 올라가며 찾은 노드에 들어 있는지 확인 (최상위 노드는 상위가 자기 자신으로 나오므로 거기서 멈춤)
        private static bool HasAncestorIn(Node node, HashSet<long> found)
        {
            long key = NodeKey(node);
            for (Node parent = node.GetParent(); parent != null; parent = parent.GetParent())
            {
                long parentKey = NodeKey(parent);
                if (parentKey == key) break;
                if (found.Contains(parentKey) == true) return true;
                key = parentKey;
            }

            return false;
        }

        // 같은 노드인지 비교하는 키 (EntityID, Index)
        private static long NodeKey(Node node)
        {
            return ((long)node.EntityID << 32) | (uint)node.Index;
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
    }
}