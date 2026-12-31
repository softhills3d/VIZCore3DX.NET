using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Windows.Forms;

namespace VIZCore3DX.NET.AvatarPath2
{
    // 아바타마다 한 줄, 동작마다 막대 하나를 보여 주고 마우스로 편집하는 컨트롤입니다.
    //   - 막대 끌기 : 시작 시각 / 막대 양 끝 끌기 : 길이 / 눈금 끌기 : 재생 위치
    //   - 끄는 동안 다른 막대의 양 끝과 재생 위치에 달라붙습니다. (Alt 를 누르면 달라붙지 않습니다)
    //   - 빈 곳 더블클릭 : 이동 막대 추가 / Ctrl+휠 : 확대·축소 / Shift+휠 : 좌우로 이동
    // 뷰어를 모르는 순수 WinForms 컨트롤이라 그대로 떼어 쓸 수 있습니다.
    internal class TimelineControl : Control
    {
        private const int HeaderWidth = 130;
        private const int RulerHeight = 24;
        private const int RowHeight = 34;
        private const int GripWidth = 6;
        private const int SnapPixels = 7;

        // 막대의 가장 짧은 길이 (초)
        public const double MinDuration = 0.5;

        private enum DragMode { None, Seek, Move, ResizeStart, ResizeEnd }

        private readonly HScrollBar _hScroll = new HScrollBar();
        private readonly VScrollBar _vScroll = new VScrollBar();
        private readonly ToolTip _toolTip = new ToolTip();

        private List<TimelineRow> _rows = new List<TimelineRow>();
        private TimelineRow _selectedRow;
        private TimelineBar _selectedBar;
        private double _time;
        private double _pixelsPerSecond = 40;

        // 끌기 : 누른 곳, 끌기 시작할 때의 막대
        private DragMode _drag;
        private bool _dragged;
        private double _dragOffset, _dragStart, _dragEnd;
        private TimelineBar _hintBar;

        public TimelineControl()
        {
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.UserPaint | ControlStyles.ResizeRedraw | ControlStyles.Selectable, true);
            BackColor = Color.White;
            _hScroll.Scroll += delegate { Invalidate(); };
            _vScroll.Scroll += delegate { Invalidate(); };
            Controls.Add(_hScroll);
            Controls.Add(_vScroll);
        }

        // 고른 줄·막대가 바뀜
        public event EventHandler SelectionChanged;

        // 사용자가 재생 위치를 옮김
        public event EventHandler TimeChanged;

        // 막대를 끄는 중 / 다 끌어 놓음
        public event EventHandler BarChanging;
        public event EventHandler BarChanged;

        // 막대가 없는 곳을 더블클릭함 (고른 줄에, 인자의 시각)
        public event Action<double> EmptyDoubleClick;

        // Delete, Ctrl+C, Ctrl+V
        public event EventHandler DeleteRequested;
        public event EventHandler CopyRequested;
        public event EventHandler PasteRequested;

        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public List<TimelineRow> Rows
        {
            get { return _rows; }
            set { _rows = value ?? new List<TimelineRow>(); RefreshRows(); }
        }

        public TimelineRow SelectedRow { get { return _selectedRow; } }

        public TimelineBar SelectedBar { get { return _selectedBar; } }

        // 재생 위치 (초)
        [Browsable(false), DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public double Time
        {
            get { return _time; }
            set
            {
                _time = Math.Max(0, value);
                Invalidate();
            }
        }

        // 막대가 끝나는 가장 늦은 시각 (초)
        public double End { get { return _rows.Count > 0 ? _rows.Max(r => r.End) : 0; } }

        public void Select(TimelineRow row, TimelineBar bar)
        {
            if (_selectedRow == row && _selectedBar == bar) return;

            // 끌던 막대가 지워지거나 선택이 바뀌면 끌기도 끝냅니다.
            if (_drag != DragMode.Seek) _drag = DragMode.None;
            _selectedRow = row;
            _selectedBar = bar;
            Invalidate();
            if (SelectionChanged != null) SelectionChanged(this, EventArgs.Empty);
        }

        // 줄·막대를 밖에서 바꾼 뒤 부릅니다. 없어진 줄·막대는 선택에서 뺍니다.
        public void RefreshRows()
        {
            TimelineRow row = _rows.Contains(_selectedRow) ? _selectedRow : null;
            Select(row, row != null && row.Bars.Contains(_selectedBar) ? _selectedBar : null);
            UpdateScroll();
            Invalidate();
        }

        // 모든 막대가 보이게 배율을 맞춥니다.
        public void FitAll()
        {
            _pixelsPerSecond = ClampScale((LaneWidth - 30) / Math.Max(5, End));
            _hScroll.Value = 0;
            UpdateScroll();
            Invalidate();
        }

        // 재생 위치가 화면 밖으로 나가면 따라갑니다.
        public void ScrollToTime()
        {
            int x = TimeToX(_time);
            if (x >= HeaderWidth && x <= HeaderWidth + LaneWidth - 20) return;

            SetScroll(_hScroll, (int)(_time * _pixelsPerSecond) - 40);
            Invalidate();
        }

        #region 좌표
        private int LaneWidth { get { return Math.Max(1, Width - HeaderWidth - _vScroll.Width); } }

        private int TimeToX(double time)
        {
            return HeaderWidth + (int)Math.Round(time * _pixelsPerSecond) - _hScroll.Value;
        }

        private double XToTime(int x)
        {
            return Math.Max(0, (x - HeaderWidth + _hScroll.Value) / _pixelsPerSecond);
        }

        private int RowTop(int index)
        {
            return RulerHeight + index * RowHeight - _vScroll.Value;
        }

        private TimelineRow RowAt(int y)
        {
            if (y < RulerHeight) return null;
            int index = (y - RulerHeight + _vScroll.Value) / RowHeight;
            return index >= 0 && index < _rows.Count ? _rows[index] : null;
        }

        private Rectangle BarBounds(TimelineRow row, TimelineBar bar)
        {
            int left = TimeToX(bar.Start);
            return new Rectangle(left, RowTop(_rows.IndexOf(row)) + 4, Math.Max(4, TimeToX(bar.End) - left), RowHeight - 8);
        }

        private static double ClampScale(double pixelsPerSecond)
        {
            return Math.Max(4, Math.Min(200, pixelsPerSecond));
        }

        private void UpdateScroll()
        {
            int contentWidth = (int)((Math.Max(End, _time) + 10) * _pixelsPerSecond);
            SetRange(_hScroll, contentWidth, LaneWidth);
            SetRange(_vScroll, _rows.Count * RowHeight, Math.Max(1, Height - RulerHeight - _hScroll.Height));
        }

        private static void SetRange(ScrollBar bar, int content, int page)
        {
            bar.Maximum = Math.Max(0, content - 1);
            bar.LargeChange = Math.Max(1, page);
            bar.SmallChange = 20;
            bar.Enabled = content > page;
            SetScroll(bar, bar.Value);
        }

        private static void SetScroll(ScrollBar bar, int value)
        {
            bar.Value = Math.Max(0, Math.Min(value, Math.Max(0, bar.Maximum - bar.LargeChange + 1)));
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            int w = SystemInformation.VerticalScrollBarWidth, h = SystemInformation.HorizontalScrollBarHeight;
            _hScroll.SetBounds(HeaderWidth, Height - h, Math.Max(1, Width - HeaderWidth - w), h);
            _vScroll.SetBounds(Width - w, RulerHeight, w, Math.Max(1, Height - RulerHeight - h));
            UpdateScroll();
        }
        #endregion

        #region 그리기
        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            for (int i = 0; i < _rows.Count; i++)
                if (RowTop(i) + RowHeight > RulerHeight && RowTop(i) < Height) DrawRow(g, i);
            if (_rows.Count == 0)
                DrawText(g, "아바타를 추가하면 여기에 줄이 생깁니다.", new Rectangle(HeaderWidth, RulerHeight, LaneWidth, RowHeight * 2), Color.Gray, TextFormatFlags.HorizontalCenter);

            DrawRuler(g);
            DrawPlayhead(g);
        }

        private void DrawRow(Graphics g, int index)
        {
            TimelineRow row = _rows[index];
            int top = RowTop(index);
            bool selected = row == _selectedRow;

            using (Brush brush = new SolidBrush(selected ? Color.FromArgb(232, 241, 251) : index % 2 == 0 ? Color.White : Color.FromArgb(248, 249, 250)))
                g.FillRectangle(brush, 0, top, Width, RowHeight);

            // 막대가 머리글 칸을 덮지 않게 자릅니다.
            using (Region clip = g.Clip)
            {
                g.SetClip(new Rectangle(HeaderWidth, RulerHeight, LaneWidth, Height), CombineMode.Intersect);
                DrawGridLines(g, top, top + RowHeight);
                foreach (TimelineBar bar in row.Bars) DrawBar(g, row, bar);
                g.Clip = clip;
            }

            using (Brush brush = new SolidBrush(row.Color)) g.FillRectangle(brush, 6, top + 9, 12, RowHeight - 18);
            DrawText(g, row.Name, new Rectangle(24, top, HeaderWidth - 28, RowHeight), Color.Black, TextFormatFlags.Left, selected);
            using (Pen pen = new Pen(Color.FromArgb(222, 226, 230))) g.DrawLine(pen, 0, top + RowHeight - 1, Width, top + RowHeight - 1);
        }

        private void DrawBar(Graphics g, TimelineRow row, TimelineBar bar)
        {
            Rectangle bounds = BarBounds(row, bar);
            bool move = bar.Kind == BarKind.Move;
            bool empty = move && bar.Route == null;

            if (move && bar.StartPosture != null) DrawStartPosture(g, row, bar, bounds);

            Color fill = empty ? Color.FromArgb(241, 243, 245) : move ? row.Color : ControlPaint.LightLight(row.Color);
            using (Brush brush = new SolidBrush(fill)) g.FillRectangle(brush, bounds);

            bool selected = bar == _selectedBar;
            Color edge = selected ? Color.Black : IsTooFast(bar) ? Color.Red : ControlPaint.Dark(row.Color, 0.05f);
            using (Pen pen = new Pen(edge, selected || IsTooFast(bar) ? 2 : 1))
            {
                if (empty) pen.DashStyle = DashStyle.Dash;
                g.DrawRectangle(pen, bounds);
            }

            Color text = !move || empty || fill.GetBrightness() > 0.6f ? Color.Black : Color.White;
            DrawText(g, Describe(bar), Rectangle.Inflate(bounds, -5, 0), text, TextFormatFlags.Left);
        }

        // 이동 막대 앞의 빈 시간에, 기다리는 동안 취할 자세를 옅게 적습니다.
        private void DrawStartPosture(Graphics g, TimelineRow row, TimelineBar bar, Rectangle bounds)
        {
            int index = row.Bars.IndexOf(bar);
            int from = TimeToX(index > 0 ? row.Bars[index - 1].End : 0);
            if (bounds.Left - from < 20) return;

            Rectangle gap = new Rectangle(from + 2, bounds.Top + 3, bounds.Left - from - 4, bounds.Height - 6);
            using (Pen pen = new Pen(row.Color) { DashStyle = DashStyle.Dot }) g.DrawRectangle(pen, gap);
            DrawText(g, bar.StartPosture, Rectangle.Inflate(gap, -3, 0), Color.DimGray, TextFormatFlags.Right);
        }

        // 사람이 걷거나 뛰기 어려운 속도인지. 자세를 유지한 이동은 자세가 풀리지 않는 속도까지만 봅니다.
        public static bool IsTooFast(TimelineBar bar)
        {
            return bar.Speed > (bar.Posture != null ? TimelinePlayer.RunThreshold : 5000);
        }

        private static string Describe(TimelineBar bar)
        {
            string posture = bar.Posture != null ? " · " + bar.Posture : "";
            if (bar.Kind == BarKind.Stay) return "대기" + (bar.Posture != null ? posture : " · 서기");
            if (bar.Route == null) return "경로 없음";
            return string.Format("{0:0.0} m/s{1} · {2:0.0} m{3}", bar.Speed / 1000, posture, bar.Route.Length / 1000, DescribeTrace(bar));
        }

        private static string DescribeTrace(TimelineBar bar)
        {
            if (bar.NeedsTrace) return " · 충돌 다시 반영 필요";
            if (bar.Walked == null) return "";
            if (bar.StoppedAt >= 0) return " · 충돌 반영 (막혀 멈춤)";
            return bar.Blocked.Count == 0 ? " · 충돌 반영" : string.Format(" · 충돌 반영 (막힘 {0})", bar.Blocked.Count);
        }

        private void DrawRuler(Graphics g)
        {
            using (Brush brush = new SolidBrush(Color.FromArgb(241, 243, 245))) g.FillRectangle(brush, 0, 0, Width, RulerHeight);
            double step = GridStep();
            for (double t = Math.Floor(XToTime(HeaderWidth) / step) * step; TimeToX(t) < Width; t += step)
            {
                int x = TimeToX(t);
                if (x < HeaderWidth) continue;
                g.DrawLine(Pens.Gray, x, RulerHeight - 6, x, RulerHeight);
                DrawText(g, string.Format(step < 1 ? "{0:0.0}s" : "{0:0}s", t), new Rectangle(x + 2, 0, 50, RulerHeight), Color.DimGray, TextFormatFlags.Left);
            }
            DrawText(g, "아바타", new Rectangle(6, 0, HeaderWidth, RulerHeight), Color.DimGray, TextFormatFlags.Left);
            g.DrawLine(Pens.Silver, 0, RulerHeight - 1, Width, RulerHeight - 1);
            g.DrawLine(Pens.Silver, HeaderWidth - 1, 0, HeaderWidth - 1, Height);
        }

        private void DrawGridLines(Graphics g, int top, int bottom)
        {
            double step = GridStep();
            using (Pen pen = new Pen(Color.FromArgb(233, 236, 239)))
                for (double t = Math.Floor(XToTime(HeaderWidth) / step) * step; TimeToX(t) < Width; t += step)
                    g.DrawLine(pen, TimeToX(t), top, TimeToX(t), bottom);
        }

        // 눈금 간격 (초) : 글자가 겹치지 않는 가장 촘촘한 값
        private double GridStep()
        {
            foreach (double step in new[] { 0.5, 1, 2, 5, 10, 30, 60 })
                if (step * _pixelsPerSecond >= 45) return step;
            return 120;
        }

        private void DrawPlayhead(Graphics g)
        {
            int x = TimeToX(_time);
            if (x < HeaderWidth - 1 || x > Width) return;

            using (Pen pen = new Pen(Color.Crimson, 2)) g.DrawLine(pen, x, 6, x, Height);
            g.FillPolygon(Brushes.Crimson, new[] { new Point(x - 6, 4), new Point(x + 6, 4), new Point(x, 14) });
        }

        private void DrawText(Graphics g, string text, Rectangle bounds, Color color, TextFormatFlags align, bool bold = false)
        {
            const TextFormatFlags Flags = TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.PreserveGraphicsClipping;
            if (bounds.Width < 12) return;
            if (!bold) TextRenderer.DrawText(g, text, Font, bounds, color, Flags | align);
            else using (Font font = new Font(Font, FontStyle.Bold)) TextRenderer.DrawText(g, text, font, bounds, color, Flags | align);
        }
        #endregion

        #region 마우스·키보드
        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            Focus();
            if (e.Button != MouseButtons.Left) return;

            if (e.Y < RulerHeight)
            {
                if (e.X < HeaderWidth) return;
                _drag = DragMode.Seek;
                SeekTo(e.X);
                return;
            }

            TimelineRow row = RowAt(e.Y);
            TimelineBar bar = e.X >= HeaderWidth ? BarAt(row, e.X) : null;
            Select(row, bar);
            if (bar == null) return;

            _drag = DragModeAt(row, bar, e.X);
            _dragged = false;
            _dragStart = bar.Start;
            _dragEnd = bar.End;
            _dragOffset = XToTime(e.X) - bar.Start;
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            // 다른 창이 끼어들어 버튼을 뗀 것을 놓쳤으면 여기서 끌기를 끝냅니다.
            if (_drag != DragMode.None && e.Button != MouseButtons.Left) EndDrag();
            if (_drag == DragMode.Seek) SeekTo(e.X);
            else if (_drag != DragMode.None) DragBar(XToTime(e.X));
            else ShowHint(e.Location);
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            EndDrag();
        }

        private void EndDrag()
        {
            bool changed = _drag != DragMode.None && _drag != DragMode.Seek && _dragged;
            _drag = DragMode.None;
            if (!changed) return;

            UpdateScroll();
            if (BarChanged != null) BarChanged(this, EventArgs.Empty);
        }

        protected override void OnMouseDoubleClick(MouseEventArgs e)
        {
            base.OnMouseDoubleClick(e);
            if (e.X < HeaderWidth || RowAt(e.Y) == null || BarAt(RowAt(e.Y), e.X) != null) return;
            if (EmptyDoubleClick != null) EmptyDoubleClick(Math.Round(XToTime(e.X), 1));
        }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            base.OnMouseWheel(e);
            if ((ModifierKeys & Keys.Control) != 0)
            {
                // 마우스가 가리키는 시각이 제자리에 있게 확대·축소합니다.
                double time = XToTime(e.X);
                _pixelsPerSecond = ClampScale(_pixelsPerSecond * (e.Delta > 0 ? 1.2 : 1 / 1.2));
                UpdateScroll();
                SetScroll(_hScroll, (int)(time * _pixelsPerSecond) - (e.X - HeaderWidth));
            }
            else
            {
                ScrollBar bar = (ModifierKeys & Keys.Shift) != 0 || !_vScroll.Enabled ? (ScrollBar)_hScroll : _vScroll;
                SetScroll(bar, bar.Value - Math.Sign(e.Delta) * 60);
            }
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            EventHandler handler = e.KeyData == Keys.Delete ? DeleteRequested
                : e.KeyData == (Keys.Control | Keys.C) ? CopyRequested
                : e.KeyData == (Keys.Control | Keys.V) ? PasteRequested : null;
            if (handler == null) return;

            e.Handled = true;
            handler(this, EventArgs.Empty);
        }

        private void SeekTo(int x)
        {
            Time = Snap(XToTime(x), null, false);
            if (TimeChanged != null) TimeChanged(this, EventArgs.Empty);
        }

        private TimelineBar BarAt(TimelineRow row, int x)
        {
            if (row == null) return null;
            return row.Bars.FirstOrDefault(b => { Rectangle r = BarBounds(row, b); return x >= r.Left && x <= r.Right; });
        }

        // 막대의 어디를 잡았는지. 짧은 막대도 옮길 수 있게 가운데를 남깁니다.
        private DragMode DragModeAt(TimelineRow row, TimelineBar bar, int x)
        {
            Rectangle bounds = BarBounds(row, bar);
            int grip = Math.Min(GripWidth, bounds.Width / 3);
            if (x <= bounds.Left + grip) return DragMode.ResizeStart;
            return x >= bounds.Right - grip ? DragMode.ResizeEnd : DragMode.Move;
        }

        // 막대를 끕니다. 같은 줄의 앞뒤 막대를 넘지 않습니다.
        private void DragBar(double time)
        {
            TimelineBar bar = _selectedBar;
            int index = _selectedRow.Bars.IndexOf(bar);
            double min = index > 0 ? _selectedRow.Bars[index - 1].End : 0;
            double max = index + 1 < _selectedRow.Bars.Count ? _selectedRow.Bars[index + 1].Start : double.MaxValue;
            double length = _dragEnd - _dragStart;
            double start = _dragStart, end = _dragEnd;

            if (_drag == DragMode.ResizeStart) start = Math.Max(min, Math.Min(Snap(time, bar, true), _dragEnd - MinDuration));
            else if (_drag == DragMode.ResizeEnd) end = Math.Min(max, Math.Max(Snap(time, bar, true), _dragStart + MinDuration));
            else
            {
                // 앞 끝이나 뒤 끝 중 하나라도 달라붙을 곳이 있으면 그쪽에 맞춥니다.
                double raw = time - _dragOffset;
                start = Snap(raw, bar, true);
                if (!IsSnapped(start, bar) && IsSnapped(Snap(raw + length, bar, true), bar)) start = Snap(raw + length, bar, true) - length;
                start = Math.Max(min, Math.Min(start, max - length));
                end = start + length;
            }
            if (Math.Abs(start - bar.Start) < 0.0001 && Math.Abs(end - bar.End) < 0.0001) return;

            _dragged = true;
            bar.Start = start;
            bar.Duration = end - start;
            Invalidate();
            if (BarChanging != null) BarChanging(this, EventArgs.Empty);
        }

        // 가까운 막대 끝·재생 위치에 달라붙이고, 없으면 0.1초 단위로 맞춥니다.
        private double Snap(double time, TimelineBar except, bool toPlayhead)
        {
            if ((ModifierKeys & Keys.Alt) != 0) return Math.Max(0, time);

            double best = SnapPoints(except, toPlayhead).DefaultIfEmpty(-1).OrderBy(p => Math.Abs(p - time)).First();
            if (best >= 0 && Math.Abs(best - time) * _pixelsPerSecond <= SnapPixels) return best;
            return Math.Max(0, Math.Round(time, 1));
        }

        private bool IsSnapped(double time, TimelineBar except)
        {
            return SnapPoints(except, true).Any(p => Math.Abs(p - time) < 0.0001);
        }

        private IEnumerable<double> SnapPoints(TimelineBar except, bool toPlayhead)
        {
            if (toPlayhead) yield return _time;
            foreach (TimelineBar bar in _rows.SelectMany(r => r.Bars))
            {
                if (bar == except) continue;
                yield return bar.Start;
                yield return bar.End;
            }
        }

        // 마우스 아래 막대의 내용을 도움말로 띄우고, 양 끝에서는 커서를 바꿉니다.
        private void ShowHint(Point location)
        {
            TimelineRow row = RowAt(location.Y);
            TimelineBar bar = location.X >= HeaderWidth ? BarAt(row, location.X) : null;
            Cursor = bar != null && DragModeAt(row, bar, location.X) != DragMode.Move ? Cursors.SizeWE : Cursors.Default;
            if (bar == _hintBar) return;

            _hintBar = bar;
            string text = bar == null ? null : string.Format("{0}\r\n{1:0.0} ~ {2:0.0}초 ({3:0.0}초)", Describe(bar), bar.Start, bar.End, bar.Duration);
            if (bar != null && IsTooFast(bar)) text += "\r\n너무 빠릅니다. 막대를 늘리세요.";
            _toolTip.SetToolTip(this, text);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) _toolTip.Dispose();
            base.Dispose(disposing);
        }
        #endregion
    }
}
