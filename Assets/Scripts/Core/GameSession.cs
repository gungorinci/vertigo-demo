using System;
using System.Collections.Generic;

namespace VertigoDemo.Core
{
    public enum SessionState
    {
        Idle,
        Spinning,
        Lost,
        Left
    }

    public class GameSession<TReward> : IRunRewards<TReward>
    {
        private readonly Dictionary<TReward, int> _collected = new Dictionary<TReward, int>();
        private readonly IEventBus _bus;
        private readonly IZoneLookup _zones;

        public GameSession(IEventBus bus, IZoneLookup zones)
        {
            _bus = bus;
            _zones = zones;
        }

        public int Zone { get; private set; } = ZoneRules.FIRST_ZONE;
        public SessionState State { get; private set; } = SessionState.Idle;

        public IReadOnlyDictionary<TReward, int> Collected
        {
            get { return _collected; }
        }

        public bool IsOver
        {
            get { return State == SessionState.Lost || State == SessionState.Left; }
        }

        public bool CanSpin
        {
            get { return State == SessionState.Idle; }
        }

        public bool CanLeave
        {
            get { return !IsOver && ZoneRules.CanLeave(State == SessionState.Spinning, _zones.HasBomb(Zone)); }
        }

        #region Public API

        public void BeginSpin()
        {
            if (!CanSpin)
            {
                throw new InvalidOperationException($"Cannot spin while {State}.");
            }
            SetState(SessionState.Spinning);
        }

        public void CompleteSpin(TReward reward, int amount, IRewardEffect<TReward> effect)
        {
            if (State != SessionState.Spinning)
            {
                throw new InvalidOperationException("No spin in progress.");
            }

            effect.Apply(this, reward, amount);
            if (State == SessionState.Lost)
            {
                return;
            }

            Zone++;
            PublishZone();
            SetState(SessionState.Idle);
        }

        public void Leave()
        {
            if (!CanLeave)
            {
                throw new InvalidOperationException($"Cannot leave in zone {Zone} while {State}.");
            }
            SetState(SessionState.Left);
        }

        public void Restart()
        {
            ClearRewards();
            Zone = ZoneRules.FIRST_ZONE;
            PublishZone();
            SetState(SessionState.Idle);
        }

        public void AnnounceState()
        {
            _bus.Publish(new SessionStateChangedEvent(State, CanSpin, CanLeave));
        }

        #endregion

        #region Run Rewards

        void IRunRewards<TReward>.Collect(TReward reward, int amount)
        {
            _collected.TryGetValue(reward, out int total);
            total += amount;
            _collected[reward] = total;
            _bus.Publish(new RewardChangedEvent<TReward>(reward, total));
        }

        void IRunRewards<TReward>.LoseAll()
        {
            ClearRewards();
            SetState(SessionState.Lost);
        }

        #endregion

        #region Internals

        private void ClearRewards()
        {
            _collected.Clear();
            _bus.Publish(new RewardsClearedEvent());
        }

        private void SetState(SessionState state)
        {
            State = state;
            AnnounceState();
        }

        private void PublishZone()
        {
            _bus.Publish(new ZoneChangedEvent(Zone));
        }

        #endregion
    }
}
