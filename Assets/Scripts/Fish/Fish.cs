using Oculus.Interaction;
using Oculus.Interaction.HandGrab;
using System.Collections;
using UnityEngine;

public class Fish : MonoBehaviour
{
    private Vector3 originalLocalPosition;
    private Quaternion originalLocalRotation;
    private Transform originalParent;

    private bool hasAttached = false;
    private bool hasReset = false;

    private void Awake()
    {
        originalParent = transform.parent;
        originalLocalPosition = transform.localPosition;
        originalLocalRotation = transform.localRotation;
    }

    private void Update()
    {
        if(transform.position.y < -10.0f)
        {
            transform.position = originalLocalPosition;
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
        transform.SetParent(originalParent);
        transform.localPosition = originalLocalPosition + Vector3.up * 0.1f;
        transform.localRotation = originalLocalRotation;

        hasReset = false;
    }

    public void AllowReuse()
    {
        hasAttached = false;
        hasReset = false;
    }
}
