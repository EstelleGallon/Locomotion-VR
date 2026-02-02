using Oculus.Interaction.Samples;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;


public class FollowFish : MonoBehaviour
{
    [SerializeField] private GameObject fishObject;
    [SerializeField] private Transform penguinTransform;

    [SerializeField] private float followSpeed;
    [SerializeField] private float eatDistance;
    [SerializeField] private float minFollowDistance;
    [SerializeField] private float maxAngle;

    private Transform playerAnchor; // always the parent of the penguin
    private Transform fishTransform;
    private Vector3 offset;
    private Rigidbody rb;

    // Rush parameters
    [SerializeField] private float rushDistance = 2.5f;
    [SerializeField] private float rushDuration = 0.25f;

    private bool isRushing = false;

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
        if (isRushing)
            return;

        //rotatePlayerTowardsFish();

        float distance = Vector3.Distance(fishTransform.position, penguinTransform.position);
        Debug.Log("Distance to fish: " + distance);


        // If the penguin is close to the fish, penguin eats fish and provides a boost forward
        if (fishObject.activeSelf && IsFishInFront())
        {
            if (IsPenguinTooClose(distance))
            {
                FishRush();
                Debug.Log("Distance to fish: " + distance);
                fishObject.SetActive(false);
                Debug.Log("Penguin ate the fish!");
                playerAnchor.position += penguinTransform.forward * 5.0f;
            }
            else
            {
                SlidePenguin(distance);
            }
        }

    }

    void FishRush()
    {
        if (isRushing) return;
        StartCoroutine(FishRushCoroutine());
    }

    IEnumerator FishRushCoroutine()
    {
        isRushing = true;

        Vector3 startPos = playerAnchor.position;
        Vector3 rushDir = penguinTransform.up;
        rushDir.y = 0;
        rushDir.Normalize();

        Vector3 targetPos = startPos + rushDir * rushDistance;

        float elapsed = 0f;

        while (elapsed < rushDuration)
        {
            float t = elapsed / rushDuration;
            // Optional easing (feels better than linear)
            t = Mathf.SmoothStep(0f, 1f, t);

            playerAnchor.position = Vector3.Lerp(startPos, targetPos, t);

            elapsed += Time.deltaTime;
            yield return null;
        }

        playerAnchor.position = targetPos;
        isRushing = false;
    }



    bool IsPenguinTooClose(float distance)
    {
        return distance < eatDistance;
    }

    // Check if the fish is in front of the penguin (within a certain angle)
    bool IsFishInFront()
    {
        Vector3 directionToFish = (fishTransform.position - penguinTransform.position).normalized;
        float angle = Vector3.Angle(penguinTransform.forward, directionToFish) - 90.0f;
        return angle < maxAngle; // TBD
    }

    void SlidePenguin(float distance)
    {
        if (distance < minFollowDistance)
        {
            Debug.Log("Moving! Distance to fish: " + distance);

            Vector3 targetDir = fishTransform.position - penguinTransform.position;
            targetDir.y = 0;

            playerAnchor.position += targetDir.normalized * followSpeed * Time.deltaTime;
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
