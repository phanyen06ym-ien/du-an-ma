#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using DuAnMa.Gameplay;
using DuAnMa.Match;
using DuAnMa.UI;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using UnityEngine.UI;

namespace DuAnMa.Tests
{
    public sealed class PrototypeSceneTests
    {
        private const string Path = "Assets/_Project/Scenes/Gameplay/SC_Prototype.unity";

        [UnityTearDown]
        public IEnumerator Unload()
        {
            if (SceneManager.GetSceneByPath(Path).isLoaded)
            {
                yield return SceneManager.UnloadSceneAsync(Path);
            }
        }

        [UnityTest]
        public IEnumerator PrototypeStartsRespawnsAndReplays()
        {
            Assert.AreEqual(Path, SceneUtility.GetScenePathByBuildIndex(0));
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Path,
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;

            var roots = SceneManager.GetSceneByPath(Path).GetRootGameObjects();
            var fighters = roots.SelectMany(root => root.GetComponentsInChildren<Fighter>()).ToArray();
            Assert.AreEqual(2, fighters.Length);
            var player = fighters.Single(fighter => fighter.Side == Side.Player);
            var opponent = fighters.Single(fighter => fighter.Side == Side.Opponent);
            var camera = roots.SelectMany(root => root.GetComponentsInChildren<LocalPlayerCamera>()).Single();
            Assert.AreEqual(player.transform, camera.Target);
            Assert.IsTrue(roots.SelectMany(root => root.GetComponentsInChildren<MovementStick>()).Single().isActiveAndEnabled);
            var hud = roots.SelectMany(root => root.GetComponentsInChildren<MatchHud>()).Single();
            var match = hud.GetComponent<MatchManager>();
            Assert.IsTrue(match.IsRunning);
            Assert.AreEqual(3, match.LivesOf(Side.Player));
            Assert.AreEqual(3, match.LivesOf(Side.Opponent));

            // Dung trigger that cua scene thay vi goi truc tiep ham tru mang.
            var body = opponent.GetComponent<Rigidbody>();
            var zone = roots.Single(root => root.name == "KillZone");
            for (int left = 2; left >= 0; left--)
            {
                body.position = zone.transform.position;
                yield return new WaitForFixedUpdate();
                yield return new WaitForFixedUpdate();
                Assert.AreEqual(left, match.LivesOf(Side.Opponent));
                if (left > 0)
                {
                    Assert.IsTrue(opponent.IsRespawning);
                    match.TickRespawns(3f);
                    Assert.IsTrue(opponent.gameObject.activeInHierarchy);
                    yield return new WaitForFixedUpdate();
                }
            }

            Assert.AreEqual(MatchResult.PlayerWin, match.Result);
            hud.GetComponentsInChildren<Button>().Single().onClick.Invoke();
            Assert.IsTrue(match.IsRunning);
            Assert.AreEqual(600, match.Remaining);
            Assert.AreEqual(3, match.LivesOf(Side.Opponent));
            Assert.IsTrue(opponent.gameObject.activeInHierarchy);
        }
    }
}
#endif
