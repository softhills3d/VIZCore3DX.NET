using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace VIZCore3DX.NET.AvatarPath
{
    // 아바타가 지나갈 경유점을 모아 경로로 저장하고, 그 경로를 따라 걷게 하는 예제입니다.
    // 경로(경유점 목록·파일)와 재생은 이 예제의 코드가 맡고, 뷰어에는 아바타를 옮기는 호출만 보냅니다.
    //   - 경유점 : 아바타의 현재 위치(Avatar.Find → Position)를 목록에 담습니다.
    //   - 재생   : PathPlayer.cs 가 타이머마다 짧은 Avatar.MoveTo 를 이어 붙입니다. 일시정지는 다음 걸음을 주지 않는 것입니다.
    //   - 충돌 반영 : Avatar.TraceWalkAsync 로 벽·턱을 따라 걷는 자리를 미리 구해 그 자리들을 재생합니다.
    public partial class FrmMain : Form
    {
        // VIZCore3DX.NET 선언
        private VIZCore3DX.NET.VIZCore3DXControl vizcore3dx;

        // 이 예제가 쓰는 아바타 프리셋 이름
        private const string PresetName = "Path Walker";

        // 경유점 목록 (lstWaypoints 와 같은 순서)
        private List<VIZCore3DX.NET.Data.Vector3D> _waypoints = new List<VIZCore3DX.NET.Data.Vector3D>();

        // 경로 재생기
        private PathPlayer _player;

        // 화면에 그린 경로 선 (0 이면 없음) 과 그 선의 점들
        private uint _pathLine;
        private List<VIZCore3DX.NET.Data.Vector3D> _shownPath = new List<VIZCore3DX.NET.Data.Vector3D>();

        public FrmMain()
        {
            InitializeComponent();

            // Initialize VIZCore3DX.NET
            VIZCore3DX.NET.ModuleInitializer.Run();

            // Construction
            vizcore3dx = new VIZCore3DX.NET.VIZCore3DXControl();
            vizcore3dx.Dock = DockStyle.Fill;
            splitContainer1.Panel2.Controls.Add(vizcore3dx);

            _player = new PathPlayer(vizcore3dx);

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
        }

        private void InitializeVIZCore3DX()
        {
            // 리본 UI 를 기본으로 켜고, 이 예제가 다루는 리본·패널 탭만 남깁니다.
            vizcore3dx.RibbonMode = true;
            ShowRibbonTabs(VIZCore3DX.NET.Data.ToolbarKind.Avatar);
            ShowAttributeTabs();

            SetStatus("모델을 열어 주세요.");
        }

        // 재생 타이머는 창을 닫기 전에 멈춥니다.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            tmrPlay.Stop();
            base.OnFormClosing(e);
        }

        #region 1. 모델
        // 아바타가 걸어 다닐 모델을 엽니다. 이전 모델의 경로는 비웁니다.
        private void btnOpenModel_Click(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.OpenFileDialog() == false) return;

            _pathLine = 0;
            _waypoints.Clear();
            RefreshPath();
            SetStatus("모델을 열었습니다. 아바타를 놓아 주세요.");
        }
        #endregion

        #region 2. 아바타
        // 화면 클릭으로 아바타를 놓습니다. 첫 클릭이 위치, 두 번째 클릭이 바라볼 방향입니다.
        private void btnPlace_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (!EnsurePreset())
            {
                SetStatus("아바타 프리셋을 만들지 못했습니다.");
                return;
            }

            vizcore3dx.Avatar.BeginPlacePicking(PresetName);
            SetStatus("바닥을 클릭해 아바타를 놓으세요. 두 번째 클릭은 바라볼 방향입니다(Esc 로 건너뜀).");
        }

        // 아바타 모드를 켜고 끕니다. 아바타 모드에서는 키보드로 걸어 경유점 자리까지 갑니다.
        private void btnAvatarMode_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            VIZCore3DX.NET.Data.AvatarItem avatar = CurrentAvatar();
            if (avatar == null) return;

            // 걷는 중이면 멈추고 조종을 넘깁니다.
            PausePlay();

            if (vizcore3dx.Avatar.ToggleAvatarMode(avatar.ID))
                SetStatus("아바타 모드입니다. 걸어간 뒤 [현재 위치 추가]를 누르세요.");
            else
                SetStatus("아바타 모드가 아닙니다.");
        }
        #endregion

        #region 3. 경로
        // 아바타가 지금 서 있는 자리를 경유점으로 추가합니다.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            VIZCore3DX.NET.Data.AvatarItem avatar = CurrentAvatar();
            if (avatar == null) return;

            _waypoints.Add(new VIZCore3DX.NET.Data.Vector3D(avatar.Position));
            RefreshPath();
            SetStatus(string.Format("경유점 {0} 을 추가했습니다.", _waypoints.Count));
        }

        // 목록에서 고른 경유점을 지웁니다.
        private void btnRemove_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            int index = lstWaypoints.SelectedIndex;
            if (index < 0)
            {
                SetStatus("지울 경유점을 목록에서 고르세요.");
                return;
            }

            _waypoints.RemoveAt(index);
            RefreshPath();
            SetStatus("경유점을 지웠습니다.");
        }

        // 경유점을 모두 지웁니다.
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            _waypoints.Clear();
            RefreshPath();
            SetStatus("경유점을 모두 지웠습니다.");
        }

        // 경로 선을 켜고 끕니다.
        private void chkShowPath_CheckedChanged(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            ShowPath(_shownPath);
        }

        // 경유점을 파일(JSON)로 저장합니다. 파일 형식은 이 예제가 정한 것입니다.
        private void btnSavePath_Click(object sender, EventArgs e)
        {
            if (_waypoints.Count == 0)
            {
                SetStatus("저장할 경유점이 없습니다.");
                return;
            }
            if (dlgSavePath.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                System.IO.File.WriteAllText(dlgSavePath.FileName, ToJson(_waypoints), System.Text.Encoding.UTF8);
                SetStatus(string.Format("경유점 {0} 개를 저장했습니다.", _waypoints.Count));
            }
            catch (Exception ex)
            {
                SetStatus("저장하지 못했습니다 : " + ex.Message);
            }
        }

        // 저장해 둔 경유점 파일을 열어 지금 경로를 바꿉니다.
        private void btnOpenPath_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (dlgOpenPath.ShowDialog(this) != DialogResult.OK) return;

            List<VIZCore3DX.NET.Data.Vector3D> loaded;
            try
            {
                loaded = FromJson(System.IO.File.ReadAllText(dlgOpenPath.FileName));
            }
            catch (Exception ex)
            {
                SetStatus("열지 못했습니다 : " + ex.Message);
                return;
            }
            if (loaded.Count == 0)
            {
                SetStatus("파일에서 경유점을 찾지 못했습니다.");
                return;
            }

            _waypoints = loaded;
            RefreshPath();
            SetStatus(string.Format("경유점 {0} 개를 열었습니다.", _waypoints.Count));
        }
        #endregion

        #region 4. 재생
        // 경로를 따라 걷습니다. 일시정지 상태면 멈춘 자리에서 이어서 걷습니다.
        private async void btnPlay_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (_player.IsPlaying) return;

            if (_player.IsPaused)
            {
                ResumePlay();
                return;
            }

            VIZCore3DX.NET.Data.AvatarItem avatar = CurrentAvatar();
            if (avatar == null) return;
            if (_waypoints.Count < 2)
            {
                SetStatus("경유점을 두 개 이상 추가하세요.");
                return;
            }

            await StartPlay(avatar.ID);
        }

        // 걷기를 멈춥니다. [재생]을 누르면 이어서 걷습니다.
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (!_player.IsPlaying) return;

            PausePlay();
            SetStatus("일시정지했습니다. [재생]을 누르면 이어서 걷습니다.");
        }

        // 재생을 끝내고 아바타를 첫 경유점에 세웁니다.
        private void btnRewind_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            VIZCore3DX.NET.Data.AvatarItem avatar = CurrentAvatar();
            if (avatar == null) return;
            if (_waypoints.Count == 0)
            {
                SetStatus("경유점이 없습니다.");
                return;
            }

            tmrPlay.Stop();
            _player.Stop();

            // 두 번째 경유점이 있으면 그쪽을 보게 세웁니다.
            double heading = avatar.HeadingDegrees;
            if (_waypoints.Count > 1)
                heading = PathPlayer.Heading(_waypoints[1].X - _waypoints[0].X, _waypoints[1].Y - _waypoints[0].Y);
            vizcore3dx.Avatar.SetPosition(avatar.ID, _waypoints[0], heading);

            // 걷던 중이었다면 걷는 동작이 남으므로 기본 동작으로 돌립니다.
            vizcore3dx.Avatar.StopBehavior(avatar.ID);
            SetStatus("첫 경유점으로 돌아갔습니다.");
        }

        // 타이머(0.12초)마다 재생기에 한 걸음을 시킵니다. 속도는 재생 중에 바꿔도 반영됩니다.
        private void tmrPlay_Tick(object sender, EventArgs e)
        {
            if (!vizcore3dx.Model.IsOpen())
            {
                tmrPlay.Stop();
                _player.Stop();
                return;
            }

            _player.Speed = (double)numSpeed.Value * 1000;
            bool arrived = _player.Tick();
            if (_player.IsPlaying) return;

            tmrPlay.Stop();
            SetStatus(arrived ? "마지막 경유점에 도착했습니다." : "아바타가 없어 재생을 멈췄습니다.");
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

        // 걷기 동작이 있는 프리셋을 준비합니다. 없으면 기본 제공 모델로 만들고 빈 이동 키를 채워 저장합니다.
        private bool EnsurePreset()
        {
            foreach (VIZCore3DX.NET.Data.AvatarPresetItem item in vizcore3dx.Avatar.Presets)
                if (item.Name == PresetName) return true;

            if (vizcore3dx.Avatar.Library.Count == 0) vizcore3dx.Avatar.ImportBuiltInModels();
            VIZCore3DX.NET.Data.AvatarPresetItem preset = vizcore3dx.Avatar.CreatePreset(PresetName, "Worker (M)");
            if (preset == null) return false;

            vizcore3dx.Avatar.FillEmptyKeySlots(preset);
            vizcore3dx.Avatar.SavePreset(preset);
            return true;
        }

        // 이 예제가 움직일 아바타 (마지막에 놓은 아바타). 없으면 상태 문구를 남기고 null 을 돌려줍니다.
        private VIZCore3DX.NET.Data.AvatarItem CurrentAvatar()
        {
            List<VIZCore3DX.NET.Data.AvatarItem> avatars = vizcore3dx.Avatar.Avatars;
            if (avatars.Count > 0) return avatars[avatars.Count - 1];

            SetStatus("먼저 아바타를 놓아 주세요.");
            return null;
        }

        // 경유점이 바뀌면 진행 중인 재생을 끝내고, 목록과 경로 선을 다시 그립니다.
        private void RefreshPath()
        {
            tmrPlay.Stop();
            _player.Stop();

            lstWaypoints.BeginUpdate();
            lstWaypoints.Items.Clear();
            for (int i = 0; i < _waypoints.Count; i++)
                lstWaypoints.Items.Add(string.Format("{0} : ({1:0}, {2:0}, {3:0})", i + 1, _waypoints[i].X, _waypoints[i].Y, _waypoints[i].Z));
            lstWaypoints.EndUpdate();

            ShowPath(new List<VIZCore3DX.NET.Data.Vector3D>(_waypoints));
        }

        // 경로를 선으로 그립니다. [경로 표시]가 꺼져 있으면 지우기만 합니다.
        private void ShowPath(List<VIZCore3DX.NET.Data.Vector3D> points)
        {
            _shownPath = points;
            if (_pathLine != 0) vizcore3dx.View.Effect.RemovePathLine(_pathLine);
            _pathLine = 0;
            if (!chkShowPath.Checked || points.Count < 2) return;

            VIZCore3DX.NET.Data.PathLineOptions options = new VIZCore3DX.NET.Data.PathLineOptions();
            options.AlwaysOnTop = true;
            _pathLine = vizcore3dx.View.Effect.AddPathLine(points, options);
        }

        // 걸음 공급을 멈추고 아바타를 그 자리에 세웁니다.
        private void PausePlay()
        {
            tmrPlay.Stop();
            _player.Pause();
        }

        // 첫 경유점부터 걷기 시작합니다. [충돌 반영]이 켜져 있으면 미리 구한 자리들을, 아니면 경유점을 곧게 이은 길을 걷습니다.
        private async System.Threading.Tasks.Task StartPlay(int avatarId)
        {
            // 재생은 아바타 모드 밖에서 합니다.
            vizcore3dx.Avatar.ExitAvatarMode();

            List<VIZCore3DX.NET.Data.Vector3D> path = new List<VIZCore3DX.NET.Data.Vector3D>(_waypoints);
            if (chkCollision.Checked) path = await TraceWalkPath(avatarId);
            if (path == null) return;

            ShowPath(path);

            // 미리 구한 자리가 마지막 경유점에 못 미치면 막힌 곳이 있는 것이므로, 걷기 전에 알립니다.
            bool blocked = PathPlayer.Distance(path[path.Count - 1], _waypoints[_waypoints.Count - 1]) > 500;
            if (blocked)
                MessageBox.Show(this, "막힌 곳이 있어 마지막 경유점까지 가지 못합니다.\r\n갈 수 있는 곳까지만 걷습니다.", "VIZCore3DX.NET", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            _player.Start(avatarId, path);
            tmrPlay.Start();
            SetStatus(blocked ? "재생 중입니다. 막힌 곳이 있어 마지막 경유점까지 가지 못합니다." : "재생 중입니다.");
        }

        // 멈춘 자리에서 이어서 걷습니다. 그 사이 아바타 모드로 옮겼다면 옮긴 자리에서 남은 경로로 갑니다.
        private void ResumePlay()
        {
            vizcore3dx.Avatar.ExitAvatarMode();
            if (!_player.Resume())
            {
                SetStatus("아바타가 없어 이어서 걷지 못합니다.");
                return;
            }

            tmrPlay.Start();
            SetStatus("재생 중입니다.");
        }

        // 충돌 반영 : 첫 경유점에서 출발해 나머지 경유점을 차례로 향할 때, 벽·턱을 따라 실제로 지나는 자리를 미리 구합니다.
        // 계산하는 동안에는 조작 패널을 잠급니다. 구하지 못하면 null 을 돌려줍니다.
        private async System.Threading.Tasks.Task<List<VIZCore3DX.NET.Data.Vector3D>> TraceWalkPath(int avatarId)
        {
            splitContainer1.Panel1.Enabled = false;
            SetStatus("걷는 자리를 계산하는 중입니다...");
            try
            {
                vizcore3dx.Avatar.SetPosition(avatarId, _waypoints[0]);
                List<VIZCore3DX.NET.Data.Vector3D> path = await vizcore3dx.Avatar.TraceWalkAsync(avatarId, _waypoints.GetRange(1, _waypoints.Count - 1), 300);
                if (IsDisposed || !vizcore3dx.Model.IsOpen()) return null;
                if (path.Count >= 2) return path;

                SetStatus("걷는 자리를 계산하지 못했습니다.");
                return null;
            }
            finally
            {
                if (!IsDisposed) splitContainer1.Panel1.Enabled = true;
            }
        }

        // 경유점 목록 → JSON 글자. 숫자는 OS 언어와 관계없이 점 소수점으로 씁니다.
        private static string ToJson(List<VIZCore3DX.NET.Data.Vector3D> points)
        {
            System.Globalization.CultureInfo invariant = System.Globalization.CultureInfo.InvariantCulture;
            System.Text.StringBuilder json = new System.Text.StringBuilder();
            json.AppendLine("{");
            json.AppendLine("  \"waypoints\": [");
            for (int i = 0; i < points.Count; i++)
            {
                json.AppendFormat(invariant, "    {{ \"x\": {0:R}, \"y\": {1:R}, \"z\": {2:R} }}", points[i].X, points[i].Y, points[i].Z);
                json.AppendLine(i < points.Count - 1 ? "," : "");
            }
            json.AppendLine("  ]");
            json.AppendLine("}");
            return json.ToString();
        }

        // JSON 글자 → 경유점 목록. { "x": .., "y": .., "z": .. } 묶음만 읽습니다.
        private static List<VIZCore3DX.NET.Data.Vector3D> FromJson(string json)
        {
            const string Number = @"\s*:\s*([-+0-9.eE]+)\s*";
            System.Globalization.CultureInfo invariant = System.Globalization.CultureInfo.InvariantCulture;
            List<VIZCore3DX.NET.Data.Vector3D> points = new List<VIZCore3DX.NET.Data.Vector3D>();
            foreach (System.Text.RegularExpressions.Match match in System.Text.RegularExpressions.Regex.Matches(json, "\"x\"" + Number + ",\\s*\"y\"" + Number + ",\\s*\"z\"" + Number))
            {
                float x, y, z;
                if (!float.TryParse(match.Groups[1].Value, System.Globalization.NumberStyles.Float, invariant, out x)) continue;
                if (!float.TryParse(match.Groups[2].Value, System.Globalization.NumberStyles.Float, invariant, out y)) continue;
                if (!float.TryParse(match.Groups[3].Value, System.Globalization.NumberStyles.Float, invariant, out z)) continue;
                points.Add(new VIZCore3DX.NET.Data.Vector3D(x, y, z));
            }
            return points;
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
