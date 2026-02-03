using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private Transform fishSocket;

    private Rigidbody rb;
    private bool isGrabbed;
    private bool isAvailable = true;

    private FishingRod fishingRod;

    void Awake()
    {
        fishingRod = Object.FindFirstObjectByType<FishingRod>();
        rb = GetComponent<Rigidbody>();
        SetRestingState();
        SnapToSocket();
    }

    void LateUpdate()
    {
        if (isAvailable && !isGrabbed)
        {
            SnapToSocket();
        }
    }

    // Snap fish to its socket position and rotation (on top of bucket)
    private void SnapToSocket()
    {
        transform.position = fishSocket.position;
        transform.rotation = fishSocket.rotation;
    }

    // Before grabbing, fish is kinematic and not affected by gravity
    private void SetRestingState()
    {
        rb.isKinematic = true;
        rb.useGravity = false;
        rb.linearVelocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
    }

    // When grabbed, fish is affected by physics
    private void SetFreeState()
    {
        rb.isKinematic = false;
        rb.useGravity = true;
    }

    // Called by PointableUnityEventWrapper
    public void OnGrab()
    {
        isGrabbed = true;
        SetFreeState();
    }

    // Called by PointableUnityEventWrapper
    public void OnRelease()
    {
        isGrabbed = false;
    }

    public void OnHooked()
    {
        fishingRod.AttachFish(this);
        isAvailable = false;
        isGrabbed = false;
        SetRestingState();
        gameObject.SetActive(false);
    }

    public void AllowReuse()
    {
        isAvailable = true;
        isGrabbed = false;
        gameObject.SetActive(true);
        SetRestingState();
        SnapToSocket();
    }




    private void OnCollisionEnter(Collision collision)
    {

        if (collision.collider.CompareTag("Ground"))
        {
            AllowReuse();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        //if (hasAttached)
        //    return;

        if (other.CompareTag("RodTip"))
        {
            FishingRod rod = other.GetComponentInParent<FishingRod>();
            if (rod == null)
                return;

            //hasAttached = true;

            // Enable fish on rod
            rod.AttachFish(this);

            // Reset this fish back into bucket
            AllowReuse();
        }
    }
}
