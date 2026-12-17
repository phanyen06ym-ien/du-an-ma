
using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public sealed class ArenaFallProbe : MonoBehaviour
{
    public enum ProbeState
    {
        Initializing,
        WaitingForGround,
        Pushing,
        Falling,
        Passed,
        Failed
    }

    [Header("Scene References")]
    [SerializeField] private Collider _arenaFloor;
    [SerializeField] private Collider _killZone;

    [Header("Movement Settings")]
    [SerializeField] private Vector3 _direction = Vector3.right;

    [SerializeField, Min(0.1f)]
    private float _targetSpeed = 5f;

    [SerializeField, Min(0.1f)]
    private float _acceleration = 15f;

    [Header("Ground Validation")]
    [SerializeField, Min(0.1f)]
    private float _settleDuration = 2f;

    [SerializeField, Min(0.01f)]
    private float _stableSpeed = 0.15f;

    [SerializeField, Min(0.01f)]
    private float _minimumTravel = 0.5f;

    [SerializeField, Min(0.01f)]
    private float _minimumFallDistance = 0.25f;

    [Header("Timeout Settings")]
    [SerializeField, Min(1f)]
    private float _groundTimeout = 10f;

    [SerializeField, Min(1f)]
    private float _pushTimeout = 35f;

    [SerializeField, Min(1f)]
    private float _fallTimeout = 15f;

    [Header("Runtime Status")]
    [SerializeField]
    private ProbeState _state = ProbeState.Initializing;

    private Rigidbody _body;
    private BoxCollider _box;

    private Vector3 _moveDirection;
    private Vector3 _pushStartPosition;

    private float _stateElapsed;
    private float _stableElapsed;

    private bool _isGrounded;

    public ProbeState State => _state;

    private bool IsRunning =>
        _state == ProbeState.WaitingForGround ||
        _state == ProbeState.Pushing ||
        _state == ProbeState.Falling;

    // Unity 6 and older Unity versions.
    private Vector3 BodyVelocity
    {
        get
        {
#if UNITY_6000_0_OR_NEWER
            return _body.linearVelocity;
#else
            return _body.velocity;
#endif
        }
    }

    private void Awake()
    {
        _body = GetComponent<Rigidbody>();
        _box = GetComponent<BoxCollider>();

        _state = ProbeState.Initializing;
    }

    private void Start()
    {
        string error = ValidateSetup();

        if (error != null)
        {
            Fail(error);
            return;
        }

        _moveDirection = new Vector3(
            _direction.x,
            0f,
            _direction.z
        ).normalized;

        _body.WakeUp();

        ChangeState(ProbeState.WaitingForGround);

        Log("Probe initialized successfully.");
    }

    private void FixedUpdate()
    {
        if (!IsRunning)
            return;

        if (!ValidateRuntime())
            return;

        _stateElapsed += Time.fixedDeltaTime;

        switch (_state)
        {
            case ProbeState.WaitingForGround:
                UpdateGroundCheck();
                break;

            case ProbeState.Pushing:
                UpdateMovement();
                break;

            case ProbeState.Falling:
                UpdateFalling();
                break;
        }
    }

    private void UpdateGroundCheck()
    {
        bool stable =
            _isGrounded &&
            BodyVelocity.sqrMagnitude <=
                _stableSpeed * _stableSpeed &&
            _body.angularVelocity.sqrMagnitude <=
                _stableSpeed * _stableSpeed;

        if (stable)
        {
            _stableElapsed += Time.fixedDeltaTime;
        }
        else
        {
            _stableElapsed = 0f;
        }

        if (_stableElapsed >= _settleDuration)
        {
            _pushStartPosition = _body.position;

            Log("Floor stability verified.");

            ChangeState(ProbeState.Pushing);
            return;
        }

        if (_stateElapsed >= _groundTimeout)
        {
            Fail(
                "TestCube could not settle on the arena floor."
            );
        }
    }

    private void UpdateMovement()
    {
        if (TryBeginFalling())
            return;

        if (_stateElapsed >= _pushTimeout)
        {
            Fail(
                "Movement timeout. TestCube did not fall " +
                "from the arena within the allowed time."
            );

            return;
        }

        // Never apply movement force while airborne.
        if (!_isGrounded)
            return;

        float currentSpeed = Vector3.Dot(
            BodyVelocity,
            _moveDirection
        );

        float speedDifference = _targetSpeed - currentSpeed;

        if (speedDifference <= 0f)
            return;

        // Limit acceleration to avoid overshooting the target
        // speed through our own force in a single physics step.
        float acceleration = Mathf.Min(
            _acceleration,
            speedDifference / Time.fixedDeltaTime
        );

        _body.AddForce(
            _moveDirection * acceleration,
            ForceMode.Acceleration
        );
    }

    private bool TryBeginFalling()
    {
        if (_state != ProbeState.Pushing)
            return false;

        if (_isGrounded)
            return false;

        Vector3 displacement =
            _body.position - _pushStartPosition;

        float horizontalTravel = Vector3.Dot(
            displacement,
            _moveDirection
        );

        float fallDistance =
            _pushStartPosition.y - _body.position.y;

        if (horizontalTravel < _minimumTravel)
            return false;

        if (fallDistance < _minimumFallDistance)
            return false;

        if (BodyVelocity.y >= -0.1f)
            return false;

        ChangeState(ProbeState.Falling);

        Log(
            $"Fall confirmed. Travel: {horizontalTravel:F2}m, " +
            $"Vertical drop: {fallDistance:F2}m."
        );

        return true;
    }

    private void UpdateFalling()
    {
        // Allow gravity and physics to control the fall.
        // No additional movement force is applied.

        if (_isGrounded)
        {
            Fail(
                "TestCube returned to the arena floor " +
                "after the fall was confirmed."
            );

            return;
        }

        if (_stateElapsed >= _fallTimeout)
        {
            Fail(
                "Fall timeout. TestCube did not enter KillZone."
            );
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionStay(Collision collision)
    {
        UpdateGroundContact(collision);
    }

    private void OnCollisionExit(Collision collision)
    {
        if (!IsRunning)
            return;

        if (collision.collider == _arenaFloor)
        {
            _isGrounded = false;
        }
    }

    private void UpdateGroundContact(Collision collision)
    {
        if (!IsRunning)
            return;

        if (collision.collider != _arenaFloor)
        {
            Fail(
                $"Unexpected solid collision: " +
                $"{collision.collider.name}."
            );

            return;
        }

        bool supported = false;

        for (int i = 0; i < collision.contactCount; i++)
        {
            ContactPoint contact = collision.GetContact(i);

            // Accept upward-facing support contacts.
            // Reject side-wall and underside contacts.
            if (Vector3.Dot(
                    contact.normal,
                    Vector3.up
                ) > 0.5f)
            {
                supported = true;
                break;
            }
        }

        _isGrounded = supported;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!IsRunning || other != _killZone)
            return;

        // Handle a fall confirmed during this physics step.
        if (_state == ProbeState.Pushing)
        {
            TryBeginFalling();
        }

        if (_state != ProbeState.Falling)
        {
            Fail(
                "KillZone entered before the required " +
                "ground, movement and fall checks completed."
            );

            return;
        }

        if (_isGrounded || BodyVelocity.y >= 0f)
        {
            Fail(
                "KillZone entered without a valid downward fall."
            );

            return;
        }

        Pass();
    }

    private string ValidateSetup()
    {
        if (_body == null)
            return "Rigidbody is missing.";

        if (_box == null || !_box.enabled)
            return "BoxCollider is missing or disabled.";

        if (_box.isTrigger)
            return "TestCube BoxCollider must not be a trigger.";

        if (_arenaFloor == null)
            return "Arena Floor reference is missing.";

        if (_killZone == null)
            return "KillZone reference is missing.";

        if (_arenaFloor == _killZone)
            return "Floor and KillZone cannot be the same collider.";

        if (!IsColliderActive(_arenaFloor))
            return "Arena Floor collider is inactive or disabled.";

        if (!IsColliderActive(_killZone))
            return "KillZone collider is inactive or disabled.";

        if (_arenaFloor.isTrigger)
            return "Arena Floor must be a solid collider.";

        if (!_killZone.isTrigger)
            return "KillZone must have Is Trigger enabled.";

        if (_arenaFloor.attachedRigidbody == _body ||
            _killZone.attachedRigidbody == _body)
        {
            return "Floor and KillZone must be separate objects.";
        }

        if (_arenaFloor.attachedRigidbody != null &&
            !_arenaFloor.attachedRigidbody.isKinematic)
        {
            return "Arena Floor must not be a dynamic Rigidbody.";
        }

        if (_killZone.attachedRigidbody != null &&
            !_killZone.attachedRigidbody.isKinematic)
        {
            return "KillZone must not be a dynamic Rigidbody.";
        }

        // This probe expects exactly one active cube collider.
        foreach (Collider col in
                 GetComponentsInChildren<Collider>(true))
        {
            if (col != _box &&
                col.attachedRigidbody == _body &&
                IsColliderActive(col))
            {
                return "TestCube has an additional active collider.";
            }
        }

        if (_body.isKinematic)
            return "Rigidbody Is Kinematic must be disabled.";

        if (!_body.useGravity)
            return "Rigidbody Use Gravity must be enabled.";

        if (!_body.detectCollisions)
            return "Rigidbody collision detection is disabled.";

        if (Physics.gravity.y >= 0f)
            return "Physics gravity must point downward.";

        if (!IsFinite(_direction.x) ||
            !IsFinite(_direction.y) ||
            !IsFinite(_direction.z))
        {
            return "Movement direction contains invalid values.";
        }

        Vector3 direction = new Vector3(
            _direction.x,
            0f,
            _direction.z
        );

        if (direction.sqrMagnitude < 0.0001f)
            return "Horizontal movement direction cannot be zero.";

        direction.Normalize();

        RigidbodyConstraints constraints = _body.constraints;

        if ((constraints &
             RigidbodyConstraints.FreezePositionY) != 0)
        {
            return "Rigidbody Y position must not be frozen.";
        }

        if (Mathf.Abs(direction.x) > 0.0001f &&
            (constraints &
             RigidbodyConstraints.FreezePositionX) != 0)
        {
            return "Movement requires X position to be unlocked.";
        }

        if (Mathf.Abs(direction.z) > 0.0001f &&
            (constraints &
             RigidbodyConstraints.FreezePositionZ) != 0)
        {
            return "Movement requires Z position to be unlocked.";
        }

        if (!IsPositive(_targetSpeed) ||
            !IsPositive(_acceleration) ||
            !IsPositive(_settleDuration) ||
            !IsPositive(_stableSpeed) ||
            !IsPositive(_minimumTravel) ||
            !IsPositive(_minimumFallDistance) ||
            !IsPositive(_groundTimeout) ||
            !IsPositive(_pushTimeout) ||
            !IsPositive(_fallTimeout))
        {
            return "Probe settings must be positive, finite values.";
        }

        if (_groundTimeout <= _settleDuration)
        {
            return "Ground Timeout must exceed Settle Duration.";
        }

        if (_killZone.bounds.max.y >= _arenaFloor.bounds.min.y)
        {
            return "KillZone must be positioned below the floor.";
        }

        if (_arenaFloor.bounds.max.y - _killZone.bounds.max.y
            <= _minimumFallDistance)
        {
            return "KillZone is too close to the arena surface.";
        }

        if (Physics.GetIgnoreCollision(_box, _arenaFloor))
            return "TestCube and Floor collisions are ignored.";

        if (Physics.GetIgnoreCollision(_box, _killZone))
            return "TestCube and KillZone collisions are ignored.";

        if (Physics.GetIgnoreLayerCollision(
                gameObject.layer,
                _arenaFloor.gameObject.layer
            ) ||
            Physics.GetIgnoreLayerCollision(
                gameObject.layer,
                _killZone.gameObject.layer
            ))
        {
            Debug.LogWarning(
                "[ArenaFallProbe] Check Physics Layer Collision Matrix " +
                "and Collider Layer Overrides.",
                this
            );
        }


        Bounds floorBounds = _arenaFloor.bounds;
        Bounds killBounds = _killZone.bounds;

        if (killBounds.min.x >= floorBounds.min.x ||
            killBounds.max.x <= floorBounds.max.x ||
            killBounds.min.z >= floorBounds.min.z ||
            killBounds.max.z <= floorBounds.max.z)
        {
            return "KillZone must extend beyond every arena edge.";
        }

        return null;
    }


    private bool ValidateRuntime()
    {
        if (_body == null ||
            _body.isKinematic ||
            !_body.useGravity ||
            !_body.detectCollisions)
        {
            Fail("Rigidbody configuration became invalid.");
            return false;
        }

        if (!IsColliderActive(_box) ||
            !IsColliderActive(_arenaFloor) ||
            !IsColliderActive(_killZone))
        {
            Fail("A required collider was removed or disabled.");
            return false;
        }

        if (_box.isTrigger ||
            _arenaFloor.isTrigger ||
            !_killZone.isTrigger)
        {
            Fail("Collider trigger configuration changed.");
            return false;
        }

        return true;
    }

    private static bool IsColliderActive(Collider col)
    {
        return col != null &&
               col.enabled &&
               col.gameObject.activeInHierarchy;
    }

    private static bool IsFinite(float value)
    {
        return !float.IsNaN(value) &&
               !float.IsInfinity(value);
    }

    private static bool IsPositive(float value)
    {
        return IsFinite(value) && value > 0f;
    }

    private void ChangeState(ProbeState nextState)
    {
        _state = nextState;
        _stateElapsed = 0f;

        Log($"State changed to {nextState}.");
    }

    private void Pass()
    {
        _state = ProbeState.Passed;

        Debug.Log(
            "[PASS][ArenaFallProbe] " +
            "TestCube settled on the floor, moved, fell " +
            "and entered the correct KillZone.",
            this
        );

        enabled = false;
    }

    private void Fail(string reason)
    {
        if (_state == ProbeState.Failed ||
            _state == ProbeState.Passed)
        {
            return;
        }

        ProbeState previousState = _state;

        _state = ProbeState.Failed;

        Debug.LogError(
            $"[FAIL][ArenaFallProbe][{previousState}] {reason}",
            this
        );

        enabled = false;
    }

    private void Log(string message)
    {
        Debug.Log(
            $"[ArenaFallProbe] {message}",
            this
        );
    }
}
