using UnityEngine;

public class FishBucket : MonoBehaviour
{
    [SerializeField] private GameObject fishPrefab;

    private bool fishSpawned = false;
    private Transform fishSpawnTransform;

    // Grabbable "OnSelectedEnter" event

    private void Start()
    {
        fishSpawnTransform = fishPrefab.transform;
    }

    public void Update()
    {
        if (fishSpawned) return;

        GameObject fish = Instantiate(
            fishPrefab,
            fishSpawnTransform.position,
            fishSpawnTransform.rotation
        );

        fishSpawned = true;
    }

    // Grabbable "OnSelectedExit" event
    public void ResetBucket()
    {
        fishSpawned = false;
    }
}
