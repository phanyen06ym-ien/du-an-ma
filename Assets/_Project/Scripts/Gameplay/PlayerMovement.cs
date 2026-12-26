using UnityEngine;
using UnityEngine.InputSystem;

namespace DuAnMa.Gameplay
{
    // Di chuyen nhan vat bang vat ly theo huong cua action Move.
    // Joystick ao, tay cam va WASD deu di vao cung action nay.
    [DisallowMultipleComponent]
    [RequireComponent(typeof(Rigidbody))]
    public sealed class PlayerMovement : MonoBehaviour
    {
        [SerializeField] private InputActionReference _moveAction;
        [SerializeField, Min(0f)] private float _moveSpeed = 5f;
        [SerializeField, Min(0f)] private float _acceleration = 40f;

        private Rigidbody _rigidbody;

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void OnEnable()
        {
            if (_moveAction == null)
            {
                Debug.LogError("PlayerMovement: chua gan action Move trong Inspector.", this);
                enabled = false;
                return;
            }

            // Action dung chung ca project nen khong Disable khi nhan vat tat.
            _moveAction.action.Enable();
        }

        private void OnApplicationFocus(bool focused)
        {
            if (!focused)
            {
                _moveAction?.action?.Reset();
            }
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused)
            {
                _moveAction?.action?.Reset();
            }
        }

        private void FixedUpdate()
        {
            Vector2 input = Vector2.ClampMagnitude(_moveAction.action.ReadValue<Vector2>(), 1f);
            Vector3 targetVelocity = new Vector3(input.x, 0f, input.y) * _moveSpeed;

            // Chi chinh van toc ngang; truc Y de trong luc lo.
            // Gioi han gia toc de luc day tu ben ngoai van co tac dung.
            Vector3 velocityChange = targetVelocity - _rigidbody.linearVelocity;
            velocityChange.y = 0f;
            velocityChange = Vector3.ClampMagnitude(velocityChange, _acceleration * Time.fixedDeltaTime);
            _rigidbody.AddForce(velocityChange, ForceMode.VelocityChange);
        }
    }
}
