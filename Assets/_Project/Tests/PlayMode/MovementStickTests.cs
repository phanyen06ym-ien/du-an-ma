#if UNITY_EDITOR
using System.Collections;
using DuAnMa.Gameplay;
using NUnit.Framework;
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.TestTools;

namespace DuAnMa.Tests
{
    public sealed class MovementStickTests
    {
        private GameObject _ui;
        private GameObject _player;
        private GameObject _handle;
        private InputAction _move;
        private PointerEventData _touch;
        private Vector2 _center;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _ui = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/UI/PF_VirtualJoystick.prefab"));
            _player = Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(
                "Assets/_Project/Prefabs/Characters/PF_Player.prefab"));
            _player.GetComponent<Rigidbody>().useGravity = false;
            var movement = new SerializedObject(_player.GetComponent<PlayerMovement>());
            _move = ((InputActionReference)movement.FindProperty("_moveAction").objectReferenceValue).action;
            _handle = _ui.GetComponentInChildren<MovementStick>().gameObject;
            _touch = new PointerEventData(null) { pointerId = 1 };
            yield return null;
            _center = _handle.GetComponent<RectTransform>().anchoredPosition;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Object.Destroy(_ui);
            Object.Destroy(_player);
            yield return null;
        }

        private void Drag(Vector2 direction)
        {
            _touch.position = new Vector2(200f, 200f);
            ExecuteEvents.Execute(_handle, _touch, ExecuteEvents.pointerDownHandler);
            _touch.position += direction * 500f;
            ExecuteEvents.Execute(_handle, _touch, ExecuteEvents.dragHandler);
        }

        private void Notify(string message, bool value)
        {
            _player.SendMessage(message, value);
            _handle.SendMessage(message, value);
        }

        private void AssertReleased()
        {
            Assert.IsTrue(_move.enabled);
            Assert.AreEqual(Vector2.zero, _move.ReadValue<Vector2>());
            Assert.AreEqual(_center, _handle.GetComponent<RectTransform>().anchoredPosition);
        }

        [UnityTest]
        public IEnumerator ThaTay_XoaLenhCaHuongThangVaCheo()
        {
            foreach (var direction in new[] { Vector2.right, Vector2.left, Vector2.up, Vector2.down, Vector2.one })
            {
                Drag(direction);
                yield return null;
                Assert.Greater(Vector2.Dot(_move.ReadValue<Vector2>(), direction.normalized), 0.9f);
                ExecuteEvents.Execute(_handle, _touch, ExecuteEvents.pointerUpHandler);
                yield return null;
                AssertReleased();
            }
        }

        [UnityTest]
        public IEnumerator MatTieuDiem_BoDragCuVaNhanLanChamMoi()
        {
            return CheckInterruption("OnApplicationFocus", false);
        }

        [UnityTest]
        public IEnumerator TamNgung_BoDragCuVaNhanLanChamMoi()
        {
            return CheckInterruption("OnApplicationPause", true);
        }

        private IEnumerator CheckInterruption(string message, bool lost)
        {
            Drag(Vector2.right);
            yield return null;
            Assert.Greater(_move.ReadValue<Vector2>().x, 0.9f);
            Notify(message, lost);
            AssertReleased();
            yield return null;
            Notify(message, !lost);
            ExecuteEvents.Execute(_handle, _touch, ExecuteEvents.dragHandler);
            yield return null;
            AssertReleased();
            Drag(Vector2.left);
            yield return null;
            Assert.Less(_move.ReadValue<Vector2>().x, -0.9f);
        }

        [UnityTest]
        public IEnumerator NhanLaiTieuDiem_NhungVanTamNgung_ChuaNhanLenh()
        {
            Drag(Vector2.up);
            yield return null;
            Notify("OnApplicationFocus", false);
            Notify("OnApplicationPause", true);
            Notify("OnApplicationFocus", true);
            Drag(Vector2.right);
            yield return null;
            AssertReleased();
            Notify("OnApplicationPause", false);
            Drag(Vector2.down);
            yield return null;
            Assert.Less(_move.ReadValue<Vector2>().y, -0.9f);
        }
    }
}
#endif
