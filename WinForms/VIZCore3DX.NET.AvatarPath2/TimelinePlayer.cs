using System;
using System.Collections.Generic;
using VIZCore3DX.NET.Data;

namespace VIZCore3DX.NET.AvatarPath2
{
    // 타임라인의 한 시각을 뷰어의 아바타들에 옮깁니다.
    //   - Step : 재생 중. 다음 자리까지 짧게 보간 이동(Avatar.UpdateMany)시켜 걷는 동작이 나오게 합니다.
    //   - Show : 재생 위치를 끌 때. 그 시각의 자리에 바로 세웁니다.
    internal class TimelinePlayer
    {
        // 기본 작업자의 걷기·달리기 동작이 발이 미끄러지지 않고 나아가는 속도 (mm/초)
        public const double WalkSpeed = 1400;
        public const double RunSpeed = 3500;

        // 이보다 빠르면 뷰어가 달리기 동작으로 바꾸며, 취하고 있던 자세도 풀립니다. (기본 작업자 기준, mm/초)
        public const double RunThreshold = 2300;

        // 아바타마다 마지막으로 적용한 상태
        private class State
        {
            public string Posture;

            // 걷고 있는 속도 (mm/초). 서 있으면 0 입니다.
            public double Speed;
            public int StillSteps;
            public double Scale = 1;
        }

        private readonly VIZCore3DXControl _vizcore3dx;
        private readonly Dictionary<int, State> _states = new Dictionary<int, State>();

        public TimelinePlayer(VIZCore3DXControl vizcore3dx)
        {
            _vizcore3dx = vizcore3dx;
        }

        public void Forget()
        {
            _states.Clear();
        }

        // 재생 중 time 초에 부릅니다. 다음에 부를 때(stepMs 뒤)보다 조금 뒤의 자리까지 미리 보내, 걷기 동작이 끊기지 않고 속도도 일정하게 합니다.
        // 여러 아바타를 한 번에 갱신합니다.
        public void Step(List<TimelineRow> rows, double time, int stepMs)
        {
            int ahead = stepMs + 60;
            List<AvatarUpdate> updates = new List<AvatarUpdate>();
            foreach (TimelineRow row in rows)
            {
                State state = StateOf(row.AvatarId);
                Pose pose = row.PoseAt(time + ahead / 1000.0);
                if (pose.Speed > 0)
                {
                    ApplyPosture(row.AvatarId, state, pose.Posture);
                    ApplySpeed(row.AvatarId, state, pose.Speed);
                    state.Speed = pose.Speed;
                    state.StillSteps = 0;
                }
                else if (state.Speed == 0)
                {
                    StandStill(row.AvatarId, state, pose);
                    continue;
                }

                // 막 멈춘 아바타는 멈출 자리까지 마저 보냅니다. 도착하면 뷰어가 기본 동작으로 돌립니다.
                updates.Add(new AvatarUpdate { ID = row.AvatarId, Position = pose.Position, HeadingDegrees = pose.Heading, DurationMs = MoveTime(row.AvatarId, pose, state.Speed, ahead) });
                state.Speed = pose.Speed;
            }
            if (updates.Count > 0) _vizcore3dx.Avatar.UpdateMany(updates);
        }

        // time 초의 자리에 바로 세웁니다.
        public void Show(List<TimelineRow> rows, double time)
        {
            foreach (TimelineRow row in rows)
            {
                State state = StateOf(row.AvatarId);
                Pose pose = row.PoseAt(time);
                _vizcore3dx.Avatar.SetPosition(row.AvatarId, pose.Position, pose.Heading);

                // 걷던 중이었으면 걷는 동작이 남으므로 기본 동작으로 돌립니다.
                if (state.Speed > 0) _vizcore3dx.Avatar.StopBehavior(row.AvatarId);
                state.Speed = 0;
                state.StillSteps = 2;
                ApplyPosture(row.AvatarId, state, pose.Posture);
            }
        }

        // 다음 자리까지 갈 시간 (ms). 보통은 ahead 그대로입니다.
        // 화면이 잠깐 멈춰 뒤처졌을 때는 한 번에 따라잡지 않습니다. 순간 속도가 빨라져 걷던 아바타가 달리기로 바뀌기 때문입니다.
        private int MoveTime(int id, Pose pose, double speed, int ahead)
        {
            AvatarItem avatar = _vizcore3dx.Avatar.Find(id);
            if (avatar == null) return ahead;

            double fastest = speed < RunThreshold ? RunThreshold * 0.97 : speed * 1.3;
            return Math.Max(ahead, (int)(Route.Distance(avatar.Position, pose.Position) / fastest * 1000));
        }

        // 멈춘 뒤 마지막 걸음이 끝날 때까지 한 번 기다렸다가 자리를 맞추고 자세를 잡습니다.
        private void StandStill(int id, State state, Pose pose)
        {
            if (state.StillSteps > 1)
            {
                ApplyPosture(id, state, pose.Posture);
                return;
            }

            state.StillSteps++;
            if (state.StillSteps <= 1) return;
            _vizcore3dx.Avatar.SetPosition(id, pose.Position, pose.Heading);
            _vizcore3dx.Avatar.StopBehavior(id);
            ApplyPosture(id, state, pose.Posture);
        }

        private void ApplyPosture(int id, State state, string posture)
        {
            if (state.Posture == posture) return;

            state.Posture = posture;
            _vizcore3dx.Avatar.SetPosture(id, posture);
        }

        // 발이 미끄러져 보이지 않게 걷는 동작의 빠르기를 이동 속도에 맞춥니다.
        private void ApplySpeed(int id, State state, double speed)
        {
            AvatarItem avatar = _vizcore3dx.Avatar.Find(id);
            if (avatar == null) return;

            double natural = avatar.CurrentBehaviorId == AvatarBehaviorId.RunForward ? RunSpeed : WalkSpeed;
            double scale = Math.Max(0.4, Math.Min(2.5, speed / natural));
            if (Math.Abs(scale - state.Scale) < 0.02) return;

            state.Scale = scale;
            _vizcore3dx.Avatar.SetSpeedScale(id, scale);
        }

        private State StateOf(int id)
        {
            State state;
            if (_states.TryGetValue(id, out state)) return state;

            // 처음 다루는 아바타는 지금 취하고 있는 자세에서 시작합니다.
            AvatarItem avatar = _vizcore3dx.Avatar.Find(id);
            state = new State { Posture = avatar != null ? avatar.CurrentPosture : null, StillSteps = 2 };
            _states[id] = state;
            return state;
        }
    }
}
