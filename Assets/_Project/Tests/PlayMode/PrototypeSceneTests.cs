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
        public IEnumerator ConstructionArenaKeepsSpawnAndCameraAfterEdgeFall()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Path,
                new LoadSceneParameters(LoadSceneMode.Additive));
            yield return null;

            var roots = SceneManager.GetSceneByPath(Path).GetRootGameObjects();
            var floor = roots.Single(root => root.name == "Arena").GetComponentsInChildren<Collider>().Single();
            Assert.IsInstanceOf<BoxCollider>(floor);
            Assert.IsFalse(floor.isTrigger);
            Assert.AreEqual(new Vector3(12, 1, 12), floor.bounds.size);
            Assert.AreEqual(0f, floor.bounds.max.y, 0.001f);
            Assert.AreEqual("ConstructionArena", floor.GetComponent<MeshFilter>().sharedMesh.name);
            var zone = roots.Single(root => root.name == "KillZone").GetComponent<BoxCollider>();
            Assert.IsTrue(zone.isTrigger);
            Assert.Less(zone.bounds.max.y, floor.bounds.min.y);

            var fighters = roots.SelectMany(root => root.GetComponentsInChildren<Fighter>()).ToArray();
            var player = fighters.Single(f => f.Side == Side.Player);
            var bot = fighters.Single(f => f.Side == Side.Opponent);
            var match = roots.SelectMany(root => root.GetComponentsInChildren<MatchManager>()).Single();
            var follow = roots.SelectMany(root => root.GetComponentsInChildren<LocalPlayerCamera>()).Single();
            var camera = follow.GetComponentInChildren<Camera>();
            var spawn = player.transform.position;
            Assert.AreEqual(-3f, spawn.x, 0.01f);
            Assert.AreEqual(3f, bot.transform.position.x, 0.01f);
            foreach (var fighter in fighters)
                Assert.IsTrue(floor.Raycast(new Ray(fighter.transform.position, Vector3.down), out _, 1f));

            var body = player.GetComponent<Rigidbody>();
            body.position = new Vector3(-5.55f, 0.6f, 0);
            yield return new WaitForSeconds(0.55f);
            Assert.AreEqual(3, match.LivesOf(Side.Player));
            AssertVisible(camera, player.transform.position);

            // Drop beyond the support polygon and let gravity cross the real trigger.
            body.position = new Vector3(-6.9f, 0.6f, 0);
            for (int i = 0; i < 100 && !player.IsRespawning; i++)
                yield return new WaitForFixedUpdate();
            Assert.IsTrue(player.IsRespawning);
            yield return new WaitForFixedUpdate();
            Assert.AreEqual(2, match.LivesOf(Side.Player));
            Assert.AreEqual(3, match.LivesOf(Side.Opponent));
            Assert.Greater(camera.transform.position.y, floor.bounds.max.y + 5f);
            match.TickRespawns(3f);
            yield return new WaitForFixedUpdate();
            yield return null;
            yield return null;
            Assert.IsFalse(player.IsRespawning);
            Assert.AreEqual(2, match.LivesOf(Side.Player));
            Assert.AreEqual(spawn.x, player.transform.position.x, 0.05f);
            Assert.AreEqual(spawn.z, player.transform.position.z, 0.05f);
            Assert.AreEqual(player.transform, follow.Target);
            Assert.AreEqual(spawn.x, camera.transform.position.x, 0.15f);
            AssertVisible(camera, player.transform.position);
        }

        private static void AssertVisible(Camera camera, Vector3 position)
        {
            var point = camera.WorldToViewportPoint(position);
            Assert.Greater(point.z, 0f);
            Assert.That(point.x, Is.InRange(0.1f, 0.9f));
            Assert.That(point.y, Is.InRange(0.1f, 0.9f));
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
