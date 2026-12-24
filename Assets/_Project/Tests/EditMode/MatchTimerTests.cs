using System;
using DuAnMa.Match;
using NUnit.Framework;

namespace DuAnMa.Tests
{
    public sealed class MatchTimerTests
    {
        private const float Step = 0.02f;

        [Test]
        public void BatDau_Con600GiayVaChuaHetGio()
        {
            var timer = new MatchTimer(600f);

            Assert.AreEqual(600f, timer.Remaining);
            Assert.IsFalse(timer.IsExpired);
            Assert.IsFalse(timer.IsRunning);
        }

        [Test]
        public void ChuaStart_KhongDem()
        {
            var timer = new MatchTimer(600f);

            timer.Tick(10f);

            Assert.AreEqual(600f, timer.Remaining);
        }

        [Test]
        public void Tick_TruDungThoiGian()
        {
            MatchTimer timer = CreateRunning(600f);

            timer.Tick(1.5f);
            timer.Tick(2.5f);

            Assert.AreEqual(596f, timer.Remaining, 0.0001f);
        }

        [Test]
        public void QuaGio_DungO0KhongAm()
        {
            MatchTimer timer = CreateRunning(1f);

            timer.Tick(5f);

            Assert.AreEqual(0f, timer.Remaining);
            Assert.IsTrue(timer.IsExpired);
            Assert.IsFalse(timer.IsRunning);
        }

        [Test]
        public void HetGio_BaoDungMotLan()
        {
            MatchTimer timer = CreateRunning(1f);
            int count = 0;
            timer.Expired += () => count++;

            timer.Tick(0.5f);
            Assert.AreEqual(0, count);

            timer.Tick(0.5f);
            timer.Tick(0.5f);
            timer.Start();
            timer.Tick(0.5f);

            Assert.AreEqual(1, count);
        }

        [Test]
        public void Stop_DungDem_StartChayTiep()
        {
            MatchTimer timer = CreateRunning(10f);
            timer.Tick(4f);

            timer.Stop();
            timer.Tick(3f);
            Assert.AreEqual(6f, timer.Remaining, 0.0001f);

            timer.Start();
            timer.Tick(1f);
            Assert.AreEqual(5f, timer.Remaining, 0.0001f);
        }

        [Test]
        public void Reset_VeBanDauVaBaoLaiDuoc()
        {
            MatchTimer timer = CreateRunning(1f);
            int count = 0;
            timer.Expired += () => count++;
            timer.Tick(1f);

            timer.Reset(600f);
            Assert.AreEqual(600f, timer.Remaining);
            Assert.IsFalse(timer.IsExpired);
            Assert.IsFalse(timer.IsRunning);

            timer.Start();
            timer.Tick(600f);
            Assert.AreEqual(2, count);
        }

        [Test]
        public void Chay600Giay_KhongLechQuaMotBuoc()
        {
            MatchTimer timer = CreateRunning(600f);
            int steps = 0;

            while (!timer.IsExpired && steps < 40000)
            {
                timer.Tick(Step);
                steps++;
            }

            Assert.AreEqual(600f, steps * (double)Step, Step * 1.5);
        }

        [TestCase(0f)]
        [TestCase(-1f)]
        [TestCase(float.NaN)]
        public void ThoiGianKhongHopLe_BaoLoi(float seconds)
        {
            Assert.Throws<ArgumentOutOfRangeException>(() => new MatchTimer(seconds));
        }

        private static MatchTimer CreateRunning(float seconds)
        {
            var timer = new MatchTimer(seconds);
            timer.Start();
            return timer;
        }
    }
}
