using UnityEngine;

public class FollowFish : MonoBehaviour
{
    [SerializeField] private GameObject fishObject;
    private Transform fishTransform;
    [SerializeField] private Vector3 offset;
    [SerializeField] private Transform penguinTransform;

    [SerializeField] private float followSpeed = 2.0f;
    [SerializeField] private float eatDistance = 5.0f;
    [SerializeField] private float followDistance = 10.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fishTransform = fishObject.transform;
        offset = penguinTransform.position - fishTransform.position; 
        
    }

    // Update is called once per frame
    void Update()
    {
        float distance = Vector3.Distance(fishTransform.position, penguinTransform.position);
        Debug.Log("Distance to fish: " + distance);
        // If the penguin is close to the fish, penguin eats fish and provides a boost forward
        if (fishObject.activeSelf)
        {
            if (IsPenguinTooClose(distance))
            {
                fishObject.SetActive(false);
                penguinTransform.position += penguinTransform.forward * 5.0f; // Boost forward (Lerp?)
            }
            else
            {
                SlidePenguin(distance);
            }
        }


    }

    bool IsPenguinTooClose(float distance)
    {
        return distance < eatDistance && IsFishInFront();
    }

    // Check if the fish is in front of the penguin (within a certain angle)
    bool IsFishInFront()
    {
        Vector3 directionToFish = (fishTransform.position - penguinTransform.position).normalized;
        float angle = Vector3.Angle(penguinTransform.forward, directionToFish);
        return angle < 30.0f; // TBD
    }

    void SlidePenguin(float distance)
    {
        if (distance > followDistance) // TBD
        {
            Vector3 targetPosition = new Vector3(fishTransform.position.x, penguinTransform.position.y, fishTransform.position.z) + offset;

            penguinTransform.position = Vector3.MoveTowards(penguinTransform.position, targetPosition, Time.deltaTime * 2.0f); // Move towards the target position
        }
    }
}
