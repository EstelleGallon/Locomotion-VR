using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using System.Collections;
using UnityEngine;

public class Fish : MonoBehaviour
{
    //private Vector3 originalLocalPosition;
    //private Quaternion originalLocalRotation;
    [SerializeField] private Transform bucketTransform; // bucket
    [SerializeField] private Vector3 bucketOffset;

    private Vector3 spawnPoint;

    private bool hasAttached = false;
    private bool hasReset = false;

    private void Awake()
    {
        //originalParent = transform.parent;
        //originalLocalPosition = transform.localPosition;
        //originalLocalRotation = transform.localRotation;
        spawnPoint = bucketTransform.position + bucketOffset;

        transform.position = spawnPoint;
    }

    private void Update()
    {
        if(transform.position.y < -5.0f)
        {
            transform.position = spawnPoint;
            ResetFish();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (hasReset)
            return;

        if(collision.collider.CompareTag("Ground"))
        {
            hasReset = true;
            ResetFish();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (hasAttached)
            return;

        if (other.CompareTag("RodTip"))
        {
            FishingRod rod = other.GetComponentInParent<FishingRod>();
            if (rod == null)
                return;

            hasAttached = true;

            // Enable fish on rod
            rod.AttachFish(this);

            // Reset this fish back into bucket
            ResetFish();
        }
    }

    private void ResetFish()
    {
        // Move back to original place
        //transform.SetParent(originalParent);
        //transform.localPosition = originalLocalPosition + Vector3.up * 0.1f;
        //transform.localRotation = originalLocalRotation;

        transform.position = spawnPoint;

        hasReset = false;
    }

    public void AllowReuse()
    {
        hasAttached = false;
        hasReset = false;
    }
}
