using UnityEngine;

namespace DuAnMa.Match
{
    // Thong so cua tran, chinh trong Inspector.
    // Luat goc: GAME-RULES.md.
    [CreateAssetMenu(
        fileName = "SO_MatchConfig",
        menuName = "Du An Ma/Match Config")]
    public sealed class MatchConfig : ScriptableObject
    {
        [Header("Thoi gian tran dau")]
        [SerializeField, Min(1f)]
        [Tooltip("Thoi gian toi da cua tran, tinh bang giay")]
        private float _matchDuration = 600f;

        [Header("So mang")]
        [SerializeField, Min(1)]
        [Tooltip("So mang ban dau cua moi nhan vat")]
        private int _livesPerMatch = 3;

        [Header("Hoi sinh")]
        [SerializeField, Min(0f)]
        [Tooltip("Thoi gian cho hoi sinh sau khi roi khoi san, tinh bang giay")]
        private float _respawnDelay = 2f;

        public float MatchDuration => _matchDuration;

        public int LivesPerMatch => _livesPerMatch;

        public float RespawnDelay => _respawnDelay;
    }
}
