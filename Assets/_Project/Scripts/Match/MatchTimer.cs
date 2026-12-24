using System;

namespace DuAnMa.Match
{
    // Dong ho dem nguoc cua tran. Khong phu thuoc Unity de test duoc bang EditMode.
    public sealed class MatchTimer
    {
        // Dung double vi tru 0.02 giay lien tuc 30000 lan bang float se bi lech.
        private double _remaining;

        // Bao dung mot lan khi het gio.
        public event Action Expired;

        public float Remaining => (float)_remaining;
        public bool IsRunning { get; private set; }
        public bool IsExpired => _remaining <= 0d;

        public MatchTimer(float seconds)
        {
            Reset(seconds);
        }

        // Dat lai thoi gian va dung, goi Start de chay.
        public void Reset(float seconds)
        {
            if (!(seconds > 0f))
            {
                throw new ArgumentOutOfRangeException(nameof(seconds), "Thoi gian tran phai lon hon 0.");
            }

            _remaining = seconds;
            IsRunning = false;
        }

        // Chay tu dau, hoac chay tiep sau khi Stop.
        public void Start()
        {
            IsRunning = !IsExpired;
        }

        public void Stop()
        {
            IsRunning = false;
        }

        public void Tick(float deltaTime)
        {
            if (!IsRunning || deltaTime <= 0f)
            {
                return;
            }

            _remaining = Math.Max(0d, _remaining - deltaTime);
            if (IsExpired)
            {
                IsRunning = false;
                Expired?.Invoke();
            }
        }
    }
}
