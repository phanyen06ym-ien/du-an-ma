using System.Collections.Generic;
using DuAnMa.Gameplay;
using DuAnMa.Match;
using DuAnMa.Physics;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DuAnMa.Tests
{
    public sealed class FallDetectorTests
    {
        private GameObject _root;
        private FallDetector _detector;
        private Fighter _player;
        private BoxCollider _playerCollider;
        private List<Fighter> _falls;

        [SetUp]
        public void SetUp()
        {
            _root = new GameObject("Test_FallDetector");
            GameObject zone = CreateObject("KillZone");
            zone.AddComponent<BoxCollider>().isTrigger = true;
            _detector = zone.AddComponent<FallDetector>();
            _falls = new List<Fighter>();
            _detector.FighterFell += _falls.Add;
            _player = CreateFighter(Side.Player);
            _playerCollider = _player.GetComponent<BoxCollider>();
        }

        [TearDown]
        public void TearDown()
        {
            Object.DestroyImmediate(_root);
        }

        [Test]
        public void ChamBangColliderConVaGoc_ChiBaoMotLanChoDungNhanVat()
        {
            var child = CreateObject("Chan", _player.transform).AddComponent<BoxCollider>();

            Assert.IsTrue(_detector.TryReportFall(child));
            Assert.IsFalse(_detector.TryReportFall(_playerCollider));
            Assert.IsFalse(_detector.TryReportFall(child));
            CollectionAssert.AreEqual(new[] { _player }, _falls);
            Assert.IsTrue(_player.gameObject.activeSelf);
        }

        [Test]
        public void HaiBenCungRoi_MoiBenDuocBaoMotLan()
        {
            Fighter opponent = CreateFighter(Side.Opponent);
            BoxCollider other = opponent.GetComponent<BoxCollider>();

            _detector.TryReportFall(_playerCollider);
            _detector.TryReportFall(other);
            _detector.TryReportFall(other);
            _detector.TryReportFall(_playerCollider);

            CollectionAssert.AreEqual(new[] { _player, opponent }, _falls);
        }

        [Test]
        public void TestCubeCoRigidbody_NhungKhongCoFighter_BoQua()
        {
            GameObject cube = CreateObject("TestCube");
            cube.AddComponent<Rigidbody>();

            Assert.IsFalse(_detector.TryReportFall(cube.AddComponent<BoxCollider>()));
            Assert.IsEmpty(_falls);
        }

        [Test]
        public void VungTanCongChamTruoc_KhongChanVaChamCuaThan()
        {
            var hitbox = CreateObject("Hitbox", _player.transform).AddComponent<BoxCollider>();
            hitbox.isTrigger = true;

            Assert.IsFalse(_detector.TryReportFall(hitbox));
            Assert.IsTrue(_detector.TryReportFall(_playerCollider));
            Assert.AreEqual(1, _falls.Count);
        }

        [Test]
        public void KillZoneTatHoacKhongPhaiTrigger_KhongBaoRoi()
        {
            BoxCollider zone = _detector.GetComponent<BoxCollider>();
            _detector.enabled = false;
            Assert.IsFalse(_detector.TryReportFall(_playerCollider));
            _detector.enabled = true;
            zone.isTrigger = false;
            Assert.IsFalse(_detector.TryReportFall(_playerCollider));
            Assert.IsEmpty(_falls);
        }

        [Test]
        public void DangChoHoiSinh_DuBiBatLaiCungKhongBaoRoi()
        {
            _player.BeginRespawn();
            _player.gameObject.SetActive(true);
            Assert.IsFalse(_detector.TryReportFall(_playerCollider));
            Assert.IsEmpty(_falls);
        }

        [Test]
        public void DaBiLoai_DuBiBatLaiCungKhongBaoRoi()
        {
            _player.Eliminate();
            _player.gameObject.SetActive(true);
            Assert.IsFalse(_detector.TryReportFall(_playerCollider));
            Assert.IsEmpty(_falls);
        }

        [Test]
        public void ChuaCoNguoiNghe_KhongKhoaNhanVat()
        {
            _detector.FighterFell -= _falls.Add;
            Assert.IsFalse(_detector.TryReportFall(_playerCollider));
            _detector.FighterFell += _falls.Add;
            Assert.IsTrue(_detector.TryReportFall(_playerCollider));
        }

        [TestCase(Side.Player, Side.Opponent)]
        [TestCase(Side.Opponent, Side.Player)]
        public void HaiLanRoiCachNhauBoiHoiSinh_ChiTruBenRoi(Side side, Side otherSide)
        {
            Fighter actor = side == Side.Player ? _player : CreateFighter(side);
            BoxCollider body = actor.GetComponent<BoxCollider>();
            var lives = new LifeSystem(3);
            Transform spawn = CreateObject("SpawnPoint").transform;
            spawn.position = new Vector3(3f, 1f, 0f);

            // Mo phong phan nhan su kien cua MatchManager.
            _detector.FighterFell += fighter =>
            {
                fighter.BeginRespawn();
                lives.LoseLife(fighter.Side);
            };

            Assert.IsTrue(_detector.TryReportFall(body));
            Assert.IsFalse(_detector.TryReportFall(body));
            Assert.AreEqual(2, lives.LivesOf(side));
            actor.PlaceAt(spawn);
            _detector.RearmAfterSpawn(actor);

            Assert.IsTrue(_detector.TryReportFall(body));
            Assert.AreEqual(1, lives.LivesOf(side));
            Assert.AreEqual(3, lives.LivesOf(otherSide));
            Assert.AreEqual(2, _falls.Count);
        }

        [Test]
        public void ChoiLai_NhanVatTungBiLoaiCoTheRoiTiep()
        {
            Assert.IsTrue(_detector.TryReportFall(_playerCollider));
            _player.Eliminate();
            _player.ResetForMatch(CreateObject("SpawnPoint").transform);
            _detector.RearmAfterSpawn(_player);

            Assert.IsTrue(_detector.TryReportFall(_playerCollider));
            Assert.AreEqual(2, _falls.Count);
        }

        private Fighter CreateFighter(Side side)
        {
            GameObject actor = CreateObject(side.ToString());
            Fighter fighter = actor.AddComponent<Fighter>();
            actor.AddComponent<BoxCollider>();
            var data = new SerializedObject(fighter);
            data.FindProperty("_side").intValue = (int)side;
            data.ApplyModifiedPropertiesWithoutUndo();
            return fighter;
        }

        private GameObject CreateObject(string name, Transform parent = null)
        {
            var instance = new GameObject(name);
            instance.transform.SetParent(parent == null ? _root.transform : parent, false);
            return instance;
        }
    }
}
