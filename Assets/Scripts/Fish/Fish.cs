using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private Transform fishSocket;

    private Rigidbody rb;
    private bool isGrabbed;
    private bool isAvailable = true;

    private FishingRod fishingRod;
    [SerializeField] private Transform handPosition;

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
            Debug.Log("Snapping fish to socket");
            SnapToSocket();
        }
    }



    private void Update()
    {
        if (OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger))
        {
            OnGrab();
        }

        if (isGrabbed)
        {
            SnapToHand();
        }

        if (isGrabbed && !OVRInput.Get(OVRInput.Button.PrimaryIndexTrigger))
        {
            OnRelease();
        }

    }

    private void SnapToHand()
    {
        transform.position = handPosition.position;
        transform.rotation = handPosition.rotation;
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
        Debug.Log("Fish grabbed");
        isGrabbed = true;
        SetFreeState();
    }

    // Called by PointableUnityEventWrapper
    public void OnRelease()
    {
        Debug.Log("Fish released");
        isGrabbed = false;
    }

    public void OnHover()
    {
        Debug.Log("Hovering over fish");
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
