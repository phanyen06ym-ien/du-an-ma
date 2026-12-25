using UnityEngine;

namespace DuAnMa.Match
{
    // Chay MatchTimer theo thoi gian cua Unity.
    [DisallowMultipleComponent]
    public sealed class MatchClock : MonoBehaviour
    {
        [SerializeField] private MatchConfig _config;
        [SerializeField, Tooltip("Tat khi co lop khac goi Restart de bat dau tran")]
        private bool _startOnPlay = true;

        [Header("Chi de xem khi chay")]
        [SerializeField] private float _remaining;

        public MatchTimer Timer { get; private set; }

        private void Awake()
        {
            if (_config == null)
            {
                Debug.LogError("MatchClock: chua gan MatchConfig trong Inspector.", this);
                enabled = false;
                return;
            }

            Timer = new MatchTimer(_config.MatchDuration);
            _remaining = Timer.Remaining;
        }

        private void Start()
        {
            if (_startOnPlay)
            {
                Timer.Start();
            }
        }

        private void FixedUpdate()
        {
            Timer.Tick(Time.fixedDeltaTime);
            _remaining = Timer.Remaining;
        }

        // Bat dau lai tu thoi gian trong MatchConfig.
        public void Restart()
        {
            Timer.Reset(_config.MatchDuration);
            Timer.Start();
        }
    }
}
