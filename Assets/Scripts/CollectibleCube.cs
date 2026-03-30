using UnityEngine;

public class CollectibleCube : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        GameManager.Instance?.RegisterCubeCollected();

        Destroy(gameObject);
    }
}