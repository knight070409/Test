using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
[RequireComponent(typeof(CapsuleCollider))]
public class PlayerController : MonoBehaviour
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed = 6f;
    [SerializeField] private float jumpForce = 7f;
    [SerializeField] private float rotationSpeed = 3f;

    [Header("Gravity")]
    [SerializeField] private float gravityStrength = 20f;

    [Header("Ground Check")]
    [SerializeField] private float groundCheckDistance = 0.15f;
    [SerializeField] private LayerMask groundMask;

    [Header("Freefall Detection")]
    [SerializeField] private float freefallTimeThreshold = 2.5f;

    public Vector3 GravityDirection { get; private set; } = Vector3.down;

    private Rigidbody rb;
    private CapsuleCollider col;
    private AnimationController anim;

    private bool isGrounded;
    private float airTime;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        col = GetComponent<CapsuleCollider>();
        anim = GetComponent<AnimationController>();

        rb.useGravity = false;
        rb.angularDrag = float.MaxValue;
        rb.constraints = RigidbodyConstraints.FreezeRotation;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode.Continuous;
    }

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive) return;

        AlignToGravity();
        CheckGround();
        HandleJump();
        TrackFreefall();
        HandleRotation();
    }

    private void FixedUpdate()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive) return;

        HandleMovement();
        ApplyGravity();
    }

    public void SetGravityDirection(Vector3 newDown)
    {
        GravityDirection = newDown.normalized;
        rb.velocity = Vector3.zero;

        Vector3 newUp = -GravityDirection;

        // Keep forward stable relative to new gravity
        Vector3 newForward = Vector3.ProjectOnPlane(transform.forward, newUp).normalized;

        if (newForward.sqrMagnitude < 0.01f)
            newForward = Vector3.ProjectOnPlane(transform.right, newUp).normalized;

        transform.rotation = Quaternion.LookRotation(newForward, newUp);
    }

    private void CheckGround()
    {
        Vector3 bottom = GetCapsuleBottom();
        isGrounded = Physics.Raycast(bottom, GravityDirection, groundCheckDistance, groundMask, QueryTriggerInteraction.Ignore);

        anim?.SetGrounded(isGrounded);
    }

    private void HandleMovement()
    {
        bool arrowHeld = Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.LeftArrow) || Input.GetKey(KeyCode.RightArrow);

        float h = arrowHeld ? 0f : Input.GetAxis("Horizontal");
        float v = arrowHeld ? 0f : Input.GetAxis("Vertical");

        if (Mathf.Abs(h) < 0.01f && Mathf.Abs(v) < 0.01f)
        {
            Vector3 gravVel = Vector3.Project(rb.velocity, GravityDirection);
            rb.velocity = Vector3.Lerp(rb.velocity, gravVel, Time.fixedDeltaTime * 12f);

            anim?.SetMoving(false);
            return;
        }

        Vector3 gravUp = -GravityDirection;

        Vector3 moveForward = Vector3.ProjectOnPlane(transform.forward, gravUp).normalized;
        Vector3 moveRight = Vector3.ProjectOnPlane(transform.right, gravUp).normalized;

        Vector3 moveDir = (moveForward * v + moveRight * h);
        if (moveDir.magnitude > 1f) moveDir.Normalize();

        Vector3 gravityVelocity = Vector3.Project(rb.velocity, GravityDirection);
        Vector3 horizontalVelocity = moveDir * moveSpeed;
        rb.velocity = horizontalVelocity + gravityVelocity;

        anim?.SetMoving(true);
    }

    private void HandleJump()
    {
        if (isGrounded && Input.GetButtonDown("Jump"))
        {
            Vector3 vel = rb.velocity;
            vel -= Vector3.Project(vel, GravityDirection);
            vel += -GravityDirection * jumpForce;
            rb.velocity = vel;

            anim?.SetJumping(true);
        }
    }

    private void ApplyGravity()
    {
        if (!isGrounded)
            rb.AddForce(GravityDirection * gravityStrength, ForceMode.Acceleration);
    }

    private void HandleRotation()
    {
        float mouseX = Input.GetAxis("Mouse X");
        if (Mathf.Abs(mouseX) < 0.001f) return;

        Vector3 gravUp = -GravityDirection;

        Quaternion delta = Quaternion.AngleAxis(mouseX * rotationSpeed, gravUp);
        Vector3 newForward = delta * transform.forward;
        newForward = Vector3.ProjectOnPlane(newForward, gravUp);

        if (newForward.sqrMagnitude < 0.001f)
        {
            newForward = Vector3.Cross(gravUp, transform.right);
        }

        transform.rotation = Quaternion.LookRotation(newForward.normalized, gravUp);
    }

    private void AlignToGravity()
    {
        Vector3 newUp = -GravityDirection;

        Quaternion targetRot = Quaternion.LookRotation(transform.forward, newUp);

        transform.rotation = Quaternion.Slerp(transform.rotation, targetRot, Time.deltaTime * 10f);
    }

    private void TrackFreefall()
    {
        if (!isGrounded)
        {
            airTime += Time.deltaTime;
            if (airTime >= freefallTimeThreshold)
                GameManager.Instance?.TriggerGameOver(GameOverReason.Freefall);
        }
        else
        {
            airTime = 0f;
        }
    }

    private Vector3 GetCapsuleBottom()
    {
        Vector3 center = transform.position + transform.TransformDirection(col.center);
        float halfH = (col.height * 0.5f) - col.radius;
        return center + transform.up * -halfH;
    }
}