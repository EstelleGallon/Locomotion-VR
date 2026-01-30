using UnityEngine;

public class FishBucket : MonoBehaviour
{
    [SerializeField] private GameObject fishPrefab;
    [SerializeField] private Transform leftHandTransform;

    private bool fishSpawned = false;

    // Grabbable "OnSelectedEnter" event
    public void SpawnFish()
    {
        if (fishSpawned) return;

        GameObject fish = Instantiate(
            fishPrefab,
            leftHandTransform.position,
            leftHandTransform.rotation
        );

        fishSpawned = true;
    }

    // Grabbable "OnSelectedExit" event
    public void ResetBucket()
    {
        fishSpawned = false;
    }
}
