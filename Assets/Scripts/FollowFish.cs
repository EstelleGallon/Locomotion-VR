using Oculus.Interaction.Samples;
using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;


public class FollowFish : MonoBehaviour
{
    [SerializeField] private GameObject fishObject;
    [SerializeField] private Transform penguinRoot; // Parent root of the penguin

    [SerializeField] private float followSpeed;
    [SerializeField] private float eatDistance;
    [SerializeField] private float maxAngle;
    [SerializeField] private float angle;

    [SerializeField] private Transform playerAnchor; // always the parent of the penguin
    private Transform fishTransform;

    // Rush parameters
    [SerializeField] private float rushDistance = 2.5f;
    [SerializeField] private float rushDuration = 0.25f;

    [SerializeField] private bool isRushing = false;

    [SerializeField] private Rigidbody penguinRigidBody;
    [SerializeField] private Transform penguinHead;
    [SerializeField] private float distance;
    [SerializeField] private FishingRod fishingRod;



    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        fishTransform = fishObject.transform;
        //penguinRigidBody = penguinRoot.GetComponent<Rigidbody>();
        //penguinRoot = penguinHead;

    }

    // Update is called once per frame
    void FixedUpdate()
    {
        //if (isRushing)
        //    return;

        distance = Vector3.Distance(fishTransform.position, penguinHead.position);
        //Debug.Log("Distance to fish: " + distance);

        //Debug.DrawLine(penguinRoot.position, fishTransform.position, Color.green, 1); 


        // If the penguin is close to the fish, penguin eats fish and provides a boost forward
        if (fishObject.activeSelf && IsFishInFront())
        {
            if (IsPenguinTooClose(distance))
            {
                FishRush();
                //Debug.Log("Distance to fish: " + distance);
                //Debug.Log("Penguin ate the fish!");
            }
            else
            {
                //Debug.Log("Penguin is following the fish.");
                SlidePenguin(distance);
            }
        }

    }

    void FishRush()
    {
        if (fishingRod != null)
        {
            fishingRod.DetachFish();
        }
        penguinRigidBody.AddForce(penguinRoot.forward * 5f, ForceMode.VelocityChange);

    }

    //IEnumerator FishRushCoroutine()
    //{
    //    isRushing = true;

    //    Vector3 startPos = penguinRoot.position;
    //    Vector3 rushDir = penguinRoot.forward;
    //    rushDir.y = 0;
    //    rushDir.Normalize();

    //    Vector3 targetPos = startPos + rushDir * rushDistance;
    //    float fixedY = startPos.y;

    //    float elapsed = 0f;

    //    while (elapsed < rushDuration)
    //    {
    //        float t = elapsed / rushDuration;
    //        t = Mathf.SmoothStep(0f, 1f, t);

    //        Vector3 pos = Vector3.Lerp(startPos, targetPos, t);
    //        pos.y = fixedY;

    //        penguinRoot.position = pos;

    //        elapsed += Time.deltaTime;
    //        yield return null;
    //    }

    //    penguinRoot.position = targetPos;
    //    isRushing = false;
    //}



    bool IsPenguinTooClose(float distance)
    {
        return distance < eatDistance;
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


    void LateUpdate()
    {
        Debug.DrawRay(penguinHead.position, penguinHead.forward * 2f, Color.blue);
        Debug.DrawRay(penguinHead.position, (fishTransform.position - penguinHead.position).normalized * 2f, Color.red); 
    }



    void SlidePenguin(float distance)
    {

        Vector3 targetDir = fishTransform.position - penguinHead.position;
        //targetDir.y = 0;

        //if (targetDir.sqrMagnitude < 0.001f) return;

        //penguinRoot.position += targetDir.normalized *
        //followSpeed * Time.deltaTime;
        float safeDistance = 1.5f - distance > 0.01f ? 1.5f - distance : 0.01f;
        Vector3 temp = targetDir.normalized * ( safeDistance) * followSpeed * Time.fixedDeltaTime;
        temp.y = 0;

        penguinRigidBody.linearVelocity += temp;
          
        Debug.Log("Sliding penguin towards fish." + penguinRigidBody.linearVelocity);
    }


}
