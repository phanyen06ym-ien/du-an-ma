using UnityEngine;

namespace DuAnMa.Match
{
    // Thong so cua tran, chinh trong Inspector. Luat goc: GAME-RULES.md.
    [CreateAssetMenu(fileName = "SO_MatchConfig", menuName = "Du An Ma/Match Config")]
    public sealed class MatchConfig : ScriptableObject
    {
        [SerializeField, Min(1f), Tooltip("Thoi gian toi da cua tran, tinh bang giay")]
        private float _matchDuration = 600f;

        public float MatchDuration => _matchDuration;
    }
}
