using Unity.Cinemachine;
using UnityEngine;

namespace DuAnMa.Gameplay
{
    [DefaultExecutionOrder(500)]
    [DisallowMultipleComponent]
    public sealed class LocalPlayerCamera : MonoBehaviour
    {
        private const float SnapDistance = 4f;

        [SerializeField] private Transform _player;
        [SerializeField] private Transform _anchor;
        [SerializeField] private CinemachineBrain _brain;
        [SerializeField, Min(0)] private float _smoothTime = 0.18f;
        [SerializeField] private float _floorY;
        [SerializeField, Min(0)] private float _fallDepth = 0.35f;
        private Vector3 _velocity;
        private bool _waiting;

        public Transform Target => _player;

        public void Bind(Transform player)
        {
            _player = player;
            _waiting = true;
        }

        private void Awake()
        {
            if (_anchor == null || _brain == null)
            {
                string missing = _anchor == null && _brain == null
                    ? "_anchor va _brain"
                    : (_anchor == null ? "_anchor" : "_brain");
                Debug.LogWarning($"LocalPlayerCamera: Thieu {missing}. Kiem tra prefab trong Inspector.", this);
            }
        }

        private void OnEnable() => _waiting = true;

        private void LateUpdate()
        {
            if (_anchor == null || _brain == null || !_brain.isActiveAndEnabled) return;
            if (_player == null || !_player.gameObject.activeInHierarchy || _player.position.y < _floorY - _fallDepth)
            {
                _waiting = true;
            }
            else if (Time.deltaTime > 0)
            {
                Vector3 target = _player.position;
                target.y = _floorY;
                if (_waiting || (target - _anchor.position).sqrMagnitude > SnapDistance * SnapDistance)
                {
                    _anchor.position = target;
                    _velocity = Vector3.zero;
                    _waiting = false;
                }
                else
                {
                    _anchor.position = Vector3.SmoothDamp(_anchor.position, target, ref _velocity,
                        _smoothTime, Mathf.Infinity, Time.deltaTime);
                }
            }
            // Follow the interpolated pose once per rendered frame, after movement.
            _brain.ManualUpdate();
        }
    }
}
