namespace DuAnMa.Match
{
    // Xac dinh thang thua theo muc 3 cua GAME-RULES.md. Khong phu thuoc Unity de test duoc.
    public static class MatchRules
    {
        // Goi sau khi da tru het mang cua buoc hien tai, de hai ben cung mat mang cuoi thi ra hoa.
        public static MatchResult Decide(int playerLives, int opponentLives, bool timeUp)
        {
            bool playerOut = playerLives <= 0;
            bool opponentOut = opponentLives <= 0;

            if (playerOut && opponentOut)
            {
                return MatchResult.Draw;
            }

            if (playerOut)
            {
                return MatchResult.OpponentWin;
            }

            if (opponentOut)
            {
                return MatchResult.PlayerWin;
            }

            if (!timeUp)
            {
                return MatchResult.None;
            }

            if (playerLives == opponentLives)
            {
                return MatchResult.Draw;
            }

            return playerLives > opponentLives ? MatchResult.PlayerWin : MatchResult.OpponentWin;
        }
    }
}
