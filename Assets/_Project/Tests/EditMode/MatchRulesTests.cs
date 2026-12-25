using DuAnMa.Match;
using NUnit.Framework;

namespace DuAnMa.Tests
{
    public sealed class MatchRulesTests
    {
        [TestCase(3, 3)]
        [TestCase(1, 3)]
        [TestCase(3, 1)]
        [TestCase(1, 1)]
        public void ConMangConGio_ChuaKetThuc(int playerLives, int opponentLives)
        {
            Assert.AreEqual(MatchResult.None, MatchRules.Decide(playerLives, opponentLives, false));
        }

        [TestCase(0, 3, MatchResult.OpponentWin)]
        [TestCase(0, 1, MatchResult.OpponentWin)]
        [TestCase(3, 0, MatchResult.PlayerWin)]
        [TestCase(1, 0, MatchResult.PlayerWin)]
        public void MotBenHetMang_BenConLaiThang(int playerLives, int opponentLives, MatchResult expected)
        {
            Assert.AreEqual(expected, MatchRules.Decide(playerLives, opponentLives, false));
        }

        [TestCase(3, 2, MatchResult.PlayerWin)]
        [TestCase(2, 1, MatchResult.PlayerWin)]
        [TestCase(2, 3, MatchResult.OpponentWin)]
        [TestCase(1, 3, MatchResult.OpponentWin)]
        public void HetGio_BenNhieuMangHonThang(int playerLives, int opponentLives, MatchResult expected)
        {
            Assert.AreEqual(expected, MatchRules.Decide(playerLives, opponentLives, true));
        }

        [TestCase(1)]
        [TestCase(2)]
        [TestCase(3)]
        public void HetGio_BangMang_Hoa(int lives)
        {
            Assert.AreEqual(MatchResult.Draw, MatchRules.Decide(lives, lives, true));
        }

        [TestCase(false)]
        [TestCase(true)]
        public void HaiBenCungHetMang_Hoa(bool timeUp)
        {
            Assert.AreEqual(MatchResult.Draw, MatchRules.Decide(0, 0, timeUp));
        }

        [TestCase(0, 2, MatchResult.OpponentWin)]
        [TestCase(2, 0, MatchResult.PlayerWin)]
        public void HetMangDungLucHetGio_BenConMangThang(int playerLives, int opponentLives, MatchResult expected)
        {
            Assert.AreEqual(expected, MatchRules.Decide(playerLives, opponentLives, true));
        }
    }
}
