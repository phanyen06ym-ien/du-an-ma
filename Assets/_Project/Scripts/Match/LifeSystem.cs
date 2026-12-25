using System;

namespace DuAnMa.Match
{
    // Mot tran dung chung mot LifeSystem cho ca hai ben.
    public sealed class LifeSystem
    {
        private int _playerLives;
        private int _opponentLives;

        public LifeSystem(int lives)
        {
            Reset(lives);
        }

        public void Reset(int lives)
        {
            if (lives < 1)
            {
                throw new ArgumentOutOfRangeException(
                    nameof(lives), lives, "So mang ban dau phai lon hon 0.");
            }

            _playerLives = lives;
            _opponentLives = lives;
        }

        public int LivesOf(Side side)
        {
            switch (side)
            {
                case Side.Player:
                    return _playerLives;
                case Side.Opponent:
                    return _opponentLives;
                default:
                    throw new ArgumentOutOfRangeException(
                        nameof(side), side, "Ben thi dau khong hop le.");
            }
        }

        // MatchManager chi goi mot lan cho moi lan roi hop le.
        // Tra ve so mang con lai, ke ca khi ben nay da het mang.
        public int LoseLife(Side side)
        {
            int lives = LivesOf(side);
            if (lives == 0)
            {
                return 0;
            }

            int remaining = lives - 1;
            if (side == Side.Player)
            {
                _playerLives = remaining;
            }
            else
            {
                _opponentLives = remaining;
            }

            return remaining;
        }
    }
}
