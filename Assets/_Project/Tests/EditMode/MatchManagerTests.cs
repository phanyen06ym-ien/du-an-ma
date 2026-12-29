using System.Collections.Generic;
using DuAnMa.Gameplay;
using DuAnMa.Match;
using DuAnMa.Physics;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.TestTools;

namespace DuAnMa.Tests
{
    // Goi cung ham voi OnTriggerEnter. Va cham that can thu them trong Play Mode.
    public sealed class MatchManagerTests
    {
        private GameObject _root;
        private MatchConfig _config;
        private MatchManager _manager;
        private FallDetector _zone;
        private Fighter _player;
        private Fighter _opponent;
        private Transform _spawn1;
        private Transform _spawn2;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Test_MatchManager");
            _config = ScriptableObject.CreateInstance<MatchConfig>();
            SetConfig(3, 2f);
            GameObject zone = CreateObject("KillZone");
            zone.transform.position = Vector3.down * 6f;
            zone.AddComponent<BoxCollider>().isTrigger = true;
            _zone = zone.AddComponent<FallDetector>();
            _player = CreateActor(Side.Player);
            _opponent = CreateActor(Side.Opponent);
            _spawn1 = CreateObject("SpawnPoint_01").transform;
            _spawn2 = CreateObject("SpawnPoint_02").transform;
            _spawn1.position = new Vector3(-3f, 1f, 0f);
            _spawn2.position = new Vector3(3f, 1f, 0f);
            _manager = CreateObject("Manager").AddComponent<MatchManager>();
            var data = new SerializedObject(_manager);
            data.FindProperty("_config").objectReferenceValue = _config;
            data.FindProperty("_fallDetector").objectReferenceValue = _zone;
            data.FindProperty("_player").objectReferenceValue = _player;
            data.FindProperty("_opponent").objectReferenceValue = _opponent;
            data.FindProperty("_playerSpawn").objectReferenceValue = _spawn1;
            data.FindProperty("_opponentSpawn").objectReferenceValue = _spawn2;
            data.ApplyModifiedPropertiesWithoutUndo();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
            Object.DestroyImmediate(_config);
        }

        [Test]
        public void BatDau_LaySoMangTuConfigVaBaoDuHaiBen()
        {
            SetConfig(5, 1.25f);
            var sides = new List<Side>();
            _manager.LivesChanged += (side, lives) =>
            {
                sides.Add(side);
                Assert.AreEqual(5, lives);
            };
            _manager.StartMatch();

            Assert.IsTrue(_manager.IsRunning);
            CollectionAssert.AreEquivalent(new[] { Side.Player, Side.Opponent }, sides);
            Assert.AreEqual(5, _manager.LivesOf(Side.Player));
            Assert.AreEqual(5, _manager.LivesOf(Side.Opponent));
        }

        [TestCase(Side.Player, Side.Opponent)]
        [TestCase(Side.Opponent, Side.Player)]
        public void MotLanRoi_ChiTruMotMang_HoiSinhDungCho_VaRoiLai(Side side, Side other)
        {
            Fighter actor = side == Side.Player ? _player : _opponent;
            Transform spawn = side == Side.Player ? _spawn1 : _spawn2;
            _manager.StartMatch();
            var changes = new List<int>();
            _manager.LivesChanged += (who, count) =>
            {
                Assert.AreEqual(side, who);
                changes.Add(count);
            };

            Rigidbody body = actor.GetComponent<Rigidbody>();
            body.position = _zone.transform.position;
            body.linearVelocity = new Vector3(1f, -10f, 0f);
            body.angularVelocity = Vector3.right;
            Assert.IsTrue(Fall(actor));
            Assert.IsFalse(Fall(actor));
            Assert.IsFalse(actor.gameObject.activeSelf);
            Assert.AreEqual(2, _manager.LivesOf(side));

            for (int i = 0; i < 99; i++)
            {
                _manager.TickRespawns(0.02f);
            }

            Assert.IsTrue(actor.IsRespawning);
            _manager.TickRespawns(0.02f);
            Assert.IsTrue(actor.gameObject.activeSelf);
            Assert.IsFalse(actor.IsRespawning);
            Assert.Less(Vector3.Distance(actor.transform.position, spawn.position), 0.001f);
            Assert.Less(body.linearVelocity.sqrMagnitude, 0.000001f);
            Assert.Less(body.angularVelocity.sqrMagnitude, 0.000001f);
            Assert.IsTrue(Fall(actor));
            CollectionAssert.AreEqual(new[] { 2, 1 }, changes);
            Assert.AreEqual(1, _manager.LivesOf(side));
            Assert.AreEqual(3, _manager.LivesOf(other));
        }

        [Test]
        public void HaiBenRoiLechNhau_ChoHoiSinhDocLap()
        {
            SetConfig(3, 1.25f);
            _manager.StartMatch();
            Assert.IsTrue(Fall(_player));
            _manager.TickRespawns(0.5f);
            Assert.IsTrue(Fall(_opponent));
            _manager.TickRespawns(0.75f);
            Assert.IsFalse(_player.IsRespawning);
            Assert.IsTrue(_opponent.IsRespawning);
            _manager.TickRespawns(0.5f);
            Assert.IsFalse(_opponent.IsRespawning);
            Assert.AreEqual(2, _manager.LivesOf(Side.Player));
            Assert.AreEqual(2, _manager.LivesOf(Side.Opponent));
        }

        [Test]
        public void HaiBenMatMangCuoiCungBuoc_GhiNhanCaHaiVaKhongHoiSinh()
        {
            SetConfig(1, 2f);
            _manager.StartMatch();
            Assert.IsTrue(Fall(_player));
            Assert.IsTrue(Fall(_opponent));
            _manager.TickRespawns(10f);
            Assert.IsTrue(_player.IsEliminated);
            Assert.IsTrue(_opponent.IsEliminated);
            Assert.IsFalse(_player.gameObject.activeSelf);
            Assert.IsFalse(_opponent.gameObject.activeSelf);
            Assert.IsFalse(Fall(_player));
            Assert.AreEqual(0, _manager.LivesOf(Side.Player));
            Assert.AreEqual(0, _manager.LivesOf(Side.Opponent));
        }

        [Test]
        public void DungTran_KhongHoiSinhVaKhongNhanThemLuotRoi()
        {
            _manager.StartMatch();
            Assert.IsTrue(Fall(_player));
            _manager.StopMatch();
            _manager.TickRespawns(5f);
            Assert.IsFalse(_manager.IsRunning);
            Assert.IsFalse(_player.gameObject.activeSelf);
            Assert.IsFalse(Fall(_opponent));
            Assert.AreEqual(2, _manager.LivesOf(Side.Player));
            Assert.AreEqual(3, _manager.LivesOf(Side.Opponent));
        }

        [Test]
        public void ChoiLai_XoaTrangThaiBiLoaiVaMoLaiPhatHienRoi()
        {
            SetConfig(1, 2f);
            _manager.StartMatch();
            Assert.IsTrue(Fall(_player));
            Assert.IsTrue(_player.IsEliminated);
            SetConfig(3, 2f);
            _manager.StartMatch();
            Assert.IsFalse(_player.IsEliminated);
            Assert.IsTrue(_player.gameObject.activeSelf);
            Assert.AreEqual(3, _manager.LivesOf(Side.Player));
            Assert.IsTrue(Fall(_player));
            Assert.AreEqual(2, _manager.LivesOf(Side.Player));
        }

        [Test]
        public void ChoBangKhong_VanChiMoLaiTuBuocVatLyTiepTheo()
        {
            SetConfig(3, 0f);
            _manager.StartMatch();
            Assert.IsTrue(Fall(_player));
            Assert.IsFalse(Fall(_player));
            _manager.TickRespawns(0.02f);
            Assert.IsTrue(_player.gameObject.activeSelf);
            Assert.AreEqual(2, _manager.LivesOf(Side.Player));
        }

        [Test]
        public void DoiThuGanNhamPlayer_BaoLoiVaDungKhoiDong()
        {
            var data = new SerializedObject(_opponent);
            data.FindProperty("_side").intValue = (int)Side.Player;
            data.ApplyModifiedPropertiesWithoutUndo();
            LogAssert.Expect(LogType.Error,
                "MatchManager: Gan dung hai Fighter va dat Side la Player, Opponent.");
            _manager.StartMatch();
            Assert.IsFalse(_manager.IsRunning);
            Assert.IsFalse(Fall(_player));
        }

        [TestCase(Side.Player, MatchResult.OpponentWin)]
        [TestCase(Side.Opponent, MatchResult.PlayerWin)]
        public void HetMang_DungDongHoVaKhongTruMangSauKetThuc(Side loser, MatchResult expected)
        {
            SetConfig(1, 2f);
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            _manager.TickMatch(1f);
            float remaining = _manager.Remaining;
            Assert.IsTrue(Fall(loser == Side.Player ? _player : _opponent));
            _manager.TickMatch(0.02f);
            Assert.IsFalse(_manager.IsRunning);
            Assert.IsFalse(Fall(loser == Side.Player ? _opponent : _player));
            _manager.TickMatch(remaining);
            Assert.AreEqual(remaining, _manager.Remaining);
            Assert.AreEqual(1, _manager.LivesOf(Side.Player) + _manager.LivesOf(Side.Opponent));
            CollectionAssert.AreEqual(new[] { expected }, results);
        }

        [TestCase(true)]
        [TestCase(false)]
        public void MatMangCuoiCungBuoc_HoaBatKeThuTu(bool playerFirst)
        {
            SetConfig(1, 2f);
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            Assert.IsTrue(Fall(playerFirst ? _player : _opponent));
            Assert.IsTrue(Fall(playerFirst ? _opponent : _player));
            _manager.TickMatch(0.02f);
            _manager.TickMatch(0.02f);
            CollectionAssert.AreEqual(new[] { MatchResult.Draw }, results);
        }

        [Test]
        public void HetGio_DungHoiSinhVaBaoMotLanMoiTran()
        {
            var data = new SerializedObject(_config);
            data.FindProperty("_matchDuration").floatValue = 1f;
            data.ApplyModifiedPropertiesWithoutUndo();
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            Assert.IsTrue(Fall(_player));
            _manager.TickMatch(1f);
            _manager.TickMatch(3f);
            Assert.AreEqual(0f, _manager.Remaining);
            Assert.IsFalse(_player.gameObject.activeSelf);
            Assert.IsFalse(Fall(_opponent));
            Assert.AreEqual(MatchResult.OpponentWin, _manager.Result);

            _manager.StartMatch();
            Assert.AreEqual(MatchResult.None, _manager.Result);
            Assert.AreEqual(1f, _manager.Remaining);
            _manager.TickMatch(1f);
            CollectionAssert.AreEqual(new[] { MatchResult.OpponentWin, MatchResult.Draw }, results);
        }

        [TestCase(0, MatchResult.Draw)]
        [TestCase(1, MatchResult.OpponentWin)]
        [TestCase(2, MatchResult.PlayerWin)]
        public void M1_TimeoutWithRespawnAndReplay_OnlyOneResult(int falling, MatchResult expected)
        {
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            Assert.AreEqual(600f, _manager.Remaining);
            _manager.TickMatch(599.75f);
            if (falling != 0)
            {
                var actor = falling == 1 ? _player : _opponent;
                Assert.IsTrue(Fall(actor));
                Assert.IsFalse(Fall(actor));
                Assert.AreEqual(2, _manager.LivesOf(actor.Side));
            }
            _manager.TickMatch(.25f);
            Assert.AreEqual(0f, _manager.Remaining);
            _manager.TickMatch(10f);
            _manager.TickRespawns(10f);
            Assert.IsFalse(_manager.IsRunning);
            CollectionAssert.AreEqual(new[] { expected }, results);
            _manager.StartMatch();
            Assert.AreEqual(3, _manager.LivesOf(Side.Player));
            Assert.AreEqual(3, _manager.LivesOf(Side.Opponent));
            _manager.TickMatch(601f);
            _manager.TickMatch(1f);
            CollectionAssert.AreEqual(new[] { expected, MatchResult.Draw }, results);
        }

        [TestCase(true, MatchResult.OpponentWin)]
        [TestCase(false, MatchResult.PlayerWin)]
        public void M1_LastLifeAtDeadline_EndsOnce(bool playerFalls, MatchResult expected)
        {
            SetConfig(1, 2f);
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            _manager.TickMatch(_manager.Remaining - .01f);
            float remaining = _manager.Remaining;
            Assert.IsTrue(Fall(playerFalls ? _player : _opponent));
            _manager.TickMatch(.02f);
            Assert.AreEqual(remaining, _manager.Remaining);
            _manager.TickMatch(600f);
            Assert.AreEqual(remaining, _manager.Remaining);
            Assert.IsFalse(_manager.IsRunning);
            CollectionAssert.AreEqual(new[] { expected }, results);
        }

        [TestCase(Side.Player, MatchResult.OpponentWin)]
        [TestCase(Side.Opponent, MatchResult.PlayerWin)]
        public void M1_RespawnAtDeadline_NoLateRespawnOrSecondResult(Side side, MatchResult expected)
        {
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            var actor = side == Side.Player ? _player : _opponent;
            _manager.TickMatch(598f);
            Assert.IsTrue(Fall(actor));
            _manager.TickMatch(1.75f);
            Assert.IsTrue(actor.IsRespawning);
            Assert.IsEmpty(results);
            _manager.TickMatch(.25f);
            _manager.TickRespawns(2f);
            _manager.TickMatch(1f);
            Assert.AreEqual(0f, _manager.Remaining);
            Assert.IsFalse(actor.gameObject.activeSelf);
            Assert.AreEqual(2, _manager.LivesOf(side));
            CollectionAssert.AreEqual(new[] { expected }, results);
        }

        [TestCase(Side.Player)]
        [TestCase(Side.Opponent)]
        public void M1_RestartDuringRespawn_NoStaleTimerOrDuplicateListener(Side side)
        {
            var actor = side == Side.Player ? _player : _opponent;
            var changes = new List<int>();
            var results = new List<MatchResult>();
            _manager.LivesChanged += (who, left) => { if (who == side) changes.Add(left); };
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            Assert.IsTrue(Fall(actor));
            _manager.TickMatch(1.5f);
            _manager.StartMatch();
            Assert.IsTrue(actor.gameObject.activeSelf);
            Assert.IsFalse(actor.IsRespawning);
            Assert.AreEqual(600f, _manager.Remaining);
            Assert.IsTrue(Fall(actor));
            Assert.IsFalse(Fall(actor));
            _manager.TickMatch(.5f);
            Assert.IsFalse(actor.gameObject.activeSelf);
            _manager.TickMatch(1.5f);
            Assert.IsTrue(actor.gameObject.activeSelf);
            CollectionAssert.AreEqual(new[] { 3, 2, 3, 2 }, changes);
            Assert.IsEmpty(results);
        }

        [Test]
        public void M1_FullDurationInPhysicsSteps_OneDrawAndFrozenState()
        {
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            for (int i = 0; i < 29999; i++) _manager.TickMatch(.02f);
            Assert.IsEmpty(results);
            Assert.Greater(_manager.Remaining, 0f);
            // Allow one physics step of floating-point rounding, as in MatchTimerTests.
            _manager.TickMatch(.02f);
            _manager.TickMatch(.02f);
            Assert.AreEqual(0f, _manager.Remaining);
            Assert.IsFalse(_manager.IsRunning);
            Assert.IsFalse(Fall(_player));
            Assert.IsFalse(Fall(_opponent));
            for (int i = 0; i < 100; i++) _manager.TickMatch(.02f);
            Assert.AreEqual(3, _manager.LivesOf(Side.Player));
            Assert.AreEqual(3, _manager.LivesOf(Side.Opponent));
            CollectionAssert.AreEqual(new[] { MatchResult.Draw }, results);
        }

        [Test]
        public void M1_BothLoseThreeLives_TwoRespawnsAndOneDraw()
        {
            var results = new List<MatchResult>();
            _manager.MatchEnded += results.Add;
            _manager.StartMatch();
            for (int left = 2; left >= 0; left--)
            {
                Assert.IsTrue(Fall(_player));
                Assert.IsTrue(Fall(_opponent));
                Assert.IsFalse(Fall(_player));
                Assert.IsFalse(Fall(_opponent));
                Assert.AreEqual(left, _manager.LivesOf(Side.Player));
                Assert.AreEqual(left, _manager.LivesOf(Side.Opponent));
                _manager.TickMatch(2f);
                if (left > 0)
                {
                    Assert.IsEmpty(results);
                    Assert.IsTrue(_player.gameObject.activeSelf);
                    Assert.IsTrue(_opponent.gameObject.activeSelf);
                }
            }
            _manager.TickMatch(600f);
            _manager.TickRespawns(2f);
            Assert.IsTrue(_player.IsEliminated && _opponent.IsEliminated);
            CollectionAssert.AreEqual(new[] { MatchResult.Draw }, results);
        }

        private bool Fall(Fighter fighter)
        {
            return _zone.TryReportFall(fighter.GetComponent<BoxCollider>());
        }

        private GameObject CreateObject(string name)
        {
            var instance = new GameObject(name);
            instance.transform.SetParent(_root.transform, false);
            return instance;
        }

        private Fighter CreateActor(Side side)
        {
            GameObject actor = CreateObject(side.ToString());
            Fighter fighter = actor.AddComponent<Fighter>();
            actor.AddComponent<BoxCollider>();
            var data = new SerializedObject(fighter);
            data.FindProperty("_side").intValue = (int)side;
            data.ApplyModifiedPropertiesWithoutUndo();
            return fighter;
        }

        private void SetConfig(int lives, float delay)
        {
            var data = new SerializedObject(_config);
            data.FindProperty("_livesPerMatch").intValue = lives;
            data.FindProperty("_respawnDelay").floatValue = delay;
            data.ApplyModifiedPropertiesWithoutUndo();
        }
    }
}
