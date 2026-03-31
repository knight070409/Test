using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Offsets")]
    [SerializeField] private float followDistance = 5f;
    [SerializeField] private float heightOffset = 2.5f;
    [SerializeField] private float sideOffset = 0f;
    [SerializeField] private float lookAtHeight = 1.5f;

    [Header("Smoothing")]
    [SerializeField] private float positionSmoothing = 10f;

    [Header("Collision")]
    [SerializeField] private LayerMask collisionMask;
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float minDistance = 2.0f;
    [SerializeField] private float pullInSpeed = 15f;
    [SerializeField] private float pullOutSpeed = 5f;

    private float currentDistance;
    private Vector3 lastGravityDirection = Vector3.down;

    private void Start()
    {
        currentDistance = followDistance;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        PlayerController pc = target.GetComponent<PlayerController>();

        Vector3 gravUp = pc != null ? -pc.GravityDirection : Vector3.up;
        Vector3 gravDir = pc != null ? pc.GravityDirection : Vector3.down;

        // Detect gravity change
        if (gravDir != lastGravityDirection)
        {
            lastGravityDirection = gravDir;
            currentDistance = minDistance;
        }

        // Stable directions
        Vector3 playerForward = Vector3.ProjectOnPlane(target.forward, gravUp).normalized;
        Vector3 playerRight = Vector3.ProjectOnPlane(target.right, gravUp).normalized;

        if (playerForward.sqrMagnitude < 0.01f)
            playerForward = Vector3.ProjectOnPlane(Vector3.forward, gravUp).normalized;

        if (playerRight.sqrMagnitude < 0.01f)
            playerRight = Vector3.ProjectOnPlane(Vector3.right, gravUp).normalized;

        Vector3 playerBack = -playerForward;

        Vector3 lookTarget = target.position + gravUp * lookAtHeight;

        // Safer camera direction
        Vector3 camDirection = (playerBack + gravUp * 0.5f).normalized;

        float desiredDistance = followDistance;
        float castLength = followDistance + heightOffset;

        if (Physics.SphereCast(lookTarget, collisionRadius, camDirection, out RaycastHit hit, castLength, collisionMask, QueryTriggerInteraction.Ignore))
        {
            float safeDistance = Mathf.Max(hit.distance - collisionRadius, minDistance);
            desiredDistance = Mathf.Min(safeDistance, followDistance);
        }
        else
        {
            desiredDistance = followDistance;
        }

        // Smooth distance
        if (desiredDistance < currentDistance)
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, Time.deltaTime * pullInSpeed);
        else
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, Time.deltaTime * pullOutSpeed);

        currentDistance = Mathf.Clamp(currentDistance, minDistance, followDistance);

        // Desired position
        Vector3 desiredPos = target.position + playerBack * currentDistance + gravUp * heightOffset + playerRight * sideOffset;

        Vector3 dir = desiredPos - lookTarget;
        float dist = dir.magnitude;

        if (Physics.Raycast(lookTarget, dir.normalized, out RaycastHit hit2, dist, collisionMask))
        {
            desiredPos = hit2.point - dir.normalized * collisionRadius;
        }

        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * positionSmoothing);

        transform.LookAt(lookTarget, gravUp);
    }
}