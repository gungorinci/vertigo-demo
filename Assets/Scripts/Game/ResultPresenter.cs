using System;
using VertigoDemo.Core;
using VertigoDemo.UI;

namespace VertigoDemo.Game
{
    public class ResultPresenter : IDisposable
    {
        private readonly IEventBus _bus;
        private readonly IResultPanelView _view;

        public ResultPresenter(IEventBus bus, IResultPanelView view)
        {
            _bus = bus;
            _view = view;

            _bus.Subscribe<SessionStateChangedEvent>(OnStateChanged);
        }

        #region Public API

        public void Dispose()
        {
            _bus.Unsubscribe<SessionStateChangedEvent>(OnStateChanged);
        }

        #endregion

        #region Handlers

        private void OnStateChanged(SessionStateChangedEvent stateChanged)
        {
            if (stateChanged.State == SessionState.Lost)
            {
                _view.ShowLost();
            }
            else if (stateChanged.State == SessionState.Left)
            {
                _view.ShowWon();
            }
            else if (stateChanged.State == SessionState.Idle)
            {
                _view.Hide();
            }
        }

        #endregion
    }
}
