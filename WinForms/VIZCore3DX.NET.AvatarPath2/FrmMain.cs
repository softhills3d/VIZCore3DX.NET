using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace VIZCore3DX.NET.AvatarPath2
{
    // 아래쪽 타임라인에서 여러 아바타의 동작을 편집하고 재생하는 예제입니다. (아바타 하나의 경로만 다루는 기본 예제는 AvatarPath)
    //   - 아바타를 놓으면 타임라인에 줄이 하나 생기고, 줄에 이동 막대와 대기 막대를 놓습니다.
    //   - 막대의 시각이 같으면 함께, 어긋나면 차례로 움직입니다. 막대가 길면 천천히, 짧으면 빠르게 걷습니다.
    //   - 막대마다 자세(시작 전 자세·이동 자세)와 경유점을 정합니다. 경로는 앞 막대가 끝난 자리에서 이어집니다.
    // 타임라인과 재생은 이 예제의 코드가 맡고, 뷰어에는 공개 아바타 API 만 부릅니다.
    //   - TimelineModel.cs   : 줄·막대, 어느 시각의 위치·방향·자세 계산, 파일 저장
    //   - Route.cs           : 경유점을 이은 길 (거리 → 위치·방향)
    //   - TimelineControl.cs : 타임라인 컨트롤 (그리기·끌기)
    //   - TimelinePlayer.cs  : 계산한 상태를 뷰어에 적용 (Avatar.UpdateMany · SetPosition · SetPosture)
    public partial class FrmMain : Form
    {
        // VIZCore3DX.NET 선언
        private VIZCore3DX.NET.VIZCore3DXControl vizcore3dx;

        // 이 예제가 쓰는 아바타 프리셋 이름
        private const string PresetName = "Timeline Worker";

        // 이 예제가 그린 경로선·표식의 그룹 이름
        private const string EffectGroup = "AvatarPath2";

        // 걷기에 알맞은 속도 (mm/초) : 보통 걸음, 자세를 유지한 이동
        private const double NormalSpeed = 1300;
        private const double PostureSpeed = 700;

        // 새 아바타에 차례로 주는 색
        private static readonly Color[] RowColors =
        {
            Color.FromArgb(25, 113, 194), Color.FromArgb(224, 49, 49), Color.FromArgb(47, 158, 68), Color.FromArgb(240, 140, 0),
            Color.FromArgb(156, 54, 181), Color.FromArgb(12, 133, 153), Color.FromArgb(194, 37, 92), Color.FromArgb(92, 95, 102)
        };

        // 화면 클릭을 무엇에 쓰는지
        private enum PickMode { None, Home, Points }

        private readonly List<TimelineRow> _rows = new List<TimelineRow>();
        private TimelinePlayer _player;
        private PickMode _pickMode;
        private TimelineBar _copied;

        // 재생 : 시작할 때의 재생 위치와 그 뒤 지난 시간
        private double _playFrom;
        private long _lastTick;
        private readonly System.Diagnostics.Stopwatch _clock = new System.Diagnostics.Stopwatch();

        // 값을 화면에 채우는 중 (컨트롤의 변경 이벤트를 무시) / 파일을 여는 중 / 충돌을 계산하는 중
        private bool _syncing;
        private bool _loading;
        private bool _tracing;

        // 충돌을 계산하기 전의 걷기 설정과, 계산 중에 모델이 바뀐 것을 알아내는 번호
        private double _savedClimb, _savedSlope;
        private int _modelNumber;

        public FrmMain()
        {
            InitializeComponent();
            timeline.Rows = _rows;

            // Initialize VIZCore3DX.NET
            VIZCore3DX.NET.ModuleInitializer.Run();

            // Construction
            vizcore3dx = new VIZCore3DX.NET.VIZCore3DXControl();
            vizcore3dx.Dock = DockStyle.Fill;
            splitContainer2.Panel1.Controls.Add(vizcore3dx);

            _player = new TimelinePlayer(vizcore3dx);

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
            vizcore3dx.Statusbar.Visible = false;
            ShowRibbonTabs(VIZCore3DX.NET.Data.ToolbarKind.Avatar);
            ShowAttributeTabs();

            ShowSelection();
            SetStatus("모델을 열어 주세요.");
        }

        private void InitializeVIZCore3DXEvent()
        {
            // 모델이 열리거나 닫히면 이전 모델의 타임라인을 비웁니다.
            vizcore3dx.Model.OnModelOpenedEvent += Model_OnModelOpenedEvent;
            vizcore3dx.Model.OnModelClosedEvent += Model_OnModelClosedEvent;

            // 화면 클릭 결과와, 아바타가 생기거나 지워진 것을 받습니다. (리본 아바타 탭에서 놓거나 지워도 같습니다)
            vizcore3dx.Avatar.OnAvatarPickingEvent += Avatar_OnAvatarPickingEvent;
            vizcore3dx.Avatar.OnAvatarChangedEvent += Avatar_OnAvatarChangedEvent;
        }

        // 재생을 멈추고, 구독한 이벤트는 창을 닫기 전에 모두 해제합니다.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            tmrPlay.Stop();
            if (_tracing) SetWalkRule(_savedClimb, _savedSlope);
            vizcore3dx.Model.OnModelOpenedEvent -= Model_OnModelOpenedEvent;
            vizcore3dx.Model.OnModelClosedEvent -= Model_OnModelClosedEvent;
            vizcore3dx.Avatar.OnAvatarPickingEvent -= Avatar_OnAvatarPickingEvent;
            vizcore3dx.Avatar.OnAvatarChangedEvent -= Avatar_OnAvatarChangedEvent;
            base.OnFormClosing(e);
        }

        #region 1. 모델 · 파일
        private void btnOpenModel_Click(object sender, EventArgs e)
        {
            vizcore3dx.Model.OpenFileDialog();
        }

        // 타임라인(아바타 자리·막대·경유점·자세)을 파일로 저장합니다.
        private void btnSaveTimeline_Click(object sender, EventArgs e)
        {
            if (dlgSaveTimeline.ShowDialog(this) != DialogResult.OK) return;

            try
            {
                TimelineFile.Save(dlgSaveTimeline.FileName, _rows);
                SetStatus(string.Format("아바타 {0} 명의 타임라인을 저장했습니다.", _rows.Count));
            }
            catch (Exception ex)
            {
                SetStatus("저장하지 못했습니다 : " + ex.Message);
            }
        }

        // 저장한 타임라인을 엽니다. 지금 있는 아바타는 지우고 파일의 아바타를 놓습니다.
        private void btnOpenTimeline_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (dlgOpenTimeline.ShowDialog(this) != DialogResult.OK) return;
            if (_rows.Count > 0 && !Confirm("지금 있는 아바타와 막대를 지우고 파일을 엽니다.\r\n계속할까요?")) return;

            List<TimelineRow> loaded;
            try
            {
                loaded = TimelineFile.Load(dlgOpenTimeline.FileName);
            }
            catch (Exception ex)
            {
                SetStatus("열지 못했습니다 : " + ex.Message);
                return;
            }
            PlaceRows(loaded);
        }

        private void Model_OnModelOpenedEvent(object sender, VIZCore3DX.NET.Event.EventManager.ModelOpendEventArgs e)
        {
            _modelNumber++;
            RunOnUi(ResetTimeline);
        }

        private void Model_OnModelClosedEvent(object sender, EventArgs e)
        {
            _modelNumber++;
            RunOnUi(ResetTimeline);
        }
        #endregion

        #region 2. 아바타
        // 화면 클릭으로 아바타를 놓습니다. 놓으면 타임라인에 줄이 생깁니다.
        private void btnAddAvatar_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (!EnsurePreset()) return;

            StopPlay();
            EndPicking();
            vizcore3dx.Avatar.ExitAvatarMode();
            vizcore3dx.Avatar.BeginPlacePicking(PresetName);
            SetStatus("바닥을 클릭해 아바타를 놓으세요. 설정에 따라 바라볼 방향을 한 번 더 클릭합니다.");
        }

        // 고른 아바타가 0초에 서 있을 자리를 화면에서 다시 정합니다.
        private void btnMoveHome_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasRow()) return;

            EndPicking();
            BeginPick(PickMode.Home);
            SetStatus("시작 자리로 쓸 바닥을 클릭하세요.");
        }

        // 고른 아바타와 그 줄을 지웁니다. 줄은 아바타 변경 알림에서 지웁니다.
        private void btnRemoveAvatar_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasRow()) return;
            if (timeline.SelectedRow.Bars.Count > 0 && !Confirm(string.Format("[{0}] 아바타와 그 줄의 막대를 모두 지울까요?", timeline.SelectedRow.Name))) return;

            StopPlay();
            EndPicking();
            vizcore3dx.Avatar.Remove(timeline.SelectedRow.AvatarId);
        }

        private void txtName_TextChanged(object sender, EventArgs e)
        {
            if (_syncing || !IsModelOpened() || !HasRow()) return;

            timeline.SelectedRow.Name = txtName.Text;
            vizcore3dx.Avatar.SetName(timeline.SelectedRow.AvatarId, txtName.Text);
            ShowTitles();
            ShowTrace();
            ShowTime();
            timeline.Invalidate();
        }

        // 고른 아바타의 막대와 경로선·화살표 색을 바꿉니다.
        private void btnColor_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasRow()) return;
            dlgColor.Color = timeline.SelectedRow.Color;
            if (dlgColor.ShowDialog(this) != DialogResult.OK) return;

            timeline.SelectedRow.Color = dlgColor.Color;
            ShowSelection();
            timeline.Invalidate();
        }

        private void Avatar_OnAvatarPickingEvent(object sender, VIZCore3DX.NET.Event.EventManager.AvatarPickingEventArgs e)
        {
            VIZCore3DX.NET.Data.AvatarPickingStage stage = e.Stage;
            int avatarId = e.AvatarID;
            bool placed = e.PresetName != null;
            RunOnUi(delegate { OnPicking(stage, avatarId, placed); });
        }

        private void Avatar_OnAvatarChangedEvent(object sender, VIZCore3DX.NET.Event.EventManager.AvatarEventArgs e)
        {
            if (e.Kind == VIZCore3DX.NET.Data.AvatarChangeKind.Avatars) RunOnUi(SyncRows);
            if (e.Kind == VIZCore3DX.NET.Data.AvatarChangeKind.Selection) RunOnUi(SelectFromViewer);
        }
        #endregion

        #region 3. 막대
        private void btnAddMove_Click(object sender, EventArgs e)
        {
            AddBar(new TimelineBar { Kind = BarKind.Move, Start = timeline.Time });
        }

        private void btnAddStay_Click(object sender, EventArgs e)
        {
            AddBar(new TimelineBar { Kind = BarKind.Stay, Start = timeline.Time, Duration = 3 });
        }

        private void timeline_EmptyDoubleClick(double time)
        {
            AddBar(new TimelineBar { Kind = BarKind.Move, Start = time });
        }

        private void btnDeleteBar_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || timeline.SelectedBar == null) return;

            EndPicking();
            timeline.SelectedRow.Bars.Remove(timeline.SelectedBar);
            ApplyEdit();
            SetStatus("막대를 지웠습니다.");
        }

        private void btnCopyBar_Click(object sender, EventArgs e)
        {
            if (timeline.SelectedBar == null) return;

            _copied = timeline.SelectedBar.Clone();
            UpdateButtons();
            SetStatus("막대를 복사했습니다. 붙여 넣을 줄을 고르고 [붙여넣기]를 누르세요.");
        }

        // 복사한 막대를 고른 줄의 재생 위치에 붙입니다. 자리가 없으면 그 뒤의 빈 곳에 붙입니다.
        private void btnPasteBar_Click(object sender, EventArgs e)
        {
            if (_copied == null) return;

            TimelineBar bar = _copied.Clone();
            bar.Start = timeline.Time;
            AddBar(bar);
        }

        // 고른 막대를 다른 모든 아바타에 복사합니다. 줄이 바뀔 때마다 시작 시각을 간격만큼 늦춥니다.
        private void btnSpread_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || timeline.SelectedBar == null) return;

            double gap = (double)numGap.Value;
            int order = 0;
            foreach (TimelineRow row in _rows.Where(r => r != timeline.SelectedRow))
            {
                TimelineBar bar = timeline.SelectedBar.Clone();
                bar.Start = row.FreeStart(bar.Start + gap * ++order, bar.Duration);
                row.Bars.Add(bar);
            }
            ApplyEdit();
            SetStatus(string.Format("막대를 다른 아바타 {0} 명에 {1:0.0}초 간격으로 복사했습니다.", order, gap));
        }

        // 막대의 시작 시각과 길이를 숫자로 정합니다. 뒤 막대와 겹치면 뒤 막대를 밀어 냅니다.
        private void numTime_ValueChanged(object sender, EventArgs e)
        {
            TimelineBar bar = timeline.SelectedBar;
            if (_syncing || bar == null) return;

            TimelineRow row = timeline.SelectedRow;
            int index = row.Bars.IndexOf(bar);
            bar.Start = Math.Max((double)numStart.Value, index > 0 ? row.Bars[index - 1].End : 0);
            bar.Duration = (double)numDuration.Value;
            row.PushFollowing(bar);
            ApplyEdit();
        }

        // 자세를 바꿉니다. 첫 항목은 자세 없음(서기·걷기)입니다.
        private void cmbPosture_SelectedIndexChanged(object sender, EventArgs e)
        {
            TimelineBar bar = timeline.SelectedBar;
            if (_syncing || bar == null) return;

            bar.StartPosture = cmbStartPosture.SelectedIndex > 0 ? cmbStartPosture.Text : null;
            bar.Posture = cmbPosture.SelectedIndex > 0 ? cmbPosture.Text : null;
            ApplyEdit();
        }

        // 막대 길이를 경로에 알맞은 걸음 속도로 맞춥니다.
        private void btnNormalSpeed_Click(object sender, EventArgs e)
        {
            if (timeline.SelectedBar == null || timeline.SelectedBar.Route == null) return;

            FitDuration(timeline.SelectedRow, timeline.SelectedBar);
            ApplyEdit();
        }
        #endregion

        #region 4. 경로
        // 화면을 차례로 클릭해 고른 이동 막대의 경유점을 찍습니다. Esc 를 누르거나 버튼을 다시 누르면 끝납니다.
        private void chkPick_CheckedChanged(object sender, EventArgs e)
        {
            if (_syncing) return;
            if (!chkPick.Checked)
            {
                EndPicking();
                return;
            }
            if (!IsModelOpened() || !HasMoveBar())
            {
                SetPickButton(false);
                return;
            }

            BeginPick(PickMode.Points);
            SetStatus("지나갈 바닥을 차례로 클릭하세요. Esc 를 누르면 끝납니다.");
        }

        // 아바타가 지금 서 있는 자리를 경유점으로 추가합니다. 리본의 아바타 모드로 걸어간 자리를 담을 때 씁니다.
        private void btnAddHere_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasMoveBar()) return;

            VIZCore3DX.NET.Data.AvatarItem avatar = vizcore3dx.Avatar.Find(timeline.SelectedRow.AvatarId);
            if (avatar != null) AddPoint(avatar.Position);
        }

        private void btnRemovePoint_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasMoveBar() || lstPoints.SelectedIndex < 0) return;

            timeline.SelectedBar.Points.RemoveAt(lstPoints.SelectedIndex);
            OnPointsChanged();
        }

        private void btnClearPoints_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasMoveBar()) return;

            timeline.SelectedBar.Points.Clear();
            OnPointsChanged();
        }

        // 고른 경유점 자리에 번호 표식을 띄웁니다.
        private void lstPoints_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_syncing) return;

            ShowPaths();
            UpdateButtons();
        }

        #endregion

        #region 5. 충돌 반영
        // 고른 막대의 경로를 벽·턱을 따라 걷는 자리로 바꿉니다. 경유점은 그대로 남아 있어 언제든 다시 계산할 수 있습니다.
        private async void btnTrace_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasMoveBar()) return;

            await TraceBars(new List<TimelineBar> { timeline.SelectedBar });
        }

        private async void btnTraceAll_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            await TraceBars(_rows.SelectMany(r => r.Bars).ToList());
        }

        // 고른 막대의 충돌 반영을 풀고 경유점을 곧게 이은 길로 돌립니다.
        private void btnClearTrace_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened() || !HasMoveBar()) return;

            timeline.SelectedBar.ClearWalked();
            ApplyEdit();
            SetStatus("고른 막대의 충돌 반영을 풀었습니다.");
        }

        private void btnClearTraceAll_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            foreach (TimelineBar bar in _rows.SelectMany(r => r.Bars)) bar.ClearWalked();
            ApplyEdit();
            SetStatus("모든 막대의 충돌 반영을 풀었습니다.");
        }

        // 기준을 바꿔도 이미 반영한 막대는 그대로입니다. 다시 반영해야 한다는 것을 알려 줍니다.
        private void numRule_ValueChanged(object sender, EventArgs e)
        {
            ShowTrace();
        }
        #endregion

        #region 6. 전체 설정
        private void chkShowPath_CheckedChanged(object sender, EventArgs e)
        {
            ShowPaths();
        }

        // 재생하는 동안 카메라가 고른 아바타를 따라갑니다.
        private void chkFollow_CheckedChanged(object sender, EventArgs e)
        {
            if (vizcore3dx.Model.IsOpen()) ApplyFollow();
        }
        #endregion

        #region 7. 재생
        private void btnPlay_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;
            if (tmrPlay.Enabled)
            {
                StopPlay();
                SetStatus("일시정지했습니다.");
                return;
            }
            if (timeline.End <= 0)
            {
                SetStatus("재생할 막대가 없습니다. 아바타 줄에 막대를 추가하세요.");
                return;
            }

            EndPicking();
            vizcore3dx.Avatar.ExitAvatarMode();
            if (timeline.Time >= timeline.End) timeline.Time = 0;
            _player.Show(_rows, timeline.Time);
            RestartClock(timeline.Time);
            tmrPlay.Start();
            ApplyFollow();
            UpdateButtons();
            int old = _rows.Sum(r => r.Bars.Count(b => b.NeedsTrace));
            SetStatus(old == 0 ? "재생 중입니다." : string.Format("재생 중입니다. 막대 {0} 개는 충돌을 다시 반영해야 합니다.", old));
        }

        private void btnRewind_Click(object sender, EventArgs e)
        {
            if (!IsModelOpened()) return;

            timeline.Time = 0;
            timeline.ScrollToTime();
            timeline_TimeChanged(sender, e);
        }

        private void btnFit_Click(object sender, EventArgs e)
        {
            timeline.FitAll();
        }

        // 0.1초마다 모든 아바타를 다음 자리로 보냅니다. 화면이 바빠 늦게 불리면 그만큼 멀리 보냅니다.
        private void tmrPlay_Tick(object sender, EventArgs e)
        {
            if (!vizcore3dx.Model.IsOpen())
            {
                StopPlay();
                return;
            }

            long now = _clock.ElapsedMilliseconds;
            int step = (int)Math.Max(60, Math.Min(400, now - _lastTick));
            _lastTick = now;
            double time = _playFrom + now / 1000.0;
            if (time >= timeline.End)
            {
                FinishPlay();
                return;
            }

            timeline.Time = time;
            timeline.ScrollToTime();
            ShowTime();
            _player.Step(_rows, time, step);
        }

        // 재생 위치를 옮기면 모든 아바타를 그 시각의 자리에 세웁니다. 재생 중이면 거기서부터 이어서 재생합니다.
        private void timeline_TimeChanged(object sender, EventArgs e)
        {
            ShowTime();
            if (!vizcore3dx.Model.IsOpen()) return;

            _player.Show(_rows, timeline.Time);
            if (tmrPlay.Enabled) RestartClock(timeline.Time);
        }

        private void timeline_SelectionChanged(object sender, EventArgs e)
        {
            // 다른 막대를 고르면 찍고 있던 경유점은 끝냅니다.
            EndPicking();
            ShowSelection();
            if (!vizcore3dx.Model.IsOpen()) return;

            ApplyFollow();
            SelectInViewer();
        }

        // 막대를 끄는 동안 숫자와 아바타 자리가 따라옵니다.
        private void timeline_BarChanging(object sender, EventArgs e)
        {
            ShowBarTime();
            if (vizcore3dx.Model.IsOpen() && !tmrPlay.Enabled) _player.Show(_rows, timeline.Time);
        }

        private void timeline_BarChanged(object sender, EventArgs e)
        {
            ApplyEdit();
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

        private bool HasRow()
        {
            if (timeline.SelectedRow != null) return true;

            SetStatus("타임라인에서 아바타 줄을 고르세요.");
            return false;
        }

        private bool HasMoveBar()
        {
            if (timeline.SelectedBar != null && timeline.SelectedBar.Kind == BarKind.Move) return true;

            SetStatus("경로를 정할 이동 막대를 고르세요.");
            return false;
        }

        private bool Confirm(string message)
        {
            return MessageBox.Show(this, message, "VIZCore3DX.NET", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes;
        }

        private void SetStatus(string message)
        {
            lblStatus.Text = message;
        }

        // 뷰어의 이벤트는 그 알림이 끝난 뒤 화면 스레드에서 처리합니다.
        private void RunOnUi(Action action)
        {
            if (IsDisposed || !IsHandleCreated) return;

            BeginInvoke(new Action(delegate { if (!IsDisposed) action(); }));
        }

        // 지금 할 수 있는 조작만 누를 수 있게 버튼을 맞춥니다.
        private void UpdateButtons()
        {
            bool model = vizcore3dx.Model.IsOpen();
            bool row = model && timeline.SelectedRow != null;
            bool bar = row && timeline.SelectedBar != null;
            bool move = bar && timeline.SelectedBar.Kind == BarKind.Move;
            bool points = move && timeline.SelectedBar.Points.Count > 0;

            btnAddAvatar.Enabled = btnOpenTimeline.Enabled = model;
            btnSaveTimeline.Enabled = _rows.Count > 0;
            btnMoveHome.Enabled = btnRemoveAvatar.Enabled = btnColor.Enabled = txtName.Enabled = row;
            btnAddMove.Enabled = btnAddStay.Enabled = row;
            btnDeleteBar.Enabled = btnCopyBar.Enabled = bar;
            btnPasteBar.Enabled = row && _copied != null;
            btnSpread.Enabled = numGap.Enabled = bar && _rows.Count > 1;

            grpBar.Enabled = bar;
            cmbStartPosture.Enabled = lblStartPosture.Enabled = move;
            btnNormalSpeed.Enabled = points;
            chkPick.Enabled = btnAddHere.Enabled = move;
            btnRemovePoint.Enabled = points && lstPoints.SelectedIndex >= 0;
            btnClearPoints.Enabled = btnTrace.Enabled = points;
            btnClearTrace.Enabled = move && IsTraced(timeline.SelectedBar);
            btnTraceAll.Enabled = model && _rows.Any(r => r.Bars.Any(b => b.Route != null));
            btnClearTraceAll.Enabled = model && _rows.Any(r => r.Bars.Any(IsTraced));

            btnPlay.Enabled = btnRewind.Enabled = model && _rows.Count > 0;
            btnPlay.Text = tmrPlay.Enabled ? "일시정지" : "재생";
        }

        // 걷기 동작과 자세가 있는 프리셋을 준비합니다. 없으면 기본 제공 모델로 만들어 저장합니다.
        private bool EnsurePreset()
        {
            if (vizcore3dx.Avatar.Presets.Any(p => p.Name == PresetName)) return true;

            try
            {
                if (vizcore3dx.Avatar.Library.Count == 0) vizcore3dx.Avatar.ImportBuiltInModels();
                VIZCore3DX.NET.Data.AvatarPresetItem preset = vizcore3dx.Avatar.CreatePreset(PresetName, "Worker (M)");
                if (preset != null)
                {
                    vizcore3dx.Avatar.FillEmptyKeySlots(preset);
                    vizcore3dx.Avatar.SavePreset(preset);
                    return true;
                }
                SetStatus("아바타 프리셋을 만들지 못했습니다.");
            }
            catch (Exception ex)
            {
                // 프리셋 파일이 손상되었거나 라이브러리 폴더에 쓸 수 없는 경우입니다.
                SetStatus("아바타 프리셋을 만들지 못했습니다 : " + ex.Message);
            }
            return false;
        }

        // 뷰어(리본 목록·3D 화면)에서 아바타를 고르면 그 줄을 고릅니다.
        private void SelectFromViewer()
        {
            List<int> selected = vizcore3dx.Avatar.SelectedIDs.ToList();
            if (_tracing || selected.Count != 1 || (timeline.SelectedRow != null && timeline.SelectedRow.AvatarId == selected[0])) return;

            TimelineRow row = _rows.FirstOrDefault(r => r.AvatarId == selected[0]);
            if (row != null) timeline.Select(row, null);
        }

        // 타임라인에서 고른 아바타를 뷰어에서도 고릅니다. 이미 골라져 있으면 그대로 둡니다.
        private void SelectInViewer()
        {
            if (timeline.SelectedRow == null) return;

            int id = timeline.SelectedRow.AvatarId;
            List<int> selected = vizcore3dx.Avatar.SelectedIDs.ToList();
            if (selected.Count != 1 || selected[0] != id) vizcore3dx.Avatar.SelectOnly(new[] { id });
        }

        // 뷰어의 아바타 목록에 맞춰 줄을 만들고 지웁니다. 재생 중에도 자주 불리므로 바뀐 것이 없으면 바로 끝냅니다.
        private void SyncRows()
        {
            if (_loading) return;

            List<VIZCore3DX.NET.Data.AvatarItem> avatars = vizcore3dx.Avatar.Avatars;
            List<VIZCore3DX.NET.Data.AvatarItem> added = avatars.Where(a => _rows.All(r => r.AvatarId != a.ID)).ToList();
            int removed = _rows.RemoveAll(r => avatars.All(a => a.ID != r.AvatarId));
            if (added.Count == 0 && removed == 0) return;

            foreach (VIZCore3DX.NET.Data.AvatarItem avatar in added) AddRow(avatar);
            if (removed > 0) _player.Forget();
            timeline.RefreshRows();
            if (added.Count > 0) timeline.Select(_rows[_rows.Count - 1], null);
            ShowSelection();
        }

        // 아바타의 지금 자리가 0초의 자리인 줄을 만듭니다.
        private void AddRow(VIZCore3DX.NET.Data.AvatarItem avatar)
        {
            int number = 1;
            while (_rows.Any(r => r.Name == "작업자 " + number)) number++;

            TimelineRow row = new TimelineRow
            {
                AvatarId = avatar.ID,
                Preset = avatar.PresetName,
                Name = "작업자 " + number,
                Color = RowColors[(number - 1) % RowColors.Length],
                Home = new VIZCore3DX.NET.Data.Vector3D(avatar.Position),
                HomeHeading = avatar.HeadingDegrees
            };
            vizcore3dx.Avatar.SetName(avatar.ID, row.Name);
            _rows.Add(row);
        }

        // 파일에서 읽은 줄마다 아바타를 놓습니다.
        private void PlaceRows(List<TimelineRow> loaded)
        {
            if (!EnsurePreset()) return;

            StopPlay();
            EndPicking();
            _loading = true;
            try
            {
                vizcore3dx.Avatar.ExitAvatarMode();
                vizcore3dx.Avatar.Clear();
                _player.Forget();
                _rows.Clear();
                foreach (TimelineRow row in loaded) PlaceRow(row);
            }
            finally
            {
                _loading = false;
            }

            timeline.Time = 0;
            LoadRule();
            ApplyEdit();
            timeline.FitAll();
            SetStatus(string.Format("아바타 {0} 명의 타임라인을 열었습니다.", _rows.Count));
        }

        // 파일의 막대에 쓴 계산 기준을 화면에 채웁니다. 막대마다 기준이 다르면 다른 막대에는 다시 반영해야 한다고 표시됩니다.
        private void LoadRule()
        {
            List<TimelineBar> traced = _rows.SelectMany(r => r.Bars).Where(b => b.Walked != null).ToList();
            TimelineBar rule = traced.FirstOrDefault(b => b.TracedClimb + b.TracedSlope > 0);
            if (rule != null)
            {
                numClimb.Value = Math.Max(numClimb.Minimum, Math.Min(numClimb.Maximum, (decimal)rule.TracedClimb));
                numSlope.Value = Math.Max(numSlope.Minimum, Math.Min(numSlope.Maximum, (decimal)rule.TracedSlope));
            }
            TimelineBar blocked = traced.FirstOrDefault(b => b.Blocked.Count > 0);
            if (blocked != null) (blocked.StoppedAt >= 0 ? radStop : radPass).Checked = true;
        }

        // 저장할 때의 프리셋으로 놓습니다. 이 PC 에 없는 프리셋이면 이 예제의 프리셋을 씁니다.
        private void PlaceRow(TimelineRow row)
        {
            if (vizcore3dx.Avatar.Presets.All(p => p.Name != row.Preset)) row.Preset = PresetName;
            row.AvatarId = vizcore3dx.Avatar.Place(row.Preset, row.Home, row.HomeHeading);
            if (row.AvatarId == 0) return;

            vizcore3dx.Avatar.SetName(row.AvatarId, row.Name);
            _rows.Add(row);
        }

        // 모델이 바뀌면 재생을 끝내고 줄을 지금 아바타에 맞춥니다.
        private void ResetTimeline()
        {
            StopPlay();
            EndPicking();
            timeline.Time = 0;
            SyncRows();
            ShowSelection();
            SetStatus(vizcore3dx.Model.IsOpen() ? "모델을 열었습니다. [아바타 추가]로 아바타를 놓아 주세요." : "모델을 열어 주세요.");
        }

        // 고른 줄에 막대를 놓고, 놓은 막대를 고릅니다.
        private void AddBar(TimelineBar bar)
        {
            if (!IsModelOpened() || !HasRow()) return;

            TimelineRow row = timeline.SelectedRow;
            bar.Start = row.FreeStart(bar.Start, bar.Duration);
            row.Bars.Add(bar);
            row.Rebuild();
            timeline.Select(row, bar);
            ApplyEdit();
            SetStatus(bar.Kind == BarKind.Stay ? "대기 막대를 추가했습니다. 왼쪽에서 자세를 고르세요."
                : bar.Points.Count > 0 ? "막대를 추가했습니다." : "이동 막대를 추가했습니다. [화면에서 찍기]로 지나갈 자리를 정하세요.");
        }

        private void AddPoint(VIZCore3DX.NET.Data.Vector3D point)
        {
            timeline.SelectedBar.Points.Add(new VIZCore3DX.NET.Data.Vector3D(point));
            OnPointsChanged();
            SetStatus(string.Format("경유점 {0} 을 추가했습니다.", timeline.SelectedBar.Points.Count));
        }

        // 경유점이 바뀌면 미리 구한 자리를 버리고, [보통 속도로 길이 맞춤]이 켜져 있으면 막대 길이도 맞춥니다.
        private void OnPointsChanged()
        {
            TimelineBar bar = timeline.SelectedBar;
            bar.OutdateWalked();
            timeline.SelectedRow.Rebuild();
            if (chkAutoTime.Checked && bar.Route != null) FitDuration(timeline.SelectedRow, bar);
            ApplyEdit();
        }

        private static void FitDuration(TimelineRow row, TimelineBar bar)
        {
            double speed = bar.Posture != null ? PostureSpeed : NormalSpeed;
            bar.Duration = Math.Max(TimelineControl.MinDuration, Math.Round(bar.Length / speed, 1));
            row.PushFollowing(bar);
        }

        // 줄·막대를 바꾼 뒤 길을 다시 계산하고 타임라인·패널·3D 화면을 맞춥니다. 재생 중이면 바뀐 자리에서 이어집니다.
        private void ApplyEdit()
        {
            foreach (TimelineRow row in _rows) row.Rebuild();
            timeline.RefreshRows();
            ShowSelection();
            if (vizcore3dx.Model.IsOpen()) _player.Show(_rows, timeline.Time);
        }

        // 고른 줄·막대를 왼쪽 패널과 3D 화면에 보여 줍니다.
        private void ShowSelection()
        {
            TimelineRow row = timeline.SelectedRow;
            string name = row != null ? row.Name : "";
            _syncing = true;
            if (txtName.Text != name) txtName.Text = name;
            btnColor.BackColor = row != null ? row.Color : SystemColors.Control;
            _syncing = false;

            ShowTitles();
            ShowBar();
            ShowPoints();
            ShowTrace();
            ShowPaths();
            UpdateButtons();
            ShowTime();
        }

        // 상자 제목에 무엇을 바꾸는 상자인지 적습니다. (2번은 고른 아바타, 3·4번은 고른 막대)
        private void ShowTitles()
        {
            TimelineRow row = timeline.SelectedRow;
            TimelineBar bar = timeline.SelectedBar;
            string name = row == null ? "" : row.Name.Replace("&", "&&");
            string target = bar == null ? "막대를 고르세요" : string.Format("{0}의 {1}번째 막대", name, row.Bars.IndexOf(bar) + 1);
            grpAvatar.Text = "2. 아바타 — " + (row == null ? "타임라인에서 줄을 고르세요" : "고른 아바타 : " + name);
            grpBar.Text = string.Format("3. 고른 {0} — {1}", bar == null ? "막대" : bar.Kind == BarKind.Move ? "이동 막대" : "대기 막대", target);
            grpPath.Text = "4. 경유점 — " + (bar != null && bar.Kind == BarKind.Stay ? "대기 막대에는 없음" : target);
        }

        // 고른 막대의 종류에 맞춰 자세 목록과 시각을 채웁니다.
        private void ShowBar()
        {
            TimelineBar bar = timeline.SelectedBar;
            bool move = bar != null && bar.Kind == BarKind.Move;
            lblPosture.Text = bar == null || move ? "이동 자세" : "대기 자세";
            _syncing = true;
            FillPostures(cmbStartPosture, "서기", PostureNames(false), move ? bar.StartPosture : null);
            FillPostures(cmbPosture, bar == null || move ? "걷기" : "서기", PostureNames(move), bar != null ? bar.Posture : null);
            _syncing = false;
            ShowBarTime();
        }

        // 고른 막대의 시작·길이와 이동 속도를 채웁니다.
        private void ShowBarTime()
        {
            TimelineBar bar = timeline.SelectedBar;
            lblSpeed.Text = "";
            if (bar == null) return;

            _syncing = true;
            numStart.Value = Math.Min(numStart.Maximum, (decimal)bar.Start);
            numDuration.Value = Math.Max(numDuration.Minimum, Math.Min(numDuration.Maximum, (decimal)bar.Duration));
            _syncing = false;
            if (bar.Route == null) return;

            bool fast = TimelineControl.IsTooFast(bar);
            lblSpeed.ForeColor = fast ? Color.Red : SystemColors.ControlText;
            lblSpeed.Text = string.Format("{0:0.0} m · {1:0.0} m/s{2}", bar.Route.Length / 1000, bar.Speed / 1000, fast ? " (너무 빠름)" : "");
        }

        private static void FillPostures(ComboBox combo, string none, List<string> names, string selected)
        {
            if (selected != null && !names.Contains(selected)) names.Add(selected);
            combo.Items.Clear();
            combo.Items.Add(none);
            combo.Items.AddRange(names.ToArray());
            combo.SelectedIndex = selected != null ? names.IndexOf(selected) + 1 : 0;
        }

        // 고른 아바타의 자세 이름들. movable 이면 이동 동작이 있는 자세만 돌려줍니다. (없는 자세는 이동을 시작하면 풀립니다)
        private List<string> PostureNames(bool movable)
        {
            if (timeline.SelectedBar == null) return new List<string>();

            VIZCore3DX.NET.Data.AvatarItem avatar = vizcore3dx.Avatar.Find(timeline.SelectedRow.AvatarId);
            VIZCore3DX.NET.Data.AvatarPresetItem preset = avatar == null ? null : vizcore3dx.Avatar.Presets.FirstOrDefault(p => p.Name == avatar.PresetName);
            if (preset == null) return new List<string>();
            return preset.Postures.Where(p => !movable || !string.IsNullOrEmpty(p.MoveMotionName)).Select(p => p.Name).ToList();
        }

        private void ShowPoints()
        {
            TimelineBar bar = timeline.SelectedBar;
            int index = lstPoints.SelectedIndex;
            _syncing = true;
            lstPoints.BeginUpdate();
            lstPoints.Items.Clear();
            for (int i = 0; bar != null && i < bar.Points.Count; i++)
                lstPoints.Items.Add(string.Format("{0} : ({1:0}, {2:0}, {3:0})", i + 1, bar.Points[i].X, bar.Points[i].Y, bar.Points[i].Z));
            if (index < lstPoints.Items.Count) lstPoints.SelectedIndex = index;
            lstPoints.EndUpdate();
            _syncing = false;
        }

        private static bool IsTraced(TimelineBar bar)
        {
            return bar.Walked != null || bar.NeedsTrace;
        }

        // 반영한 뒤 경로나 기준이 바뀌었는지. 기준이 적히지 않은 파일의 막대는 경로만 봅니다.
        private bool IsOutdated(TimelineBar bar)
        {
            if (bar.Blocked.Count > 0 && bar.StoppedAt >= 0 != radStop.Checked) return true;
            return bar.NeedsTrace || (bar.Walked != null && bar.TracedClimb + bar.TracedSlope > 0
                && (bar.TracedClimb != (double)numClimb.Value || bar.TracedSlope != (double)numSlope.Value));
        }

        // 충돌 반영 상태를 고른 막대와 모든 막대로 나눠 보여 줍니다.
        private void ShowTrace()
        {
            TimelineBar bar = timeline.SelectedBar;
            bool old = bar != null && IsOutdated(bar);
            lblTrace.ForeColor = old ? Color.Red : SystemColors.ControlText;
            lblTrace.Text = "고른 막대 : " + (bar == null ? "-" : DescribeTrace(bar, old));

            List<TimelineBar> moves = _rows.SelectMany(r => r.Bars).Where(b => b.Route != null).ToList();
            int outdated = moves.Count(IsOutdated);
            lblTraceAll.ForeColor = outdated > 0 ? Color.Red : SystemColors.ControlText;
            lblTraceAll.Text = string.Format("모든 막대 : 이동 막대 {0}개 중 {1}개 반영됨{2}", moves.Count, moves.Count(b => b.Walked != null && !IsOutdated(b)),
                outdated > 0 ? string.Format(" · {0}개 다시 필요", outdated) : "");
        }

        private static string DescribeTrace(TimelineBar bar, bool outdated)
        {
            if (bar.Kind == BarKind.Stay) return "대기 막대는 해당 없음";
            if (bar.NeedsTrace) return "경로가 바뀜 · 다시 반영 필요";
            if (outdated) return "계산 기준이 바뀜 · 다시 반영 필요";
            if (bar.Walked == null) return "반영 안 함 (경유점을 곧게 이음)";
            if (bar.StoppedAt >= 0) return string.Format("반영됨 · 경유점 {0} 앞에서 막혀 멈춤", bar.StoppedAt + 1);
            return bar.Blocked.Count == 0 ? "반영됨 · 막힌 곳 없음" : string.Format("반영됨 · 막힌 {0}곳은 곧게 통과", bar.Blocked.Count);
        }

        // 재생 위치를 숫자로 보여 주고, 막대를 추가하면 어디에 놓이는지 적습니다.
        private void ShowTime()
        {
            lblTime.Text = string.Format("{0:0.0} / {1:0.0}초", timeline.Time, timeline.End);
            lblAddGroup.Text = timeline.SelectedRow == null ? "막대 추가 — 아바타 줄을 고르세요"
                : string.Format("막대 추가 — {0}의 {1:0.0}초에", timeline.SelectedRow.Name.Replace("&", "&&"), timeline.Time);
        }

        // 모든 아바타의 경로를 그 색으로 그립니다. 고른 막대는 굵게, 고른 경유점과 막힌 곳에는 표식을 띄웁니다.
        private void ShowPaths()
        {
            if (!vizcore3dx.Model.IsOpen()) return;

            vizcore3dx.View.Effect.ClearPathLines(EffectGroup);
            vizcore3dx.View.Effect.ClearMarkers(EffectGroup);
            if (!chkShowPath.Checked) return;

            foreach (TimelineRow row in _rows)
                foreach (TimelineBar bar in row.Bars.Where(b => b.Route != null))
                {
                    ShowPath(bar.Route, row.Color, bar == timeline.SelectedBar);
                    foreach (VIZCore3DX.NET.Data.Vector3D point in bar.Blocked) ShowMarker(point, VIZCore3DX.NET.Data.MarkerIcon.Warning, bar.StoppedAt >= 0 ? "막혀 멈춤" : "막힘 통과");
                }

            int index = lstPoints.SelectedIndex;
            if (timeline.SelectedBar != null && index >= 0 && index < timeline.SelectedBar.Points.Count)
                ShowMarker(timeline.SelectedBar.Points[index], VIZCore3DX.NET.Data.MarkerIcon.Information, (index + 1).ToString());
        }

        private void ShowPath(Route route, Color color, bool selected)
        {
            VIZCore3DX.NET.Data.PathLineOptions options = new VIZCore3DX.NET.Data.PathLineOptions();
            options.Color = color;
            options.LineWidth = selected ? 6f : 2.5f;
            options.AlwaysOnTop = true;
            options.Group = EffectGroup;
            vizcore3dx.View.Effect.AddPathLine(route.Points, options);
        }

        private void ShowMarker(VIZCore3DX.NET.Data.Vector3D point, VIZCore3DX.NET.Data.MarkerIcon icon, string label)
        {
            VIZCore3DX.NET.Data.MarkerOptions options = new VIZCore3DX.NET.Data.MarkerOptions();
            options.AlwaysOnTop = true;
            options.Label = label;
            options.Group = EffectGroup;
            vizcore3dx.View.Effect.AddMarker(point, icon, options);
        }

        // 고른 아바타를 화면 클릭으로 옮기기 시작합니다. 클릭한 자리는 OnPicking 에서 받습니다.
        private void BeginPick(PickMode mode)
        {
            StopPlay();
            if (vizcore3dx.Avatar.IsPicking) vizcore3dx.Avatar.CancelPicking();
            vizcore3dx.Avatar.ExitAvatarMode();
            _pickMode = mode;
            vizcore3dx.Avatar.BeginRelocatePicking(timeline.SelectedRow.AvatarId);
        }

        private void EndPicking()
        {
            _pickMode = PickMode.None;
            SetPickButton(false);
            if (vizcore3dx.Model.IsOpen() && vizcore3dx.Avatar.IsPicking) vizcore3dx.Avatar.CancelPicking();
        }

        private void SetPickButton(bool on)
        {
            _syncing = true;
            chkPick.Checked = on;
            _syncing = false;
        }

        // 화면 클릭 결과 : 새로 놓은 아바타는 SyncRows 가 줄로 만들고, 옮긴 자리는 경유점이나 시작 자리로 씁니다.
        private void OnPicking(VIZCore3DX.NET.Data.AvatarPickingStage stage, int avatarId, bool placed)
        {
            // 다른 찍기를 시작하느라 취소된 알림은 넘깁니다.
            if (stage == VIZCore3DX.NET.Data.AvatarPickingStage.Cancelled && !vizcore3dx.Avatar.IsPicking)
            {
                bool wasPicking = _pickMode != PickMode.None;
                EndPicking();
                if (wasPicking) SetStatus("화면 클릭을 끝냈습니다.");
            }
            if (stage != VIZCore3DX.NET.Data.AvatarPickingStage.Completed) return;

            if (placed)
            {
                SetStatus("아바타를 놓았습니다. 줄의 빈 곳을 더블클릭하거나 [+ 이동 막대]로 막대를 추가하세요.");
                return;
            }

            VIZCore3DX.NET.Data.AvatarItem avatar = vizcore3dx.Avatar.Find(avatarId);
            if (avatar != null && timeline.SelectedRow != null && timeline.SelectedRow.AvatarId == avatarId) UsePicked(avatar.Position);
        }

        // 클릭한 자리를 지금 찍는 용도에 씁니다. 경유점은 이어서 찍습니다.
        private void UsePicked(VIZCore3DX.NET.Data.Vector3D position)
        {
            if (_pickMode == PickMode.Points)
            {
                AddPoint(position);
                BeginPick(PickMode.Points);
            }
            else if (_pickMode == PickMode.Home)
            {
                _pickMode = PickMode.None;
                timeline.SelectedRow.Home = new VIZCore3DX.NET.Data.Vector3D(position);
                ApplyEdit();
                SetStatus("시작 자리를 옮겼습니다.");
            }
        }

        private void RestartClock(double time)
        {
            _playFrom = time;
            _lastTick = 0;
            _clock.Restart();
        }

        // 재생을 멈추고 모든 아바타를 지금 재생 위치의 자리에 세웁니다.
        private void StopPlay()
        {
            if (!tmrPlay.Enabled) return;

            tmrPlay.Stop();
            _clock.Stop();
            if (vizcore3dx.Model.IsOpen())
            {
                _player.Show(_rows, timeline.Time);
                ApplyFollow();
            }
            UpdateButtons();
        }

        // 끝까지 재생하면 멈추고, [반복]이 켜져 있으면 처음부터 다시 재생합니다.
        private void FinishPlay()
        {
            // 재생 중에 막대를 모두 지웠으면 반복하지 않습니다.
            bool loop = chkLoop.Checked && timeline.End > 0;
            timeline.Time = loop ? 0 : timeline.End;
            timeline.ScrollToTime();
            ShowTime();
            if (loop)
            {
                _player.Show(_rows, 0);
                RestartClock(0);
                return;
            }

            StopPlay();
            SetStatus("재생이 끝났습니다.");
        }

        private void ApplyFollow()
        {
            if (chkFollow.Checked && tmrPlay.Enabled && timeline.SelectedRow != null)
                vizcore3dx.Avatar.Follow(timeline.SelectedRow.AvatarId, VIZCore3DX.NET.Data.AvatarViewpoint.ThirdPerson);
            else if (vizcore3dx.Avatar.FollowingAvatarID != 0)
                vizcore3dx.Avatar.ClearFollow();
        }

        // 막대들의 걷는 자리를 계산합니다. 계산하는 동안에는 조작 패널과 타임라인을 잠급니다.
        // 오를 수 있는 턱·경사는 다른 프로그램과 같이 쓰는 설정이라, 계산하는 동안만 바꾸고 되돌립니다.
        private async Task TraceBars(List<TimelineBar> bars)
        {
            if (_tracing) return;
            StopPlay();
            EndPicking();
            vizcore3dx.Avatar.ExitAvatarMode();
            VIZCore3DX.NET.Data.AvatarStyle style = vizcore3dx.Avatar.Style;
            _savedClimb = style.MaxClimbHeight;
            _savedSlope = style.MaxSlopeAngleDegrees;
            SetTracing(true);
            try
            {
                SetWalkRule((double)numClimb.Value, (double)numSlope.Value);
                int blocked = await TraceEach(bars);
                if (blocked >= 0) SetStatus("충돌을 반영했습니다. " + DescribeBlocked(blocked));
            }
            catch (Exception ex)
            {
                if (!IsDisposed) SetStatus("충돌을 반영하지 못했습니다 : " + ex.Message);
            }
            finally
            {
                if (!IsDisposed)
                {
                    SetWalkRule(_savedClimb, _savedSlope);
                    SetTracing(false);
                    ApplyEdit();
                }
            }
        }

        private string DescribeBlocked(int count)
        {
            if (count == 0) return "막힌 곳이 없습니다.";
            return string.Format(radStop.Checked ? "막대 {0} 개는 막힌 자리에서 멈춥니다." : "막힌 {0} 곳은 곧게 지나갑니다.", count);
        }

        private void SetTracing(bool on)
        {
            _tracing = on;
            splitContainer1.Panel1.Enabled = splitContainer2.Panel2.Enabled = !on;

            // 흐르는 경로선이 떠 있으면 화면을 계속 다시 그려 계산이 오래 걸리므로, 계산하는 동안은 지웁니다.
            if (on) vizcore3dx.View.Effect.ClearPathLines(EffectGroup);
        }

        // 뷰어는 한 번에 한 아바타만 계산하므로 막대를 하나씩 기다립니다. 막힌 곳의 수를, 그만두게 되면 -1 을 돌려줍니다.
        private async Task<int> TraceEach(List<TimelineBar> bars)
        {
            int blocked = 0;
            foreach (TimelineRow row in _rows.ToList())
                foreach (TimelineBar bar in row.Bars.Where(b => b.Route != null && bars.Contains(b)).ToList())
                {
                    SetStatus(string.Format("{0} 의 걷는 자리를 계산하는 중입니다...", row.Name));
                    if (!await TraceBar(row, bar)) return -1;
                    blocked += bar.Blocked.Count;
                }
            return blocked;
        }

        // 경유점 사이를 한 구간씩 계산합니다. 막히면 고른 방식에 따라 다음 경유점까지 충돌 없이 곧게 잇고 다음 구간부터 다시 충돌을 보거나, 그 자리에서 멈춥니다.
        private async Task<bool> TraceBar(TimelineRow row, TimelineBar bar)
        {
            VIZCore3DX.NET.Data.Vector3D from = bar.Entry;
            List<VIZCore3DX.NET.Data.Vector3D> walked = new List<VIZCore3DX.NET.Data.Vector3D> { from };
            List<VIZCore3DX.NET.Data.Vector3D> blocked = new List<VIZCore3DX.NET.Data.Vector3D>();
            int stoppedAt = -1;
            for (int i = 0; i < bar.Points.Count && stoppedAt < 0; i++)
            {
                VIZCore3DX.NET.Data.Vector3D to = bar.Points[i];
                List<VIZCore3DX.NET.Data.Vector3D> path = await TraceLeg(row, from, to);
                if (path == null) return false;

                // 계산은 경유점의 높이를 보지 않으므로, 다른 층에서 끝난 것도 막힌 것으로 봅니다.
                walked.AddRange(path);
                VIZCore3DX.NET.Data.Vector3D last = walked[walked.Count - 1];
                bool reached = Route.Flat(last, to) < 500 && Math.Abs(last.Z - to.Z) < 500;
                if (!reached) blocked.Add(last);
                if (!reached && radStop.Checked) stoppedAt = i;

                // 닿았으면 실제로 선 자리에서 이어 걷습니다. 찍은 자리로 옮기면 좁은 통로에서 난간에 낄 수 있습니다.
                if (stoppedAt < 0 && (!reached || i == bar.Points.Count - 1) && Route.Distance(last, to) > 1) walked.Add(to);
                from = reached ? last : to;
            }

            KeepWalked(bar, walked, blocked, stoppedAt);

            // 멈춘 자리가 뒤 막대의 출발 자리가 되므로 바로 이어 줍니다.
            row.Rebuild();
            return true;
        }

        // 계산한 자리를 그때의 기준과 함께 막대에 담습니다.
        private void KeepWalked(TimelineBar bar, List<VIZCore3DX.NET.Data.Vector3D> walked, List<VIZCore3DX.NET.Data.Vector3D> blocked, int stoppedAt)
        {
            // 한 걸음도 못 갔으면 출발 자리에 서 있는 길로 둡니다.
            if (walked.Count == 1) walked.Add(walked[0]);
            bar.Walked = walked;
            bar.Blocked = blocked;
            bar.StoppedAt = stoppedAt;
            bar.NeedsTrace = false;
            bar.TracedClimb = (double)numClimb.Value;
            bar.TracedSlope = (double)numSlope.Value;
        }

        // 한 구간을 걷는 자리들 (출발 자리는 뺌). 출발 자리가 난간 등에 끼어 한 걸음도 못 가면 옆으로 조금 비켜서 다시 해 봅니다.
        // 계산하는 동안 모델이나 창이 닫혔으면 null 을 돌려줍니다.
        private async Task<List<VIZCore3DX.NET.Data.Vector3D>> TraceLeg(TimelineRow row, VIZCore3DX.NET.Data.Vector3D from, VIZCore3DX.NET.Data.Vector3D to)
        {
            int model = _modelNumber;
            foreach (float side in new[] { 0f, 100f, -100f, 200f, -200f })
            {
                vizcore3dx.Avatar.SetPosition(row.AvatarId, Route.Beside(from, to, side));
                List<VIZCore3DX.NET.Data.Vector3D> path = await vizcore3dx.Avatar.TraceWalkAsync(row.AvatarId, new List<VIZCore3DX.NET.Data.Vector3D> { to }, 300);
                if (IsDisposed || model != _modelNumber || !vizcore3dx.Model.IsOpen()) return null;

                // 막혀도 출발 자리는 들어 있습니다. 비어 있으면 아바타가 지워졌거나 뷰어가 계산하지 못한 것입니다.
                if (path.Count == 0) throw new InvalidOperationException(row.Name + " 의 걷는 자리를 계산하지 못했습니다.");
                if (path.Count == 1) continue;

                // 경유점에 닿은 뒤 그 둘레를 맴도는 걸음은 버립니다.
                int arrived = path.FindIndex(p => Route.Flat(p, to) < 150 && Math.Abs(p.Z - to.Z) < 500);
                return path.GetRange(1, (arrived > 0 ? arrived : path.Count - 1));
            }
            return new List<VIZCore3DX.NET.Data.Vector3D>();
        }

        private void SetWalkRule(double climbHeight, double slopeAngle)
        {
            VIZCore3DX.NET.Data.AvatarStyle style = vizcore3dx.Avatar.Style;
            style.MaxClimbHeight = climbHeight;
            style.MaxSlopeAngleDegrees = slopeAngle;
            vizcore3dx.Avatar.SetStyle(style);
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
