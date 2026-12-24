using System;
using System.Collections.Generic;

namespace VIZCore3DX.NET.AvatarPath
{
    // 경로 재생기 : 짧은 MoveTo 를 이어 붙여 아바타가 경로를 따라 걷게 합니다.
    // 폼의 타이머가 0.12초마다 Tick 을 부릅니다. 화면이 바빠 Tick 이 늦게 불려도 설정한 속도로 걷도록,
    // 한 걸음의 길이는 직전 Tick 뒤 실제로 지난 시간으로 정합니다. 일시정지는 다음 걸음을 주지 않고,
    // 가고 있던 걸음을 SetPosition(지금 자리) + StopBehavior 로 끊어 그 자리에 세우는 것입니다.
    internal class PathPlayer
    {
        // 한 걸음으로 칠 수 있는 가장 긴 시간 (초). 화면이 오래 멈췄다 풀려도 멀리 건너뛰지 않게 합니다.
        private const double MaxStepSec = 0.3;

        // 돌아서는 속도 (도/초)
        private const double TurnRate = 240;

        // 중간 지점은 이 거리(mm) 안에 들어오면 지나간 것으로 보고, 마지막 지점은 이 거리 안에서 도착으로 봅니다.
        private const float PassRadius = 450;
        private const float ArriveRadius = 60;

        private readonly VIZCore3DX.NET.VIZCore3DXControl _vizcore3dx;

        private List<VIZCore3DX.NET.Data.Vector3D> _path;
        private int _avatarId;
        private int _index;
        private VIZCore3DX.NET.Data.Vector3D _position;
        private double _heading;

        // 직전 Tick 뒤 지난 시간을 잽니다.
        private readonly System.Diagnostics.Stopwatch _clock = new System.Diagnostics.Stopwatch();

        public PathPlayer(VIZCore3DX.NET.VIZCore3DXControl vizcore3dx)
        {
            _vizcore3dx = vizcore3dx;
            Speed = 1400;
        }

        // 걷는 속도 (mm/초). 재생 중에 바꿔도 됩니다.
        public double Speed { get; set; }

        public bool IsPlaying { get; private set; }

        // 일시정지 상태 (경로 중간에 멈춰 있음)
        public bool IsPaused { get { return _path != null && !IsPlaying; } }

        // 아바타를 첫 지점에 세우고 처음부터 걷기 시작합니다.
        public void Start(int avatarId, List<VIZCore3DX.NET.Data.Vector3D> path)
        {
            if (path == null || path.Count < 2) return;

            _avatarId = avatarId;
            _path = path;
            _index = 1;
            _position = path[0];
            _heading = Heading(path[1].X - path[0].X, path[1].Y - path[0].Y);
            _vizcore3dx.Avatar.SetPosition(avatarId, _position, _heading);
            _clock.Restart();
            IsPlaying = true;
        }

        // 다음 걸음을 주지 않고, 아바타를 지금 자리에 세워 기본 동작으로 돌립니다.
        public void Pause()
        {
            if (!IsPlaying) return;
            IsPlaying = false;

            // 가고 있던 걸음을 지금 자리에서 끊습니다. 자리만 정하면 걷는 동작이 남으므로 동작도 멈춥니다.
            VIZCore3DX.NET.Data.AvatarItem item = _vizcore3dx.Avatar.Find(_avatarId);
            if (item == null) return;

            _vizcore3dx.Avatar.SetPosition(_avatarId, item.Position, item.HeadingDegrees);
            _vizcore3dx.Avatar.StopBehavior(_avatarId);
        }

        // 멈춘 자리(아바타의 지금 위치·방향)에서 이어서 걷습니다.
        public bool Resume()
        {
            if (_path == null) return false;

            VIZCore3DX.NET.Data.AvatarItem item = _vizcore3dx.Avatar.Find(_avatarId);
            if (item == null) { Stop(); return false; }

            _position = item.Position;
            _heading = item.HeadingDegrees;
            _clock.Restart();
            IsPlaying = true;
            return true;
        }

        // 재생을 끝냅니다. 다음 재생은 처음부터 시작합니다.
        public void Stop()
        {
            IsPlaying = false;
            _path = null;
        }

        // 직전 Tick 뒤 지난 시간만큼의 한 걸음을 줍니다. 마지막 지점에 도착했으면 true 를 돌려줍니다.
        public bool Tick()
        {
            if (!IsPlaying) return false;
            if (_vizcore3dx.Avatar.Find(_avatarId) == null) { Stop(); return false; }

            double stepSec = Math.Min(MaxStepSec, _clock.Elapsed.TotalSeconds);
            _clock.Restart();

            // 가까이 온 중간 지점은 지나가고 그다음 지점을 향합니다.
            while (_index < _path.Count - 1 && Distance(_position, _path[_index]) < PassRadius) _index++;
            VIZCore3DX.NET.Data.Vector3D goal = _path[_index];
            float left = Distance(_position, goal);
            bool last = _index == _path.Count - 1;
            if (last && left < ArriveRadius)
            {
                _vizcore3dx.Avatar.MoveTo(_avatarId, _position, _heading, 150);
                Stop();
                return true;
            }

            Step(goal, left, last, stepSec);
            return false;
        }

        // goal 을 향해 stepSec 초 분량의 한 걸음을 나아간 자리를 계산해 MoveTo 로 보냅니다.
        private void Step(VIZCore3DX.NET.Data.Vector3D goal, float left, bool last, double stepSec)
        {
            // 방향은 재생기가 조금씩 돌립니다. 많이 틀어져 있으면 제자리에서 먼저 돌고, 몸이 향한 쪽으로만 나아갑니다.
            double diff = AngleDiff(_heading, Heading(goal.X - _position.X, goal.Y - _position.Y));
            double turn = TurnRate * stepSec;
            _heading += Math.Max(-turn, Math.Min(turn, diff));
            double off = Math.Abs(diff);
            float move = off > 75 ? 0f : (float)(Speed * stepSec * (off > 35 ? 0.5 : 1.0));
            if (last) move = Math.Min(move, left);

            // 높이는 다음 지점까지 남은 거리에 맞춰 조금씩 따라갑니다.
            float z = left > 1f ? _position.Z + (goal.Z - _position.Z) * Math.Min(1f, move / left) : goal.Z;
            double radian = _heading * Math.PI / 180;
            _position = new VIZCore3DX.NET.Data.Vector3D(
                _position.X - (float)Math.Sin(radian) * move,
                _position.Y + (float)Math.Cos(radian) * move,
                z);

            // 다음 걸음도 비슷한 간격 뒤에 온다고 보고, 그 전에 끝나지 않게 조금 길게 줘서 걷기 동작이 끊기지 않게 합니다.
            _vizcore3dx.Avatar.MoveTo(_avatarId, _position, _heading, (int)(stepSec * 1000) + 40);
        }

        // 수평 거리 (mm)
        public static float Distance(VIZCore3DX.NET.Data.Vector3D a, VIZCore3DX.NET.Data.Vector3D b)
        {
            return (float)Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
        }

        // 이동 방향 → 아바타 방향 (도, 0° = +Y, 반시계)
        public static double Heading(double dx, double dy)
        {
            return Math.Atan2(-dx, dy) * 180.0 / Math.PI;
        }

        // a 에서 b 로 가는 가장 짧은 회전 (도, -180 ~ 180)
        private static double AngleDiff(double a, double b)
        {
            double d = (b - a) % 360;
            if (d > 180) d -= 360;
            if (d < -180) d += 360;
            return d;
        }
    }
}
