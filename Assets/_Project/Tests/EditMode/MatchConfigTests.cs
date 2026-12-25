using DuAnMa.Match;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;

namespace DuAnMa.Tests
{
    public sealed class MatchConfigTests
    {
        [Test]
        public void CauHinhM1_AssetCoBaMangMoiBenVaThoiGianHopLe()
        {
            const string path = "Assets/_Project/Settings/Match/SO_MatchConfig.asset";
            var config = AssetDatabase.LoadAssetAtPath<MatchConfig>(path);
            Assert.IsNotNull(config, "Khong tim thay cau hinh M1 tai " + path);
            Assert.AreEqual(600f, config.MatchDuration);
            Assert.AreEqual(3, config.LivesPerMatch);
            Assert.IsTrue(config.RespawnDelay >= 0f && !float.IsInfinity(config.RespawnDelay));
        }

        [Test]
        public void ThayDoiTrongInspector_DocDungGiaTriVaKhoiTaoHaiBen()
        {
            // Sua mot ban tam, khong thay doi asset chung cua nhom.
            var config = ScriptableObject.CreateInstance<MatchConfig>();
            try
            {
                var data = new SerializedObject(config);
                data.FindProperty("_livesPerMatch").intValue = 5;
                data.FindProperty("_respawnDelay").floatValue = 1.25f;
                data.ApplyModifiedPropertiesWithoutUndo();

                var lives = new LifeSystem(config.LivesPerMatch);
                Assert.AreEqual(5, lives.LivesOf(Side.Player));
                Assert.AreEqual(5, lives.LivesOf(Side.Opponent));
                Assert.AreEqual(1.25f, config.RespawnDelay);
            }
            finally
            {
                Object.DestroyImmediate(config);
            }
        }
    }
}
