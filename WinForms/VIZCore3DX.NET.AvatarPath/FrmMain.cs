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
    //   - 보정 경로 : 미리 구한 자리들로 경유점을 바꿔 두면, 저장·열기 뒤에도 다시 계산하지 않고 그대로 걷습니다.
    //   - 위치 다시 지정 : Avatar.BeginRelocatePicking 으로 화면에서 클릭한 자리로 아바타를 옮깁니다.
    //                      [옮기면 경유점 추가]를 켜 두면 화면 클릭만으로 경유점을 이어서 찍습니다(Avatar.OnAvatarPickingEvent).
    //   - 카메라 따라가기 : 재생하는 동안 Avatar.Follow 로 카메라가 아바타 뒤를 따라갑니다.
    public partial class FrmMain : Form
    {
        // VIZCore3DX.NET 선언
        private VIZCore3DX.NET.VIZCore3DXControl vizcore3dx;

        // 이 예제가 쓰는 아바타 프리셋 이름
        private const string PresetName = "Path Walker";

        // 경유점 목록 (lstWaypoints 와 같은 순서)
        private List<VIZCore3DX.NET.Data.Vector3D> _waypoints = new List<VIZCore3DX.NET.Data.Vector3D>();

        // 경유점이 충돌을 반영해 보정한 자리들이면 true (재생할 때 다시 계산하지 않습니다)
        private bool _corrected;

        // 예제를 시작할 때의 턱 높이 (mm) 와 경사 (도). 창을 닫을 때 되돌립니다. 읽기 전에는 -1 입니다.
        private double _climbHeight = -1;
        private double _slopeAngle = -1;

        // 경로 재생기
        private PathPlayer _player;

        // 화면에 그린 경로 선 (0 이면 없음) 과 그 선의 점들
        private uint _pathLine;
        private List<VIZCore3DX.NET.Data.Vector3D> _shownPath = new List<VIZCore3DX.NET.Data.Vector3D>();

        // 화면에 띄운 표식 (0 이면 없음) : 목록에서 고른 경유점, 막힌 곳
        private uint _selectedMarker;
        private uint _blockedMarker;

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
            InitializeVIZCore3DXEvent();
        }

        private void InitializeVIZCore3DX()
        {
            // 리본 UI 를 기본으로 켜고, 이 예제가 다루는 리본·패널 탭만 남깁니다.
            vizcore3dx.RibbonMode = true;
            ShowRibbonTabs(VIZCore3DX.NET.Data.ToolbarKind.Avatar);
            ShowAttributeTabs();

            // 오를 수 있는 턱 높이는 SDK 아바타 설정 값입니다. 지금 값을 입력 칸에 보여 줍니다.
            _climbHeight = vizcore3dx.Avatar.Style.MaxClimbHeight;
            numClimb.Value = (decimal)Math.Max(0, Math.Min((double)numClimb.Maximum, _climbHeight));

            // 오를 수 있는 경사도 같은 설정에 있습니다. 이보다 가파른 면은 벽처럼 막힙니다.
            // 선체 경사면처럼 가파른 곳도 걸을 수 있게 이 예제는 60 도로 시작하고, 창을 닫을 때 처음 값으로 되돌립니다.
            numSlope.Value = 60;
            _slopeAngle = vizcore3dx.Avatar.Style.MaxSlopeAngleDegrees;
            SetSlopeAngle((double)numSlope.Value);

            UpdateButtons();
            SetStatus("모델을 열어 주세요.");
        }

        private void InitializeVIZCore3DXEvent()
        {
            // 모델이 열리거나 닫히면 이전 모델의 경로를 비웁니다. (리본 홈 탭으로 열어도 같습니다)
            vizcore3dx.Model.OnModelOpenedEvent += Model_OnModelOpenedEvent;
            vizcore3dx.Model.OnModelClosedEvent += Model_OnModelClosedEvent;

            // 화면 클릭으로 놓기·옮기기가 끝났는지, 아바타가 생기거나 아바타 모드가 바뀌었는지 받습니다.
            vizcore3dx.Avatar.OnAvatarPickingEvent += Avatar_OnAvatarPickingEvent;
            vizcore3dx.Avatar.OnAvatarChangedEvent += Avatar_OnAvatarChangedEvent;
        }

        // 재생 타이머를 멈추고, 구독한 이벤트는 창을 닫기 전에 모두 해제합니다.
        // 턱 높이와 경사는 다른 프로그램과 같이 쓰는 설정이라 처음 값으로 되돌립니다.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            tmrPlay.Stop();
            if (_climbHeight >= 0) SetClimbHeight(_climbHeight);
            if (_slopeAngle >= 0) SetSlopeAngle(_slopeAngle);
            vizcore3dx.Model.OnModelOpenedEvent -= Model_OnModelOpenedEvent;
            vizcore3dx.Model.OnModelClosedEvent -= Model_OnModelClosedEvent;
            vizcore3dx.Avatar.OnAvatarPickingEvent -= Avatar_OnAvatarPickingEvent;
            vizcore3dx.Avatar.OnAvatarChangedEvent -= Avatar_OnAvatarChangedEvent;
            base.OnFormClosing(e);
        }

        #region 1. 모델
        // 아바타가 걸어 다닐 모델을 엽니다. 이전 모델의 경로는 모델 열림 이벤트에서 비웁니다.
        private void btnOpenModel_Click(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.OpenFileDialog() == false) return;

            SetStatus("모델을 열었습니다. 아바타를 놓아 주세요.");
        }

        private void Model_OnModelOpenedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ModelOpendEventArgs e)
        {
            RunOnUi(ResetPath);
        }

        private void Model_OnModelClosedEvent(object sender, EventArgs e)
        {
            RunOnUi(ResetPath);
        }
        #endregion

        #region 2. 아바타
        // 화면 클릭으로 아바타를 놓습니다. 첫 클릭이 위치이고, 방향을 클릭으로 정하는 설정이면 두 번째 클릭이 바라볼 방향입니다.
        // 이 예제는 아바타 하나만 씁니다. 놓은 뒤에는 [위치 다시 지정]으로 옮깁니다.
        private void btnPlace_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (!EnsurePreset())
            {
                SetStatus("아바타 프리셋을 만들지 못했습니다.");
                return;
            }

            vizcore3dx.Avatar.BeginPlacePicking(PresetName);
            UpdateButtons();
            SetStatus("바닥을 클릭해 아바타를 놓으세요. 설정에 따라 바라볼 방향을 한 번 더 클릭합니다.");
        }

        // 놓여 있는 아바타를 화면에서 클릭한 자리로 옮깁니다. 방향은 그대로 둡니다. (리본 아바타 탭의 [위치 다시 지정]과 같습니다)
        private void btnRelocate_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (CurrentAvatar() == null) return;

            // 걷는 중이면 멈춥니다. [이어 걷기]를 누르면 옮긴 자리에서 남은 경로로 갑니다.
            PausePlay();
            BeginRelocate();
        }

        // [옮기면 경유점 추가]를 끄면 이어서 찍던 화면 클릭도 끝냅니다.
        private void chkAddOnRelocate_CheckedChanged(object sender, EventArgs e)
        {
            if (chkAddOnRelocate.Checked) return;
            if (vizcore3dx.Avatar.IsPicking) vizcore3dx.Avatar.CancelPicking();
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
            UpdateButtons();
        }

        // 화면 클릭으로 놓기·옮기기가 끝나거나 취소되면 다음에 할 일을 알려 줍니다.
        private void Avatar_OnAvatarPickingEvent(object sender, VIZCore3DX.NET.Event.EventManager.AvatarPickingEventArgs e)
        {
            VIZCore3DX.NET.Data.AvatarPickingStage stage = e.Stage;
            bool placed = e.PresetName != null;
            RunOnUi(delegate { OnPicking(stage, placed); });
        }

        // 아바타가 생기거나 지워지고, 아바타 모드가 바뀌면 버튼 상태를 맞춥니다.
        private void Avatar_OnAvatarChangedEvent(object sender, VIZCore3DX.NET.Event.EventManager.AvatarEventArgs e)
        {
            RunOnUi(UpdateButtons);
        }
        #endregion

        #region 3. 경로
        // 아바타가 지금 서 있는 자리를 경유점으로 추가합니다.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            VIZCore3DX.NET.Data.AvatarItem avatar = CurrentAvatar();
            if (avatar == null) return;

            AddWaypoint(avatar);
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
            _corrected = false;
            RefreshPath();
            SetStatus("경유점을 지웠습니다.");
        }

        // 경유점을 모두 지웁니다.
        private void btnClear_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            _waypoints.Clear();
            _corrected = false;
            RefreshPath();
            SetStatus("경유점을 모두 지웠습니다.");
        }

        // 목록에서 고른 경유점 자리에 번호 표식을 띄웁니다.
        private void lstWaypoints_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (!vizcore3dx.Model.IsOpen()) return;

            ShowSelectedMarker();
            UpdateButtons();
        }

        // 목록의 경유점을 더블클릭하면 아바타를 그 자리에 세웁니다. 거기서부터 다시 찍거나 이어 걸을 수 있습니다.
        private void lstWaypoints_DoubleClick(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            int index = lstWaypoints.SelectedIndex;
            if (index < 0) return;
            VIZCore3DX.NET.Data.AvatarItem avatar = CurrentAvatar();
            if (avatar == null) return;

            PausePlay();
            StandAt(avatar, index);
            SetStatus(string.Format("아바타를 경유점 {0} 에 세웠습니다.", index + 1));
        }

        // 경로 선을 켜고 끕니다.
        private void chkShowPath_CheckedChanged(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            ShowPath(_shownPath);
        }

        // 경유점을 충돌이 반영된 자리(벽·턱을 따라 실제로 걷는 자리)들로 바꿉니다.
        // 바꾼 경로는 저장·열기 뒤에도 다시 계산하지 않고 그대로 걷습니다. 원래 경유점은 사라지므로 바꾸기 전에 저장할지 묻습니다.
        private async void btnCorrect_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            VIZCore3DX.NET.Data.AvatarItem avatar = CurrentAvatar();
            if (avatar == null) return;
            if (!CanCorrect()) return;
            if (!ConfirmCorrect()) return;

            // 걷는 중이면 멈추고, 계산은 아바타 모드 밖에서 합니다.
            PausePlay();
            vizcore3dx.Avatar.ExitAvatarMode();

            List<VIZCore3DX.NET.Data.Vector3D> path = await TraceWalkPath(avatar.ID);
            if (path == null) return;

            // 막힌 곳이 있으면 경로가 거기서 끝나므로, 바꾸기 전에 묻습니다.
            if (IsBlocked(path) && MessageBox.Show(this, "막힌 곳이 있어 마지막 경유점까지 가지 못합니다.\r\n갈 수 있는 곳까지만 경로로 바꿀까요?", "VIZCore3DX.NET", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
            {
                SetStatus("경로를 바꾸지 않았습니다.");
                return;
            }

            _waypoints = path;
            _corrected = true;
            RefreshPath();
            SetStatus(string.Format("보정 경로로 바꿨습니다(경유점 {0} 개). 재생할 때 다시 계산하지 않습니다.", _waypoints.Count));
        }

        // 경유점을 파일(JSON)로 저장합니다. 파일 형식은 이 예제가 정한 것입니다.
        // 보정 경로인지도 함께 적어, 열었을 때 다시 계산하지 않게 합니다.
        private void btnSavePath_Click(object sender, EventArgs e)
        {
            if (_waypoints.Count == 0)
            {
                SetStatus("저장할 경유점이 없습니다.");
                return;
            }

            SavePath();
        }

        // 저장해 둔 경유점 파일을 열어 지금 경로를 바꿉니다.
        private void btnOpenPath_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (dlgOpenPath.ShowDialog(this) != DialogResult.OK) return;

            string json;
            try
            {
                json = System.IO.File.ReadAllText(dlgOpenPath.FileName);
            }
            catch (Exception ex)
            {
                SetStatus("열지 못했습니다 : " + ex.Message);
                return;
            }

            List<VIZCore3DX.NET.Data.Vector3D> loaded = FromJson(json);
            if (loaded.Count == 0)
            {
                SetStatus("파일에서 경유점을 찾지 못했습니다.");
                return;
            }

            _waypoints = loaded;
            _corrected = IsCorrectedJson(json);
            RefreshPath();
            SetStatus(string.Format(_corrected ? "보정 경로(경유점 {0} 개)를 열었습니다." : "경유점 {0} 개를 열었습니다.", _waypoints.Count));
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

        // 걷기를 멈춥니다. [이어 걷기]를 누르면 이어서 걷습니다.
        private void btnPause_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (!_player.IsPlaying) return;

            PausePlay();
            SetStatus("일시정지했습니다. [이어 걷기]를 누르면 이어서 걷습니다.");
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
            StandAt(avatar, 0);
            RefreshPlayState();
            SetStatus("첫 경유점으로 돌아갔습니다.");
        }

        // 재생 중에 [카메라 따라가기]를 바꾸면 바로 반영합니다.
        private void chkFollow_CheckedChanged(object sender, EventArgs e)
        {
            if (!vizcore3dx.Model.IsOpen()) return;

            ApplyFollow();
        }

        // 오를 수 있는 턱 높이(mm)를 바꿉니다. 충돌 반영으로 걷는 자리를 계산할 때와 아바타 모드로 걸을 때 함께 쓰입니다.
        private void numClimb_ValueChanged(object sender, EventArgs e)
        {
            if (_climbHeight < 0) return;

            SetClimbHeight((double)numClimb.Value);
            SetStatus(string.Format("오를 수 있는 턱을 {0:0} mm 로 바꿨습니다. 다음 재생·보정부터 반영됩니다.", numClimb.Value));
        }

        // 오를 수 있는 경사(도)를 바꿉니다. 턱 높이와 마찬가지로 아바타 모드로 걸을 때도 함께 쓰입니다.
        private void numSlope_ValueChanged(object sender, EventArgs e)
        {
            if (_slopeAngle < 0) return;

            SetSlopeAngle((double)numSlope.Value);
            SetStatus(string.Format("오를 수 있는 경사를 {0:0}° 로 바꿨습니다. 다음 재생·보정부터 반영됩니다.", numSlope.Value));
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
            RefreshPlayState();
            SetStatus(arrived ? "경로 끝에 도착했습니다." : "아바타가 없어 재생을 멈췄습니다.");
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

        // 뷰어의 이벤트는 화면 스레드에서 처리합니다.
        private void RunOnUi(Action action)
        {
            if (IsDisposed) return;

            if (InvokeRequired) BeginInvoke(action);
            else action();
        }

        // 지금 할 수 있는 조작만 누를 수 있게 버튼을 맞춥니다.
        private void UpdateButtons()
        {
            bool model = vizcore3dx.Model.IsOpen();
            bool avatar = model && vizcore3dx.Avatar.Avatars.Count > 0;
            bool picking = vizcore3dx.Avatar.IsPicking;
            bool path = _waypoints.Count >= 2;

            btnPlace.Enabled = model && !avatar && !picking;
            btnRelocate.Enabled = avatar && !picking;
            btnAvatarMode.Enabled = avatar;
            btnAvatarMode.Text = vizcore3dx.Avatar.ActiveAvatarID != 0 ? "아바타 모드 끄기" : "아바타 모드 켜기";

            btnAdd.Enabled = avatar;
            btnRemove.Enabled = lstWaypoints.SelectedIndex >= 0;
            btnClear.Enabled = _waypoints.Count > 0;
            btnCorrect.Enabled = avatar && path && !_corrected;
            btnSavePath.Enabled = _waypoints.Count > 0;
            btnOpenPath.Enabled = model;

            btnPlay.Enabled = avatar && !_player.IsPlaying && (path || _player.IsPaused);
            btnPlay.Text = _player.IsPaused ? "이어 걷기" : "재생";
            btnPause.Enabled = _player.IsPlaying;
            btnRewind.Enabled = avatar && _waypoints.Count > 0;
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

        // 이 예제가 움직일 아바타 (마지막에 놓은 아바타). 없으면 null 을 돌려줍니다.
        private VIZCore3DX.NET.Data.AvatarItem FindAvatar()
        {
            List<VIZCore3DX.NET.Data.AvatarItem> avatars = vizcore3dx.Avatar.Avatars;
            return avatars.Count > 0 ? avatars[avatars.Count - 1] : null;
        }

        // 이 예제가 움직일 아바타. 없으면 상태 문구를 남기고 null 을 돌려줍니다.
        private VIZCore3DX.NET.Data.AvatarItem CurrentAvatar()
        {
            VIZCore3DX.NET.Data.AvatarItem avatar = FindAvatar();
            if (avatar == null) SetStatus("먼저 아바타를 놓아 주세요.");
            return avatar;
        }

        // 아바타를 옮길 자리를 화면에서 클릭받기 시작합니다.
        private void BeginRelocate()
        {
            VIZCore3DX.NET.Data.AvatarItem avatar = FindAvatar();
            if (avatar == null || !vizcore3dx.Model.IsOpen()) return;

            vizcore3dx.Avatar.BeginRelocatePicking(avatar.ID);
            UpdateButtons();
            SetStatus(chkAddOnRelocate.Checked
                ? "경유점 자리의 바닥을 차례로 클릭하세요. Esc 를 누르거나 [옮기면 경유점 추가]를 끄면 끝납니다."
                : "아바타를 옮길 자리의 바닥을 클릭하세요. 방향은 그대로 둡니다.");
        }

        // 화면 클릭 결과를 처리합니다. placed 는 새로 놓은 것(true)인지 옮긴 것(false)인지입니다.
        private void OnPicking(VIZCore3DX.NET.Data.AvatarPickingStage stage, bool placed)
        {
            UpdateButtons();
            if (stage == VIZCore3DX.NET.Data.AvatarPickingStage.Cancelled) SetStatus("화면 클릭을 끝냈습니다.");
            if (stage != VIZCore3DX.NET.Data.AvatarPickingStage.Completed) return;

            if (placed)
            {
                SetStatus("아바타를 놓았습니다. [아바타 모드]로 걷거나 [위치 다시 지정]으로 옮겨 경유점을 추가하세요.");
                return;
            }

            VIZCore3DX.NET.Data.AvatarItem avatar = FindAvatar();
            if (avatar == null || !chkAddOnRelocate.Checked)
            {
                SetStatus("아바타를 옮겼습니다.");
                return;
            }

            // 옮긴 자리를 경유점으로 담고, 이 알림 처리가 끝난 뒤 다음 자리를 이어서 클릭받습니다.
            AddWaypoint(avatar);
            BeginInvoke(new Action(BeginRelocate));
        }

        // 아바타가 서 있는 자리를 경유점 목록 끝에 담습니다.
        private void AddWaypoint(VIZCore3DX.NET.Data.AvatarItem avatar)
        {
            _waypoints.Add(new VIZCore3DX.NET.Data.Vector3D(avatar.Position));
            _corrected = false;
            RefreshPath();
            SetStatus(string.Format("경유점 {0} 을 추가했습니다.", _waypoints.Count));
        }

        // 아바타를 index 번째 경유점에 세웁니다. 다음 경유점이 있으면 그쪽을 보게 합니다.
        private void StandAt(VIZCore3DX.NET.Data.AvatarItem avatar, int index)
        {
            double heading = avatar.HeadingDegrees;
            if (index + 1 < _waypoints.Count)
                heading = PathPlayer.Heading(_waypoints[index + 1].X - _waypoints[index].X, _waypoints[index + 1].Y - _waypoints[index].Y);
            vizcore3dx.Avatar.SetPosition(avatar.ID, _waypoints[index], heading);

            // 걷던 중이었다면 걷는 동작이 남으므로 기본 동작으로 돌립니다.
            vizcore3dx.Avatar.StopBehavior(avatar.ID);
        }

        // 모델이 바뀌면 이전 모델의 경로와 화면 표시를 비웁니다. (선·표식은 모델과 함께 사라졌으므로 번호만 지웁니다)
        private void ResetPath()
        {
            _pathLine = 0;
            _selectedMarker = 0;
            _blockedMarker = 0;
            _waypoints.Clear();
            _corrected = false;
            RefreshPath();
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
            grpPath.Text = _corrected ? "3. 경로 (충돌 보정됨)" : "3. 경로";

            if (vizcore3dx.Model.IsOpen())
            {
                ShowPath(new List<VIZCore3DX.NET.Data.Vector3D>(_waypoints));
                ShowSelectedMarker();
                HideBlocked();
            }
            RefreshPlayState();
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

        // 목록에서 고른 경유점 자리에 번호 표식을 띄웁니다. 고른 것이 없으면 지우기만 합니다.
        private void ShowSelectedMarker()
        {
            if (_selectedMarker != 0) vizcore3dx.View.Effect.RemoveMarker(_selectedMarker);
            _selectedMarker = 0;

            int index = lstWaypoints.SelectedIndex;
            if (index < 0 || index >= _waypoints.Count) return;

            VIZCore3DX.NET.Data.MarkerOptions options = new VIZCore3DX.NET.Data.MarkerOptions();
            options.AlwaysOnTop = true;
            options.Label = (index + 1).ToString();
            _selectedMarker = vizcore3dx.View.Effect.AddMarker(_waypoints[index], VIZCore3DX.NET.Data.MarkerIcon.Information, options);
        }

        // 막힌 곳에 경고 표식을 띄웁니다. 카메라가 아바타를 따라가지 않을 때는 화면도 그쪽으로 옮깁니다.
        private void ShowBlocked(VIZCore3DX.NET.Data.Vector3D point)
        {
            VIZCore3DX.NET.Data.MarkerOptions options = new VIZCore3DX.NET.Data.MarkerOptions();
            options.AlwaysOnTop = true;
            options.Label = "막힌 곳";
            _blockedMarker = vizcore3dx.View.Effect.AddMarker(point, VIZCore3DX.NET.Data.MarkerIcon.Warning, options);
            if (chkFollow.Checked) return;

            // 막힌 곳 둘레 3 m 가 화면에 들어오게 합니다.
            vizcore3dx.View.FlyToBoundingBox(
                new VIZCore3DX.NET.Data.Vector3D(point.X - 3000, point.Y - 3000, point.Z),
                new VIZCore3DX.NET.Data.Vector3D(point.X + 3000, point.Y + 3000, point.Z + 2000),
                1.0f, TimeSpan.FromSeconds(1));
        }

        private void HideBlocked()
        {
            if (_blockedMarker != 0) vizcore3dx.View.Effect.RemoveMarker(_blockedMarker);
            _blockedMarker = 0;
        }

        // 재생 상태가 바뀌면 카메라 따라가기와 버튼을 맞춥니다.
        private void RefreshPlayState()
        {
            if (vizcore3dx.Model.IsOpen()) ApplyFollow();
            UpdateButtons();
        }

        // [카메라 따라가기]가 켜져 있으면 걷는 동안 카메라가 아바타 뒤를 따라가고, 멈추면 그 자리에 둡니다.
        private void ApplyFollow()
        {
            VIZCore3DX.NET.Data.AvatarItem avatar = FindAvatar();
            if (chkFollow.Checked && _player.IsPlaying && avatar != null)
                vizcore3dx.Avatar.Follow(avatar.ID, VIZCore3DX.NET.Data.AvatarViewpoint.ThirdPerson);
            else if (vizcore3dx.Avatar.FollowingAvatarID != 0)
                vizcore3dx.Avatar.ClearFollow();
        }

        // 걸음 공급을 멈추고 아바타를 그 자리에 세웁니다.
        private void PausePlay()
        {
            tmrPlay.Stop();
            _player.Pause();
            RefreshPlayState();
        }

        // 첫 경유점부터 걷기 시작합니다. [충돌 반영]이 켜져 있으면 미리 구한 자리들을, 아니면 경유점을 곧게 이은 길을 걷습니다.
        // 이미 보정 경로로 바꿔 둔 경유점은 다시 계산하지 않고 그대로 걷습니다.
        private async System.Threading.Tasks.Task StartPlay(int avatarId)
        {
            // 재생은 아바타 모드 밖에서 합니다.
            vizcore3dx.Avatar.ExitAvatarMode();

            List<VIZCore3DX.NET.Data.Vector3D> path = new List<VIZCore3DX.NET.Data.Vector3D>(_waypoints);
            if (chkCollision.Checked && !_corrected) path = await TraceWalkPath(avatarId);
            if (path == null) return;

            ShowPath(path);

            // 미리 구한 자리가 마지막 경유점에 못 미치면 막힌 곳이 있는 것이므로, 그 자리를 표식으로 알립니다.
            HideBlocked();
            bool blocked = IsBlocked(path);
            if (blocked) ShowBlocked(path[path.Count - 1]);

            _player.Start(avatarId, path);
            tmrPlay.Start();
            RefreshPlayState();
            SetStatus(blocked ? "재생 중입니다. 막힌 곳이 있어 경고 표식 자리까지만 걷습니다." : "재생 중입니다.");
        }

        // 미리 구한 자리가 마지막 경유점에서 500 mm 넘게 떨어져 끝났으면 막힌 곳이 있는 것입니다.
        private bool IsBlocked(List<VIZCore3DX.NET.Data.Vector3D> path)
        {
            return PathPlayer.Distance(path[path.Count - 1], _waypoints[_waypoints.Count - 1]) > 500;
        }

        // 보정 경로로 바꿀 수 있는지 확인합니다. 안 되면 상태 문구를 남기고 false 를 돌려줍니다.
        private bool CanCorrect()
        {
            if (_corrected)
            {
                SetStatus("이미 보정된 경로입니다.");
                return false;
            }
            if (_waypoints.Count >= 2) return true;

            SetStatus("경유점을 두 개 이상 추가하세요.");
            return false;
        }

        // 보정 경로로 바꾸면 원래 경유점이 사라지므로, 먼저 저장할지 묻습니다. 그만두면 false 를 돌려줍니다.
        private bool ConfirmCorrect()
        {
            DialogResult answer = MessageBox.Show(this, "경유점이 벽·턱을 따라 걷는 자리들로 바뀝니다.\r\n바꾸기 전에 지금 경유점을 파일로 저장할까요?", "VIZCore3DX.NET", MessageBoxButtons.YesNoCancel, MessageBoxIcon.Question);
            if (answer == DialogResult.Cancel) return false;
            if (answer == DialogResult.No) return true;

            return SavePath();
        }

        // 경유점을 파일로 저장합니다. 저장했으면 true 를 돌려줍니다.
        private bool SavePath()
        {
            if (dlgSavePath.ShowDialog(this) != DialogResult.OK) return false;

            try
            {
                System.IO.File.WriteAllText(dlgSavePath.FileName, ToJson(_waypoints, _corrected), System.Text.Encoding.UTF8);
                SetStatus(string.Format("경유점 {0} 개를 저장했습니다.", _waypoints.Count));
                return true;
            }
            catch (Exception ex)
            {
                SetStatus("저장하지 못했습니다 : " + ex.Message);
                return false;
            }
        }

        // 멈춘 자리에서 이어서 걷습니다. 그 사이 아바타를 옮겼다면 옮긴 자리에서 남은 경로로 갑니다.
        private void ResumePlay()
        {
            vizcore3dx.Avatar.ExitAvatarMode();
            if (!_player.Resume())
            {
                RefreshPlayState();
                SetStatus("아바타가 없어 이어서 걷지 못합니다.");
                return;
            }

            tmrPlay.Start();
            RefreshPlayState();
            SetStatus("재생 중입니다.");
        }

        // 아바타 설정에서 오를 수 있는 턱 높이만 바꿔 적용합니다.
        private void SetClimbHeight(double height)
        {
            VIZCore3DX.NET.Data.AvatarStyle style = vizcore3dx.Avatar.Style;
            style.MaxClimbHeight = height;
            vizcore3dx.Avatar.SetStyle(style);
        }

        // 아바타 설정에서 오를 수 있는 경사만 바꿔 적용합니다.
        private void SetSlopeAngle(double degrees)
        {
            VIZCore3DX.NET.Data.AvatarStyle style = vizcore3dx.Avatar.Style;
            style.MaxSlopeAngleDegrees = degrees;
            vizcore3dx.Avatar.SetStyle(style);
        }

        // 충돌 반영 : 첫 경유점에서 출발해 나머지 경유점을 차례로 향할 때, 벽·턱을 따라 실제로 지나는 자리를 미리 구합니다.
        // 계산하는 동안에는 조작 패널을 잠급니다. 구하지 못하면 null 을 돌려줍니다.
        // 흐르는 경로선이 떠 있으면 화면을 계속 다시 그려 계산이 두세 배 오래 걸리므로, 계산하는 동안만 경로선을 지웁니다.
        private async System.Threading.Tasks.Task<List<VIZCore3DX.NET.Data.Vector3D>> TraceWalkPath(int avatarId)
        {
            splitContainer1.Panel1.Enabled = false;
            SetStatus("걷는 자리를 계산하는 중입니다...");
            if (_pathLine != 0) vizcore3dx.View.Effect.RemovePathLine(_pathLine);
            _pathLine = 0;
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
                if (!IsDisposed)
                {
                    splitContainer1.Panel1.Enabled = true;
                    ShowPath(_shownPath);
                }
            }
        }

        // 경유점 목록 → JSON 글자. 숫자는 OS 언어와 관계없이 점 소수점으로 씁니다.
        private static string ToJson(List<VIZCore3DX.NET.Data.Vector3D> points, bool corrected)
        {
            System.Globalization.CultureInfo invariant = System.Globalization.CultureInfo.InvariantCulture;
            System.Text.StringBuilder json = new System.Text.StringBuilder();
            json.AppendLine("{");
            json.AppendLine(corrected ? "  \"corrected\": true," : "  \"corrected\": false,");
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

        // JSON 글자에 보정 경로 표시("corrected": true)가 있는지 봅니다. 표시가 없는 파일은 보정 전 경유점입니다.
        private static bool IsCorrectedJson(string json)
        {
            return System.Text.RegularExpressions.Regex.IsMatch(json, "\"corrected\"\\s*:\\s*true");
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
