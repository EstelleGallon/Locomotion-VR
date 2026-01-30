using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private GameObject fish;
    [SerializeField] private float minDistance = 1.0f;
    private Quaternion penguinOffset;
    void Start()
    {
        // Compute offset based on initial rotation
        penguinOffset = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(fish.transform.position, transform.position);
        if (distance > minDistance)
        {
            return;
        }
        // Always face the fish
        Vector3 directionToFish = fish.transform.position - transform.position;
        // Note: the penguin has a z rotation of 90 degrees, so we need to adjust for that
        Quaternion lookRotation = Quaternion.LookRotation(directionToFish, Vector3.up);

        // Keep z at 90 degrees
        lookRotation *= penguinOffset;

        Vector3 euler = lookRotation.eulerAngles;
        euler.z = 90.0f;

        // smooth rotation
        transform.rotation = Quaternion.Slerp(transform.rotation, Quaternion.Euler(euler), Time.deltaTime * 2.0f);
    }
}
