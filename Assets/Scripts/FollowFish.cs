using Oculus.Interaction.Samples;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;


public class FollowFish : MonoBehaviour
{
    [Header("Game Objects")]
    [SerializeField] private FishingRod fishingRod;
    [SerializeField] private GameObject fishObject;
    [SerializeField] private Transform penguinRoot; // Parent root of the penguin
    [SerializeField] private Rigidbody penguinRigidBody;
    [SerializeField] private Transform penguinHead;


    [Header("Game Variables")]
    [SerializeField] private float followSpeed;
    [SerializeField] private float eatDistance;
    [SerializeField] private float maxAngle;
    [SerializeField] private float rushPower = 10f;


    [Header("In-Game Variables")]
    [SerializeField] private float distance;
    [SerializeField] private float angle;

    private Transform fishTransform;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fishTransform = fishObject.transform;
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        distance = Vector3.Distance(fishTransform.position, penguinHead.position);

        // If the penguin is close to the fish, penguin eats fish and provides a boost forward
        if (fishObject.activeSelf && IsFishInFront())
        {
            if (IsPenguinTooClose(distance))
            {
                FishRush();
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

    void FishRush()
    {
        if (fishingRod != null)
        {
            fishingRod.DetachFish();
        }
        penguinRigidBody.AddForce(penguinRoot.forward * rushPower, ForceMode.VelocityChange);

    }

    // Check if the fish is in front of the penguin (within a certain angle)
    bool IsFishInFront()
    {
        Vector3 toFish = fishTransform.position - penguinHead.position;
        toFish.y = 0;

        if (toFish.sqrMagnitude < 0.001f) return false;

        angle = Vector3.Angle(penguinHead.forward, toFish);
        return angle < maxAngle;
    }


    // Move the penguin towards the fish (the closer the fish, the faster the penguin moves)
    void SlidePenguin(float distance)
    {

        Vector3 targetDir = fishTransform.position - penguinHead.position;
        float safeDistance = 1.5f - distance > 0.01f ? 1.5f - distance : 0.01f; // to avoid zero
        Vector3 temp = targetDir.normalized * safeDistance * followSpeed * Time.fixedDeltaTime; 
        temp.y = 0;

        penguinRigidBody.linearVelocity += temp;
    }


}
