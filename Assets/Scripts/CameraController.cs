using UnityEngine;

public class CameraController : MonoBehaviour
{
    [Header("Target")]
    [SerializeField] private Transform target;

    [Header("Offset (tune in Inspector)")]
    [SerializeField] private float followDistance = 5f;
    [SerializeField] private float heightOffset = 2.5f;
    [SerializeField] private float sideOffset = 0f;

    [Header("Look At")]
    [SerializeField] private float lookAtHeight = 1.5f;

    [Header("Smoothing")]
    [SerializeField] private float positionSmoothing = 8f;

    [Header("Wall Collision")]
    [SerializeField] private LayerMask collisionMask;           
    [SerializeField] private float collisionRadius = 0.3f;
    [SerializeField] private float minDistance = 1.0f; 
    [SerializeField] private float pullInSpeed = 15f;  
    [SerializeField] private float pullOutSpeed = 4f;

    private float currentDistance; 

    private void Start()
    {
        currentDistance = followDistance;
    }

    private void LateUpdate()
    {
        if (target == null) return;

        PlayerController pc = target.GetComponent<PlayerController>();
        Vector3 gravUp = pc != null ? -pc.GravityDirection : Vector3.up;

        Vector3 playerBack = Vector3.ProjectOnPlane(-target.forward, gravUp).normalized;
        Vector3 playerRight = Vector3.ProjectOnPlane(target.right, gravUp).normalized;

        if (playerBack.sqrMagnitude < 0.01f)
            playerBack = Vector3.ProjectOnPlane(Vector3.back, gravUp).normalized;
        if (playerRight.sqrMagnitude < 0.01f)
            playerRight = Vector3.ProjectOnPlane(Vector3.right, gravUp).normalized;

        Vector3 lookTarget = target.position + gravUp * lookAtHeight;

        Vector3 camDirection = (playerBack * followDistance + gravUp * heightOffset + playerRight * sideOffset).normalized;

        float desiredDistance = followDistance;
        float castLength = followDistance + heightOffset; 

        if (Physics.SphereCast(lookTarget, collisionRadius, camDirection, out RaycastHit hit, castLength, collisionMask, QueryTriggerInteraction.Ignore))
        {
            // Pull camera in to just in front of the hit surface
            float safeDistance = Mathf.Max(hit.distance - collisionRadius, minDistance);
            desiredDistance = Mathf.Min(safeDistance, followDistance);
        }
        else
        {
            desiredDistance = followDistance;
        }

        // Smooth the distance — pull in fast, ease out slowly
        if (desiredDistance < currentDistance)
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, Time.deltaTime * pullInSpeed);
        else
            currentDistance = Mathf.Lerp(currentDistance, desiredDistance, Time.deltaTime * pullOutSpeed);

        currentDistance = Mathf.Clamp(currentDistance, minDistance, followDistance);

        Vector3 desiredPos = target.position + playerBack * currentDistance + gravUp * heightOffset + playerRight * sideOffset;

        transform.position = Vector3.Lerp(transform.position, desiredPos, Time.deltaTime * positionSmoothing);

        transform.LookAt(lookTarget, gravUp);
    }
}