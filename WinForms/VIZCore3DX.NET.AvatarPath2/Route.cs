using System;
using System.Collections.Generic;
using VIZCore3DX.NET.Data;

namespace VIZCore3DX.NET.AvatarPath2
{
    // 경유점들을 이은 길 하나입니다. 시작에서 몇 mm 나아간 자리의 위치와 방향을 계산합니다.
    // 시각마다 자리를 바로 구할 수 있어, 타임라인의 재생 위치를 앞뒤로 끌어도 같은 시각에는 늘 같은 자리가 나옵니다.
    internal class Route
    {
        // 모퉁이를 둥글게 도는 가장 큰 반지름 (mm)
        private const float CornerRadius = 400;

        // 방향을 정할 때 앞뒤로 내다보는 거리 (mm)
        private const float LookAhead = 150;

        // 모퉁이를 둥글린 점들과, 첫 점부터 그 점까지의 거리
        private readonly List<Vector3D> _points;
        private readonly List<double> _distance = new List<double>();

        public Route(List<Vector3D> points)
        {
            _points = RoundCorners(points);
            _distance.Add(0);
            for (int i = 1; i < _points.Count; i++) _distance.Add(_distance[i - 1] + Distance(_points[i - 1], _points[i]));
        }

        // 길이 (mm)
        public double Length { get { return _distance[_distance.Count - 1]; } }

        // 화면에 그릴 점들
        public List<Vector3D> Points { get { return _points; } }

        // 시작에서 distance(mm) 나아간 자리
        public Vector3D PositionAt(double distance)
        {
            if (distance <= 0) return _points[0];
            if (distance >= Length) return _points[_points.Count - 1];

            int i = SegmentAt(distance);
            double segment = _distance[i + 1] - _distance[i];
            float ratio = segment > 0 ? (float)((distance - _distance[i]) / segment) : 0f;
            return Lerp(_points[i], _points[i + 1], ratio);
        }

        // 그 자리에서 나아가는 방향 (도, 0° = +Y, 반시계). 사다리처럼 거의 수직인 곳은 그 앞에서 향하던 쪽을 유지합니다.
        public double HeadingAt(double distance)
        {
            distance = Math.Max(0, Math.Min(Length, distance));
            Vector3D a = PositionAt(distance - LookAhead);
            Vector3D b = PositionAt(distance + LookAhead);
            if (HasHeading(a, b)) return Heading(a, b);

            int at = SegmentAt(distance);
            for (int i = at; i >= 0; i--)
                if (HasHeading(_points[i], _points[i + 1])) return Heading(_points[i], _points[i + 1]);
            for (int i = at + 1; i < _points.Count - 1; i++)
                if (HasHeading(_points[i], _points[i + 1])) return Heading(_points[i], _points[i + 1]);
            return 0;
        }

        // 방향을 정할 만큼 옆으로 나아가는 구간인지. 거의 수직이면(약 84도 이상) 방향을 정하지 않습니다.
        private static bool HasHeading(Vector3D a, Vector3D b)
        {
            return Flat(a, b) > 20 && Flat(a, b) > Distance(a, b) * 0.1;
        }

        // distance 가 들어 있는 구간 번호
        private int SegmentAt(double distance)
        {
            int index = _distance.BinarySearch(distance);
            if (index < 0) index = ~index - 1;
            return Math.Max(0, Math.Min(_points.Count - 2, index));
        }

        // 중간 경유점의 모퉁이를 둥글립니다. 거의 되돌아가는 곳은 그대로 둡니다.
        private static List<Vector3D> RoundCorners(List<Vector3D> points)
        {
            List<Vector3D> result = new List<Vector3D> { points[0] };
            for (int i = 1; i < points.Count - 1; i++)
            {
                float before = Distance(points[i], points[i - 1]);
                float after = Distance(points[i], points[i + 1]);
                float radius = Math.Min(CornerRadius, Math.Min(before, after) * 0.4f);
                if (radius < 1 || IsTurnBack(points[i - 1], points[i], points[i + 1]))
                {
                    result.Add(points[i]);
                    continue;
                }

                Vector3D from = Lerp(points[i], points[i - 1], radius / before);
                Vector3D to = Lerp(points[i], points[i + 1], radius / after);
                for (int k = 0; k <= 6; k++)
                    result.Add(Lerp(Lerp(from, points[i], k / 6f), Lerp(points[i], to, k / 6f), k / 6f));
            }
            result.Add(points[points.Count - 1]);
            return result;
        }

        private static bool IsTurnBack(Vector3D a, Vector3D b, Vector3D c)
        {
            return Flat(a, b) > 20 && Flat(b, c) > 20 && Math.Abs(AngleDiff(Heading(a, b), Heading(b, c))) > 150;
        }

        public static Vector3D Lerp(Vector3D a, Vector3D b, float ratio)
        {
            return new Vector3D(a.X + (b.X - a.X) * ratio, a.Y + (b.Y - a.Y) * ratio, a.Z + (b.Z - a.Z) * ratio);
        }

        // 두 점의 거리 (mm). 계단·사다리도 길이에 들어가도록 높이까지 셉니다.
        public static float Distance(Vector3D a, Vector3D b)
        {
            float z = a.Z - b.Z;
            float flat = Flat(a, b);
            return (float)Math.Sqrt(flat * flat + z * z);
        }

        // 두 점의 수평 거리 (mm)
        public static float Flat(Vector3D a, Vector3D b)
        {
            return (float)Math.Sqrt((a.X - b.X) * (a.X - b.X) + (a.Y - b.Y) * (a.Y - b.Y));
        }

        // from 에서 to 를 바라볼 때 옆으로 side(mm) 비켜선 자리
        public static Vector3D Beside(Vector3D from, Vector3D to, float side)
        {
            float flat = Flat(from, to);
            if (flat < 1) return from;
            return new Vector3D(from.X - (to.Y - from.Y) / flat * side, from.Y + (to.X - from.X) / flat * side, from.Z);
        }

        // a 에서 b 를 바라보는 방향 (도, 0° = +Y, 반시계)
        public static double Heading(Vector3D a, Vector3D b)
        {
            return Math.Atan2(-(b.X - a.X), b.Y - a.Y) * 180.0 / Math.PI;
        }

        // a 에서 b 로 가는 가장 짧은 회전 (도, -180 ~ 180)
        public static double AngleDiff(double a, double b)
        {
            double diff = (b - a) % 360;
            if (diff > 180) diff -= 360;
            if (diff < -180) diff += 360;
            return diff;
        }
    }
}
