using UnityEngine;

public class HologramController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform playerTransform;
    [SerializeField] private GameObject hologramObject;

    [Header("Position Settings")]
    [SerializeField] private float hologramDistance = 2f;
    [SerializeField] private float headHeightOffset = 2.3f; 

    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationOffset = new Vector3(-90f, 0f, 0f);

    [Header("Auto Hide")]
    [SerializeField] private float autoHideTimeout = 3f;

    private Vector3 currentDirection;
    private bool isVisible;
    private float lastShowTime;

    private void Awake() => hologramObject?.SetActive(false);

    private void LateUpdate()
    {
        if (!isVisible) return;

        if (Time.time - lastShowTime > autoHideTimeout)
        {
            HidePreview();
            return;
        }

        UpdateTransform();
    }

    public void ShowPreview(Vector3 playerPos, Vector3 direction)
    {
        currentDirection = direction;
        isVisible = true;
        lastShowTime = Time.time;
        hologramObject?.SetActive(true);
        UpdateTransform();
    }

    public void HidePreview()
    {
        isVisible = false;
        hologramObject?.SetActive(false);
    }

    private void UpdateTransform()
    {
        if (hologramObject == null || playerTransform == null) return;

        Vector3 headPos = playerTransform.position + playerTransform.up * headHeightOffset;
        hologramObject.transform.position = headPos + currentDirection.normalized * hologramDistance;

        Quaternion lookRot = Quaternion.LookRotation(currentDirection, playerTransform.up);
        Quaternion offsetRot = Quaternion.Euler(rotationOffset);
        hologramObject.transform.rotation = lookRot * offsetRot;
    }
}