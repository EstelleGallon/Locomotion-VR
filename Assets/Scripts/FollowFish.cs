using Oculus.Interaction.Samples;
using UnityEngine;


public class FollowFish : MonoBehaviour
{
    [SerializeField] private GameObject fishObject;
    private Transform fishTransform;
    private Vector3 offset;
    [SerializeField] private Transform penguinTransform;

    [SerializeField] private float followSpeed;
    [SerializeField] private float eatDistance;
    [SerializeField] private float minFollowDistance;
    [SerializeField] private float angle;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fishTransform = fishObject.transform;
        //offset = transform.position - fishTransform.position;
    }

    // Update is called once per frame
    void Update()
    {
        rotatePlayerTowardsFish();

        float distance = Vector3.Distance(fishTransform.position, penguinTransform.position);

        // If the penguin is close to the fish, penguin eats fish and provides a boost forward
        if (fishObject.activeSelf && IsFishInFront())
        {
            if (IsPenguinTooClose(distance))
            {
                Debug.Log("Distance to fish: " + distance);
                //fishObject.SetActive(false);
                Debug.Log("Penguin ate the fish!");
                transform.position += penguinTransform.forward * 5.0f;
            }
            else
            {
                SlidePenguin(distance);
            }
        }

    }

    bool IsPenguinTooClose(float distance)
    {
        return distance < eatDistance;
    }

    // Check if the fish is in front of the penguin (within a certain angle)
    bool IsFishInFront()
    {
        Vector3 directionToFish = (fishTransform.position - penguinTransform.position).normalized;
        angle = Vector3.Angle(penguinTransform.forward, directionToFish) - 90.0f;
        return angle < 30.0f ; // TBD
    }

    void SlidePenguin(float distance)
    {
        if (distance < minFollowDistance) // TBD
        {
            Debug.Log("Distance to fish: " + distance);

            Vector3 targetPosition = new Vector3(fishTransform.position.x, transform.position.y, fishTransform.position.z) + offset;

            transform.position = Vector3.MoveTowards(transform.position, targetPosition, Time.deltaTime * 2.0f); // Move towards the target position

            //Quaternion lookRotation = Quaternion.LookRotation(targetPosition);
            //transform.rotation = Quaternion.Slerp(transform.rotation, lookRotation, Time.deltaTime * followSpeed);
        }
    }

    void rotatePlayerTowardsFish()
    {
        Vector3 directionToFish = (fishTransform.position - transform.position).normalized;
        directionToFish.y = 0;

        Quaternion targetRotation = Quaternion.LookRotation(directionToFish);
        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, Time.deltaTime * followSpeed);
    }
}
