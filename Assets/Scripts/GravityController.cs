using UnityEngine;

public class GravityController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerController player;
    [SerializeField] private HologramController hologram;

    private Vector3? pendingDirection = null;

    private void Update()
    {
        if (GameManager.Instance == null || !GameManager.Instance.IsGameActive) return;

        CheckArrowKeys();
        CheckConfirm();
    }

    private void CheckArrowKeys()
    {
        // Get player-relative axes projected onto gravity plane
        Vector3 gravUp = -player.GravityDirection;
        Vector3 pForward = Vector3.ProjectOnPlane(player.transform.forward, gravUp).normalized;
        Vector3 pRight = Vector3.ProjectOnPlane(player.transform.right, gravUp).normalized;

        bool upHeld = Input.GetKey(KeyCode.UpArrow);
        bool downHeld = Input.GetKey(KeyCode.DownArrow);
        bool leftHeld = Input.GetKey(KeyCode.LeftArrow);
        bool rightHeld = Input.GetKey(KeyCode.RightArrow);

        if (!upHeld && !downHeld && !leftHeld && !rightHeld)
        {
            if (pendingDirection.HasValue)
            {
                //pendingDirection = null;
                //hologram?.HidePreview();
            }
            return;
        }

        Vector3 rawDir = Vector3.zero;
        if (upHeld) rawDir = pForward;
        else if (downHeld) rawDir = -pForward;
        else if (rightHeld) rawDir = pRight;
        else if (leftHeld) rawDir = -pRight;

        Vector3 snapped = SnapToNearestAxis(rawDir);

        if (!pendingDirection.HasValue || pendingDirection.Value != snapped)
        {
            SetPending(snapped);
        }
    }

    private Vector3 SnapToNearestAxis(Vector3 dir)
    {
        Vector3[] axes =
        {
            Vector3.right, Vector3.left, Vector3.up, Vector3.down, Vector3.forward, Vector3.back
        };

        Vector3 best = Vector3.right;
        float bestDot = -Mathf.Infinity;

        foreach (Vector3 axis in axes)
        {
            float dot = Vector3.Dot(dir.normalized, axis);
            if (dot > bestDot)
            {
                bestDot = dot;
                best = axis;
            }
        }

        return best;
    }

    private void SetPending(Vector3 dir)
    {
        pendingDirection = dir;
        hologram?.ShowPreview(player.transform.position, dir);
    }

    private void CheckConfirm()
    {
        if (Input.GetKeyDown(KeyCode.Return) && pendingDirection.HasValue)
        {
            player.SetGravityDirection(pendingDirection.Value);
            hologram?.HidePreview();
            pendingDirection = null;
        }
    }
}