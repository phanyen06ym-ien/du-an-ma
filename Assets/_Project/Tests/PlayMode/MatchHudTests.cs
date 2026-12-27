#if UNITY_EDITOR
using System.Collections;
using DuAnMa.Gameplay;
using DuAnMa.Match;
using DuAnMa.Physics;
using DuAnMa.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace DuAnMa.Tests
{
    public sealed class MatchHudTests
    {
        private const string Path = "Assets/_Project/Scenes/Development/SC_LifeTest.unity";
        private MatchManager _match;
        private Button _button;
        private Fighter _player;
        private Fighter _opponent;
        private FallDetector _zone;

        [UnitySetUp]
        public IEnumerator Load()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Path,
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;
            _match = Object.FindFirstObjectByType<MatchHud>().GetComponent<MatchManager>();
            _button = _match.GetComponentInChildren<Button>(true);
            _zone = Object.FindFirstObjectByType<FallDetector>();
            foreach (var fighter in Object.FindObjectsByType<Fighter>(FindObjectsSortMode.None))
            {
                if (fighter.Side == Side.Player)
                {
                    _player = fighter;
                }
                else
                {
                    _opponent = fighter;
                }
            }
        }

        [UnityTearDown]
        public IEnumerator Unload()
        {
            yield return SceneManager.UnloadSceneAsync(Path);
        }

        private string Read(string name)
        {
            foreach (var label in _match.GetComponentsInChildren<Text>())
            {
                if (label.name == name)
                {
                    return label.text;
                }
            }

            Assert.Fail(name);
            return null;
        }

        [UnityTest]
        public IEnumerator BackgroundWaitsForConfirmation()
        {
            var hud = _match.GetComponent<MatchHud>();
            float original = Time.timeScale;
            try
            {
                Time.timeScale = .75f;
                Assert.IsTrue(_zone.TryReportFall(_player.GetComponent<Collider>()));
                float remaining = _match.Remaining;
                hud.SendMessage("OnApplicationFocus", false);
                hud.SendMessage("OnApplicationPause", true);
                Assert.AreEqual(0f, Time.timeScale);
                _button.onClick.Invoke();
                Assert.AreEqual(0f, Time.timeScale);
                hud.SendMessage("OnApplicationPause", false);
                hud.SendMessage("OnApplicationFocus", true);
                yield return new WaitForSecondsRealtime(.15f);
                Assert.AreEqual("Tiếp tục", Read("Caption"));
                Assert.AreEqual(remaining, _match.Remaining);
                Assert.AreEqual(2, _match.LivesOf(Side.Player));
                Assert.IsTrue(_player.IsRespawning);
                _button.onClick.Invoke();
                Assert.AreEqual(.75f, Time.timeScale);
                yield return new WaitForFixedUpdate();
                yield return null;
                Assert.Less(_match.Remaining, remaining);
                hud.SendMessage("OnApplicationPause", true);
                hud.enabled = false;
                Assert.AreEqual(.75f, Time.timeScale);
            }
            finally
            {
                Time.timeScale = original;
            }
        }

        [Test]
        public void LosingFocusAfterMatchKeepsResult()
        {
            _match.TickMatch(600);
            _match.SendMessage("OnApplicationFocus", false);
            _match.SendMessage("OnApplicationFocus", true);
            Assert.AreEqual("Hòa", Read("Result"));
            Assert.AreEqual("Chơi lại", Read("Caption"));
        }

        [UnityTest]
        public IEnumerator ClockAndLivesFollowMatch()
        {
            _match.StartMatch();
            yield return null;
            Assert.AreEqual("10:00", Read("Clock"));
            Assert.IsTrue(_zone.TryReportFall(_player.GetComponent<Collider>()));
            _match.TickMatch(1);
            yield return null;
            Assert.AreEqual("09:59", Read("Clock"));
            Assert.AreEqual("BẠN   2", Read("Player"));
            Assert.AreEqual("ĐỐI THỦ   3", Read("Opponent"));
        }

        [Test]
        public void ReplayResetsBothFightersAndShowsOneResult()
        {
            _match.StartMatch();
            Vector3 start = GameObject.Find("SpawnPoint_01").transform.position;
            Vector3 other = GameObject.Find("SpawnPoint_02").transform.position;
            foreach (string result in new[] { "Thắng", "Thua", "Hòa" })
            {
                if (result != "Hòa")
                {
                    Fighter loser = result == "Thắng" ? _opponent : _player;
                    Assert.IsTrue(_zone.TryReportFall(loser.GetComponent<Collider>()));
                }

                _match.TickMatch(600);
                Assert.AreEqual(result, Read("Result"));
                Assert.AreEqual("Chơi lại", Read("Caption"));
                Assert.AreEqual(1, _match.GetComponentsInChildren<Button>().Length);
                _button.onClick.Invoke();
                Assert.IsFalse(_button.gameObject.activeInHierarchy);
                Assert.AreEqual(600, _match.Remaining);
                Assert.AreEqual(3, _match.LivesOf(Side.Player));
                Assert.AreEqual(3, _match.LivesOf(Side.Opponent));
                Assert.AreEqual(start, _player.GetComponent<Rigidbody>().position);
                Assert.AreEqual(other, _opponent.GetComponent<Rigidbody>().position);
            }
        }
    }
}
#endif
