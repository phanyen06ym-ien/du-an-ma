using System;
using DuAnMa.Gameplay;
using DuAnMa.Physics;
using UnityEngine;

namespace DuAnMa.Match
{
    // Gan len mot GameObject rieng trong scene, luon bat khi nhan vat roi.
    [DisallowMultipleComponent]
    public sealed class MatchManager : MonoBehaviour
    {
        [Header("Tran dau")]
        [SerializeField] private MatchConfig _config;
        [SerializeField] private FallDetector _fallDetector;
        [SerializeField] private bool _startOnPlay = true;

        [Header("Nguoi choi va doi thu")]
        [SerializeField] private Fighter _player;
        [SerializeField] private Transform _playerSpawn;
        [SerializeField] private Fighter _opponent;
        [SerializeField] private Transform _opponentSpawn;

        [Header("Chi de xem khi chay")]
        [SerializeField] private int _playerLives;
        [SerializeField] private int _opponentLives;

        private LifeSystem _lives;
        private MatchTimer _timer;
        private FallDetector _source;
        private float _respawnDelay;
        private double _playerWait;
        private double _opponentWait;

        public event Action<Side, int> LivesChanged;
        public event Action<MatchResult> MatchEnded;
        public MatchResult Result { get; private set; }
        public float Remaining => _timer?.Remaining ?? 0f;
        public bool IsRunning => _source != null;

        private void Start()
        {
            if (_startOnPlay && _lives == null)
            {
                StartMatch();
            }
        }

        private void OnDisable()
        {
            StopMatch();
        }

        public int LivesOf(Side side)
        {
            if (_lives == null)
            {
                throw new InvalidOperationException("Can goi StartMatch truoc khi doc so mang.");
            }

            return _lives.LivesOf(side);
        }

        // Bat dau tran dau tien hoac choi lai, khong giu luot hoi sinh cu.
        public void StartMatch()
        {
            StopMatch();
            string error = CheckSetup();
            if (error != null)
            {
                Debug.LogError("MatchManager: " + error, this);
                return;
            }

            _lives = new LifeSystem(_config.LivesPerMatch);
            Result = MatchResult.None;
            _timer = new MatchTimer(_config.MatchDuration);
            _timer.Start();
            _respawnDelay = _config.RespawnDelay;
            _player.ResetForMatch(_playerSpawn);
            _opponent.ResetForMatch(_opponentSpawn);
            _fallDetector.RearmAfterSpawn(_player);
            _fallDetector.RearmAfterSpawn(_opponent);

            _source = _fallDetector;
            _source.FighterFell += OnFighterFell;
            RefreshCounters();
            LivesChanged?.Invoke(Side.Player, _playerLives);
            LivesChanged?.Invoke(Side.Opponent, _opponentLives);
        }

        // #38 co the goi ham nay sau khi xet xong ca hai ben trong buoc vat ly.
        public void StopMatch()
        {
            if (_source != null)
            {
                _source.FighterFell -= OnFighterFell;
            }

            _source = null;
            _timer?.Stop();
            _playerWait = 0d;
            _opponentWait = 0d;
        }

        private void OnFighterFell(Fighter fighter)
        {
            if (!IsRunning || fighter == null || (fighter != _player && fighter != _opponent) ||
                fighter.IsRespawning || fighter.IsEliminated || LivesOf(fighter.Side) == 0)
            {
                return;
            }

            fighter.BeginRespawn();
            int left = _lives.LoseLife(fighter.Side);
            if (left == 0)
            {
                // Ben kia co the cung roi trong buoc nay. Khong tu ket luan thang thua.
                fighter.Eliminate();
            }
            else if (fighter == _player)
            {
                _playerWait = _respawnDelay;
            }
            else
            {
                _opponentWait = _respawnDelay;
            }

            RefreshCounters();
            LivesChanged?.Invoke(fighter.Side, left);
        }

        private void RefreshCounters()
        {
            _playerLives = LivesOf(Side.Player);
            _opponentLives = LivesOf(Side.Opponent);
        }

        private void FixedUpdate()
        {
            TickMatch(Time.fixedDeltaTime);
        }

        public void TickMatch(float seconds)
        {
            if (!IsRunning || !(seconds > 0f) || float.IsInfinity(seconds))
            {
                return;
            }

            // Xet tat ca va cham cua buoc vat ly truoc, ke ca hai ben cung mat mang cuoi.
            int player = LivesOf(Side.Player);
            int opponent = LivesOf(Side.Opponent);
            if (player > 0 && opponent > 0)
            {
                _timer.Tick(seconds);
            }

            Result = MatchRules.Decide(player, opponent, _timer.IsExpired);
            if (Result != MatchResult.None)
            {
                StopMatch();
                MatchEnded?.Invoke(Result);
                return;
            }

            TickRespawns(seconds);
        }

        public void TickRespawns(float seconds)
        {
            if (!IsRunning || !(seconds > 0f) || float.IsInfinity(seconds))
            {
                return;
            }

            TickOne(_player, _playerSpawn, ref _playerWait, seconds);
            TickOne(_opponent, _opponentSpawn, ref _opponentWait, seconds);
        }

        private void TickOne(Fighter fighter, Transform spawn, ref double wait, float seconds)
        {
            if (!fighter.IsRespawning)
            {
                return;
            }

            wait -= seconds;
            // Bu sai so khi cong don cac buoc 0.02 giay.
            if (wait > 0.000001d)
            {
                return;
            }

            wait = 0d;
            fighter.PlaceAt(spawn);
            _source.RearmAfterSpawn(fighter);
        }

        private string CheckSetup()
        {
            if (!isActiveAndEnabled || _config == null || _config.LivesPerMatch < 1 ||
                !(_config.MatchDuration > 0f) || float.IsInfinity(_config.MatchDuration) ||
                !(_config.RespawnDelay >= 0f) || float.IsInfinity(_config.RespawnDelay))
            {
                return "Kiem tra trang thai Manager, MatchConfig, so mang va thoi gian hoi sinh.";
            }

            if (_fallDetector == null || !_fallDetector.isActiveAndEnabled ||
                !_fallDetector.TryGetComponent(out BoxCollider zone) || !zone.enabled || !zone.isTrigger)
            {
                return "Can FallDetector va BoxCollider bat Is Trigger tren KillZone.";
            }

            if (_player == null || _opponent == null || !_player.enabled || !_opponent.enabled ||
                _player.Side != Side.Player || _opponent.Side != Side.Opponent)
            {
                return "Gan dung hai Fighter va dat Side la Player, Opponent.";
            }

            if (_playerSpawn == null || _opponentSpawn == null || _playerSpawn == _opponentSpawn)
            {
                return "Can hai SpawnPoint rieng biet.";
            }

            if (UnderFighter(transform) || UnderFighter(_fallDetector.transform) ||
                UnderFighter(_playerSpawn) || UnderFighter(_opponentSpawn))
            {
                return "Dat Manager, KillZone va SpawnPoint ben ngoai hai nhan vat.";
            }

            return null;
        }

        private bool UnderFighter(Transform item)
        {
            return item.IsChildOf(_player.transform) || item.IsChildOf(_opponent.transform);
        }
    }
}
