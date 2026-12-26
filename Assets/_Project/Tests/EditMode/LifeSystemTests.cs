using System;
using DuAnMa.Match;
using NUnit.Framework;

namespace DuAnMa.Tests
{
    public sealed class LifeSystemTests
    {
        [Test]
        public void BatDau_MoiBenCoBaMang()
        {
            var lives = new LifeSystem(3);

            Assert.AreEqual(3, lives.LivesOf(Side.Player));
            Assert.AreEqual(3, lives.LivesOf(Side.Opponent));
        }

        [Test]
        public void BatDau_DungSoMangDuocTruyenVao()
        {
            var lives = new LifeSystem(5);

            Assert.AreEqual(5, lives.LivesOf(Side.Player));
            Assert.AreEqual(5, lives.LivesOf(Side.Opponent));
        }

        [TestCase(Side.Player, Side.Opponent)]
        [TestCase(Side.Opponent, Side.Player)]
        public void MatMotMang_ChiTruBenBiRoi(Side fallen, Side other)
        {
            var lives = new LifeSystem(3);

            int remaining = lives.LoseLife(fallen);

            Assert.AreEqual(2, remaining);
            Assert.AreEqual(2, lives.LivesOf(fallen));
            Assert.AreEqual(3, lives.LivesOf(other));
        }

        [TestCase(Side.Player)]
        [TestCase(Side.Opponent)]
        public void HetMang_KhongXuongDuoiKhong(Side side)
        {
            var lives = new LifeSystem(2);

            Assert.AreEqual(1, lives.LoseLife(side));
            Assert.AreEqual(0, lives.LoseLife(side));
            Assert.AreEqual(0, lives.LoseLife(side));
            Assert.AreEqual(0, lives.LivesOf(side));
        }

        [Test]
        public void MatMangCuoiCaHaiBen_GhiNhanDuCaHai()
        {
            var lives = new LifeSystem(1);

            lives.LoseLife(Side.Player);
            lives.LoseLife(Side.Opponent);

            Assert.AreEqual(0, lives.LivesOf(Side.Player));
            Assert.AreEqual(0, lives.LivesOf(Side.Opponent));
        }

        [Test]
        public void ChoiLai_DatLaiCaHaiBenTheoCauHinhMoi()
        {
            var lives = new LifeSystem(1);
            lives.LoseLife(Side.Opponent);

            lives.Reset(4);

            Assert.AreEqual(4, lives.LivesOf(Side.Player));
            Assert.AreEqual(4, lives.LivesOf(Side.Opponent));
        }

        [TestCase(0)]
        [TestCase(-1)]
        public void BatDau_TuChoiSoMangKhongHopLe(int count)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new LifeSystem(count));
        }

        [Test]
        public void ResetSai_GiuNguyenTrangThaiCu()
        {
            var lives = new LifeSystem(3);
            lives.LoseLife(Side.Player);

            Assert.Throws<ArgumentOutOfRangeException>(() => lives.Reset(0));
            Assert.AreEqual(2, lives.LivesOf(Side.Player));
            Assert.AreEqual(3, lives.LivesOf(Side.Opponent));
        }

        [Test]
        public void SaiBen_KhongTruNhamMangDoiThu()
        {
            var lives = new LifeSystem(3);
            const Side invalid = (Side)99;

            Assert.Throws<ArgumentOutOfRangeException>(() => lives.LivesOf(invalid));
            Assert.Throws<ArgumentOutOfRangeException>(() => lives.LoseLife(invalid));
            Assert.AreEqual(3, lives.LivesOf(Side.Player));
            Assert.AreEqual(3, lives.LivesOf(Side.Opponent));
        }
    }
}
