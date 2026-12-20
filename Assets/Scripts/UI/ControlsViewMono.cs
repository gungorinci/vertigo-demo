using UnityEngine;
using UnityEngine.UI;
using VertigoDemo.Core;

namespace VertigoDemo.UI
{
    public class ControlsViewMono : MonoBehaviour
    {
        private const string SPIN_BUTTON_NAME = "ui_button_spin_wheel";
        private const string LEAVE_BUTTON_NAME = "ui_button_leave";

        [SerializeField, HideInInspector] private Button _spinButton;
        [SerializeField, HideInInspector] private Button _leaveButton;

        private IEventBus _bus;

        #region Public API

        public void Bind(IEventBus bus)
        {
            Unbind();
            _bus = bus;
            if (isActiveAndEnabled)
            {
                Subscribe();
            }
        }

        public void Unbind()
        {
            if (_bus == null)
            {
                return;
            }
            Unsubscribe();
            _bus = null;
        }

        #endregion

        #region Unity

        private void OnEnable()
        {
            _spinButton.onClick.AddListener(OnSpinClicked);
            _leaveButton.onClick.AddListener(OnLeaveClicked);
            if (_bus != null)
            {
                Subscribe();
            }
        }

        private void OnDisable()
        {
            _spinButton.onClick.RemoveListener(OnSpinClicked);
            _leaveButton.onClick.RemoveListener(OnLeaveClicked);
            if (_bus != null)
            {
                Unsubscribe();
            }
        }

        #endregion

        #region Subscription

        private void Subscribe()
        {
            _bus.Subscribe<SessionStateChangedEvent>(OnStateChanged);
        }

        private void Unsubscribe()
        {
            _bus.Unsubscribe<SessionStateChangedEvent>(OnStateChanged);
        }

        #endregion

        #region Handlers

        private void OnSpinClicked()
        {
            _bus.Publish(new SpinRequestedEvent());
        }

        private void OnLeaveClicked()
        {
            _bus.Publish(new LeaveRequestedEvent());
        }

        private void OnStateChanged(SessionStateChangedEvent sessionStateChanged)
        {
            _spinButton.interactable = sessionStateChanged.CanSpin;
            _leaveButton.interactable = sessionStateChanged.CanLeave;
        }

        #endregion

#if UNITY_EDITOR
        private void OnValidate()
        {
            _spinButton = transform.FindDeepComponent<Button>(SPIN_BUTTON_NAME);
            _leaveButton = transform.FindDeepComponent<Button>(LEAVE_BUTTON_NAME);
        }
#endif
    }
}
