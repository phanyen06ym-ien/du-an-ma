using UnityEngine.EventSystems;
using UnityEngine.InputSystem.OnScreen;

namespace DuAnMa.Gameplay
{
    // PF_VirtualJoystick dung su kien UI, khong dung isolated input actions.
    public sealed class MovementStick : OnScreenStick, IPointerDownHandler, IDragHandler, IPointerUpHandler
    {
        private int? _pointerId;
        private bool _paused;
        private bool _lostFocus;

        void IPointerDownHandler.OnPointerDown(PointerEventData data)
        {
            if (_paused || _lostFocus || _pointerId.HasValue)
            {
                return;
            }

            _pointerId = data.pointerId;
            base.OnPointerDown(data);
        }

        void IDragHandler.OnDrag(PointerEventData data)
        {
            // Android co the gui tiep drag cu ma khong co lan cham moi.
            if (_pointerId == data.pointerId)
            {
                base.OnDrag(data);
            }
        }

        void IPointerUpHandler.OnPointerUp(PointerEventData data)
        {
            if (_pointerId == data.pointerId)
            {
                ReleaseStick();
            }
        }

        private void OnApplicationFocus(bool focused)
        {
            _lostFocus = !focused;
            if (_lostFocus)
            {
                ReleaseStick();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            _paused = paused;
            if (paused)
            {
                ReleaseStick();
            }
        }

        protected override void OnDisable()
        {
            ReleaseStick();
            base.OnDisable();
        }

        private void ReleaseStick()
        {
            if (!_pointerId.HasValue)
            {
                return;
            }

            _pointerId = null;
            // OnScreenStick dua tay cam ve tam va gui Vector2.zero cho leftStick.
            base.OnPointerUp(null);
        }
    }
}
