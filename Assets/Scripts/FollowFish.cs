using Oculus.Interaction.Samples;
using UnityEngine;
using UnityEngine.UIElements;


public class FollowFish : MonoBehaviour
{
    [SerializeField] private GameObject fishObject;
    [SerializeField] private Transform penguinTransform;

    [SerializeField] private float followSpeed;
    [SerializeField] private float eatDistance;
    [SerializeField] private float minFollowDistance;
    [SerializeField] private float angle;

    private Transform playerAnchor; // always the parent of the penguin
    private Transform fishTransform;
    private Vector3 offset;
    private Rigidbody rb;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fishTransform = fishObject.transform;
        offset = transform.position - fishTransform.position;
        playerAnchor = penguinTransform.parent;
        rb = penguinTransform.GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        //rotatePlayerTowardsFish();

        float distance = Vector3.Distance(fishTransform.position, penguinTransform.position);

        // If the penguin is close to the fish, penguin eats fish and provides a boost forward
        if (fishObject.activeSelf && IsFishInFront())
        {
            if (IsPenguinTooClose(distance))
            {
                Debug.Log("Distance to fish: " + distance);
                fishObject.SetActive(false);
                Debug.Log("Penguin ate the fish!");
                rb.AddForce(penguinTransform.forward * 5.0f, ForceMode.VelocityChange);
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

            Vector3 targetDir = (fishTransform.position - penguinTransform.position);
            targetDir.y = 0;

            rb.AddForce(targetDir.normalized * followSpeed, ForceMode.Acceleration);

        }
    }

    //void rotatePlayerTowardsFish()
    //{
    //    Vector3 directionToFish = (fishTransform.position - transform.position).normalized;
    //    directionToFish.y = 0;

    //    Quaternion targetRotation = Quaternion.LookRotation(directionToFish);
    //    transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, Time.deltaTime * followSpeed);
    //}
}
