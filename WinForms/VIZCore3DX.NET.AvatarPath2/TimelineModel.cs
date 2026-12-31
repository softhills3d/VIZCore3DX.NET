using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Linq;
using System.Xml.Linq;
using VIZCore3DX.NET.Data;

namespace VIZCore3DX.NET.AvatarPath2
{
    // 막대의 종류 : 경로를 따라 이동, 제자리에서 자세 유지
    internal enum BarKind { Move, Stay }

    // 타임라인의 막대 하나. 이동 막대는 정한 시간 동안 경로를 다 걸으므로, 막대를 늘리면 천천히 줄이면 빠르게 걷습니다.
    internal class TimelineBar
    {
        public BarKind Kind;

        // 시작 시각과 길이 (초)
        public double Start;
        public double Duration = 5;

        // 자세 이름 (null 이면 서기 / 걷기)
        //   StartPosture : 이동 막대가 시작되기 전, 기다리는 동안의 자세
        //   Posture      : 이동 막대는 이동하는 동안, 대기 막대는 머무는 동안의 자세
        public string StartPosture;
        public string Posture;

        // 이동 막대의 경유점. 출발 자리는 넣지 않습니다. 앞 막대가 끝난 자리에서 저절로 이어집니다.
        public List<Vector3D> Points = new List<Vector3D>();

        // 충돌을 반영해 미리 구한 자리들 (없으면 null) 과, 걷다가 막힌 곳들
        public List<Vector3D> Walked;
        public List<Vector3D> Blocked = new List<Vector3D>();

        // 막힌 자리에서 멈췄으면 가지 못한 경유점의 번호, 아니면 -1 (막힌 곳은 다음 경유점까지 곧게 지나감)
        public int StoppedAt = -1;

        // 충돌을 반영한 뒤 경로가 바뀌어 다시 계산해야 하는지, 그리고 반영할 때 쓴 기준 (오를 턱 mm·경사 도, 모르면 0)
        public bool NeedsTrace;
        public double TracedClimb, TracedSlope;

        // TimelineRow.Rebuild 가 계산하는 값 : 출발 자리, 걸을 길 (경유점이 없으면 null)
        public Vector3D Entry;
        public Route Route;

        public double End { get { return Start + Duration; } }

        // 막대 길이에 맞춰 걸을 거리 (mm). 막혀서 멈춘 막대도 끝까지 갈 때의 거리로 셈해, 걷는 속도가 달라지지 않게 합니다.
        public double Length
        {
            get
            {
                if (Route == null) return 0;
                double length = Route.Length;
                for (int i = StoppedAt; i >= 0 && i < Points.Count; i++)
                    length += Route.Distance(i == StoppedAt ? Walked[Walked.Count - 1] : Points[i - 1], Points[i]);
                return length;
            }
        }

        // 이동 속도 (mm/초)
        public double Speed { get { return Duration > 0 ? Length / Duration : 0; } }

        // 계산한 값을 뺀 사본. 충돌을 반영한 막대의 사본은 출발 자리가 다르므로 다시 계산해야 합니다.
        public TimelineBar Clone()
        {
            return new TimelineBar { Kind = Kind, Start = Start, Duration = Duration, StartPosture = StartPosture, Posture = Posture, Points = new List<Vector3D>(Points), NeedsTrace = NeedsTrace || Walked != null };
        }

        // 충돌 반영을 풀고 경유점을 곧게 이은 길로 돌립니다.
        public void ClearWalked()
        {
            Walked = null;
            Blocked.Clear();
            StoppedAt = -1;
            NeedsTrace = false;
        }

        // 경로가 바뀌어 미리 구한 자리가 맞지 않습니다. 반영한 적이 있으면 다시 계산해야 한다고 남겨 둡니다.
        public void OutdateWalked()
        {
            bool traced = NeedsTrace || Walked != null;
            ClearWalked();
            NeedsTrace = traced && Points.Count > 0;
        }
    }

    // 어느 시각의 아바타 상태
    internal class Pose
    {
        public Vector3D Position;
        public double Heading;
        public string Posture;

        // 이동 속도 (mm/초). 0 이면 서 있습니다.
        public double Speed;
    }

    // 타임라인의 한 줄 = 아바타 하나
    internal class TimelineRow
    {
        // 제자리에서 돌아서는 속도 (도/초)
        private const double TurnRate = 300;

        public int AvatarId;
        public string Name;
        public Color Color;

        // 아바타를 놓을 때 쓴 프리셋 이름. 파일을 열 때 같은 모습으로 놓습니다.
        public string Preset;

        // 0초에 서 있는 자리와 방향
        public Vector3D Home;
        public double HomeHeading;

        // 시작 시각 순서로 놓인 막대들. 한 줄의 막대는 서로 겹치지 않습니다.
        public readonly List<TimelineBar> Bars = new List<TimelineBar>();

        public double End { get { return Bars.Count > 0 ? Bars.Max(b => b.End) : 0; } }

        // 막대 순서와 길을 다시 계산합니다. 막대·경유점·시작 자리가 바뀌면 부릅니다.
        public void Rebuild()
        {
            Bars.Sort((a, b) => a.Start.CompareTo(b.Start));
            Vector3D at = Home;
            foreach (TimelineBar bar in Bars)
            {
                bar.Entry = at;
                bar.Route = null;
                if (bar.Kind != BarKind.Move || bar.Points.Count == 0) continue;

                // 출발 자리가 달라졌으면 미리 구한 자리들은 더 맞지 않습니다.
                if (bar.Walked != null && Route.Distance(bar.Walked[0], at) > 1) bar.OutdateWalked();

                List<Vector3D> points = bar.Walked;
                if (points == null)
                {
                    points = new List<Vector3D> { at };
                    points.AddRange(bar.Points);
                }
                bar.Route = new Route(points);
                at = bar.StoppedAt >= 0 ? bar.Walked[bar.Walked.Count - 1] : bar.Points[bar.Points.Count - 1];
            }
        }

        // time 초의 위치·방향·자세
        public Pose PoseAt(double time)
        {
            Pose pose = new Pose { Position = Home, Heading = HomeHeading };
            foreach (TimelineBar bar in Bars)
            {
                bool moves = bar.Route != null;
                if (time < bar.Start || (bar.Kind == BarKind.Move && !moves && time < bar.End))
                {
                    pose.Posture = bar.Kind == BarKind.Move ? bar.StartPosture : null;
                    return pose;
                }

                if (moves && time < bar.End) return MovingPose(bar, time - bar.Start, pose.Heading);
                if (moves)
                {
                    pose.Position = bar.Route.PositionAt(bar.Route.Length);
                    if (bar.Route.Length > 1) pose.Heading = bar.Route.HeadingAt(bar.Route.Length);
                }

                // 대기 막대가 마지막이면 끝난 뒤에도 그 자세를 지킵니다.
                pose.Posture = bar.Kind == BarKind.Stay ? bar.Posture : null;
                if (time < bar.End) return pose;
            }
            return pose;
        }

        // 이동 막대가 시작되고 elapsed 초 지난 자리. 처음에는 서 있던 방향에서 길 쪽으로 돌아섭니다. 막혀서 멈춘 막대는 그 자리에 서서 막대가 끝나기를 기다립니다.
        private static Pose MovingPose(TimelineBar bar, double elapsed, double fromHeading)
        {
            double distance = bar.Speed * elapsed;
            double heading = bar.Route.Length > 1 ? bar.Route.HeadingAt(distance) : fromHeading;
            double diff = Route.AngleDiff(fromHeading, heading);
            double turnTime = Math.Abs(diff) / TurnRate;
            if (elapsed < turnTime) heading = fromHeading + diff * (elapsed / turnTime);
            return new Pose { Position = bar.Route.PositionAt(distance), Heading = heading, Posture = bar.Posture, Speed = distance < bar.Route.Length ? bar.Speed : 0 };
        }

        // start 초부터 duration 초 길이의 막대가 들어갈 수 있는 가장 이른 시각
        public double FreeStart(double start, double duration)
        {
            foreach (TimelineBar bar in Bars.OrderBy(b => b.Start))
                if (start < bar.End - 0.001 && start + duration > bar.Start + 0.001) start = bar.End;
            return start;
        }

        // bar 가 늦어지거나 길어져 뒤 막대와 겹치면, 겹친 만큼 뒤 막대들을 밀어 냅니다. 막대의 순서는 바꾸지 않습니다.
        public void PushFollowing(TimelineBar bar)
        {
            for (int i = Bars.IndexOf(bar) + 1; i < Bars.Count; i++)
                if (Bars[i].Start < Bars[i - 1].End) Bars[i].Start = Bars[i - 1].End;
        }
    }

    // 타임라인 파일 (XML). 파일 형식은 이 예제가 정한 것입니다. 숫자는 OS 언어와 관계없이 점 소수점으로 씁니다.
    internal static class TimelineFile
    {
        public static void Save(string path, List<TimelineRow> rows)
        {
            XElement root = new XElement("avatarTimeline", new XAttribute("version", 1));
            foreach (TimelineRow row in rows)
            {
                root.Add(new XElement("avatar",
                    new XAttribute("name", row.Name ?? ""),
                    new XAttribute("preset", row.Preset ?? ""),
                    new XAttribute("color", ColorTranslator.ToHtml(Color.FromArgb(row.Color.R, row.Color.G, row.Color.B))),
                    new XAttribute("heading", row.HomeHeading),
                    new XAttribute("home", ToText(row.Home)),
                    row.Bars.Select(ToXml)));
            }
            new XDocument(root).Save(path);
        }

        // 파일의 줄들을 읽습니다. 아바타는 아직 놓지 않았으므로 AvatarId 는 0 입니다.
        public static List<TimelineRow> Load(string path)
        {
            XElement root = XDocument.Load(path).Root;
            if (root.Name != "avatarTimeline") throw new FormatException("아바타 타임라인 파일이 아닙니다.");

            return root.Elements("avatar").Select(ToRow).ToList();
        }

        private static TimelineRow ToRow(XElement item)
        {
            TimelineRow row = new TimelineRow
            {
                Name = (string)item.Attribute("name") ?? "",
                Preset = (string)item.Attribute("preset"),
                Color = ColorTranslator.FromHtml((string)item.Attribute("color") ?? "Gray"),
                HomeHeading = ToNumber(item, "heading"),
                Home = ToPoint((string)item.Attribute("home"))
            };
            row.Bars.AddRange(item.Elements("bar").Select(ToBar));

            // 손으로 고친 파일이라도 막대가 겹치지 않게 합니다.
            row.Rebuild();
            if (row.Bars.Count > 0) row.PushFollowing(row.Bars[0]);
            return row;
        }

        private static XElement ToXml(TimelineBar bar)
        {
            XElement item = new XElement("bar",
                new XAttribute("kind", bar.Kind == BarKind.Move ? "move" : "stay"),
                new XAttribute("start", bar.Start),
                new XAttribute("duration", bar.Duration));
            if (bar.StartPosture != null) item.Add(new XAttribute("startPosture", bar.StartPosture));
            if (bar.Posture != null) item.Add(new XAttribute("posture", bar.Posture));
            item.Add(bar.Points.Select(p => new XElement("point", ToText(p))));
            if (bar.StoppedAt >= 0) item.Add(new XAttribute("stoppedAt", bar.StoppedAt));
            if (bar.NeedsTrace) item.Add(new XAttribute("needsTrace", true));
            if (bar.Walked != null) item.Add(new XAttribute("climb", bar.TracedClimb), new XAttribute("slope", bar.TracedSlope));
            if (bar.Walked != null) item.Add(bar.Walked.Select(p => new XElement("walked", ToText(p))));
            item.Add(bar.Blocked.Select(p => new XElement("blocked", ToText(p))));
            return item;
        }

        private static TimelineBar ToBar(XElement item)
        {
            List<Vector3D> walked = item.Elements("walked").Select(e => ToPoint(e.Value)).ToList();
            TimelineBar bar = new TimelineBar
            {
                Kind = (string)item.Attribute("kind") == "stay" ? BarKind.Stay : BarKind.Move,
                Start = Math.Max(0, ToNumber(item, "start")),
                Duration = Math.Max(TimelineControl.MinDuration, ToNumber(item, "duration")),
                StartPosture = (string)item.Attribute("startPosture"),
                Posture = (string)item.Attribute("posture"),
                Points = item.Elements("point").Select(e => ToPoint(e.Value)).ToList(),
                Walked = walked.Count >= 2 ? walked : null,
                Blocked = item.Elements("blocked").Select(e => ToPoint(e.Value)).ToList(),
                NeedsTrace = (string)item.Attribute("needsTrace") == "true",
                TracedClimb = item.Attribute("climb") != null ? ToNumber(item, "climb") : 0,
                TracedSlope = item.Attribute("slope") != null ? ToNumber(item, "slope") : 0
            };
            int stoppedAt = item.Attribute("stoppedAt") != null ? (int)ToNumber(item, "stoppedAt") : -1;
            if (bar.Walked != null && stoppedAt >= 0 && stoppedAt < bar.Points.Count) bar.StoppedAt = stoppedAt;
            return bar;
        }

        private static string ToText(Vector3D p)
        {
            return string.Format(CultureInfo.InvariantCulture, "{0:R} {1:R} {2:R}", p.X, p.Y, p.Z);
        }

        private static Vector3D ToPoint(string text)
        {
            double[] v = (text ?? "").Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries).Select(ParseNumber).ToArray();
            if (v.Length != 3) throw new FormatException("좌표가 잘못되었습니다 : " + text);
            return new Vector3D((float)v[0], (float)v[1], (float)v[2]);
        }

        private static double ToNumber(XElement item, string name)
        {
            return ParseNumber((string)item.Attribute(name));
        }

        // 숫자가 아니거나 터무니없이 큰 값은 화면을 그리지 못하게 하므로 받지 않습니다.
        private static double ParseNumber(string text)
        {
            double value;
            if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value) && Math.Abs(value) < 1e8) return value;
            throw new FormatException("숫자가 잘못되었습니다 : " + text);
        }
    }
}
