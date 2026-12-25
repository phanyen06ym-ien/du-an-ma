using System;
using DuAnMa.Gameplay;
using DuAnMa.Match;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DuAnMa.Tests
{
    public sealed class FighterTests
    {
        private GameObject _actor;
        private Fighter _fighter;
        private Transform _spawn;

        [SetUp]
        public void SetUp()
        {
            _actor = new GameObject("Test_Fighter");
            _fighter = _actor.AddComponent<Fighter>();
            _spawn = new GameObject("Test_Spawn").transform;
            _spawn.SetPositionAndRotation(new Vector3(-3f, 0.6f, 0f), Quaternion.Euler(0f, 90f, 0f));
        }

        [TearDown]
        public void TearDown()
        {
            UnityEngine.Object.DestroyImmediate(_actor);
            UnityEngine.Object.DestroyImmediate(_spawn.gameObject);
        }

        [TestCase(Side.Player)]
        [TestCase(Side.Opponent)]
        public void GanBenTrongInspector_DocDungBenVaCoRigidbody(Side side)
        {
            var data = new SerializedObject(_fighter);
            data.FindProperty("_side").intValue = (int)side;
            data.ApplyModifiedPropertiesWithoutUndo();

            Assert.AreEqual(side, _fighter.Side);
            Assert.IsNotNull(_actor.GetComponent<Rigidbody>());
            Assert.IsFalse(_fighter.IsRespawning);
            Assert.IsFalse(_fighter.IsEliminated);
        }

        [Test]
        public void BaoRoiHaiLan_VanChiChoHoiSinh()
        {
            _fighter.BeginRespawn();
            _fighter.BeginRespawn();

            Assert.IsTrue(_fighter.IsRespawning);
            Assert.IsFalse(_fighter.IsEliminated);
            Assert.IsFalse(_actor.activeSelf);
        }

        [Test]
        public void HoiSinh_DungViTriVaHuong_CoTheRoiTiep()
        {
            _fighter.BeginRespawn();
            _fighter.PlaceAt(_spawn);

            Assert.IsTrue(_actor.activeSelf);
            Assert.IsFalse(_fighter.IsRespawning);
            Assert.IsFalse(_fighter.IsEliminated);
            Assert.Less(Vector3.Distance(_spawn.position, _actor.transform.position), 0.001f);
            Assert.Less(Quaternion.Angle(_spawn.rotation, _actor.transform.rotation), 0.1f);

            _fighter.BeginRespawn();
            Assert.IsTrue(_fighter.IsRespawning);
        }

        [Test]
        public void ThieuDiemXuatHien_KhongBatLaiNhanVatTaiKillZone()
        {
            _fighter.BeginRespawn();

            Assert.Throws<ArgumentNullException>(() => _fighter.PlaceAt(null));
            Assert.IsTrue(_fighter.IsRespawning);
            Assert.IsFalse(_actor.activeSelf);
        }

        [Test]
        public void BiLoai_BoQuaLenhHoiSinhMuon_ChoPhepChoiLai()
        {
            _fighter.BeginRespawn();
            _fighter.Eliminate();
            _fighter.BeginRespawn();
            _fighter.PlaceAt(_spawn);

            Assert.IsTrue(_fighter.IsEliminated);
            Assert.IsFalse(_fighter.IsRespawning);
            Assert.IsFalse(_actor.activeSelf);

            _fighter.ResetForMatch(_spawn);
            Assert.IsTrue(_actor.activeSelf);
            Assert.IsFalse(_fighter.IsEliminated);
            Assert.IsFalse(_fighter.IsRespawning);
        }
    }
}
