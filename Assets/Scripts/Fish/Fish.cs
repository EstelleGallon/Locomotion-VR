//using Oculus.Interaction;
//using Oculus.Interaction.HandGrab;
//using System.Collections;
//using UnityEngine;

//public class Fish : MonoBehaviour
//{

//    [SerializeField] private Transform bucketAnchor;

//    private Vector3 originalLocalPosition;
//    private Quaternion originalLocalRotation;
//    private Transform originalParent;

//    private bool hasAttached = false;
//    private bool hasReset = false;

//    private void Awake()
//    {
//        originalParent = transform.parent;
//        originalLocalPosition = transform.localPosition;
//        originalLocalRotation = transform.localRotation;
//    }

//    private void Update()
//    {
//        if(transform.position.y < -10.0f)
//        {
//            transform.position = originalLocalPosition;
//            ResetFish();
//        }
//    }

//    private void OnCollisionEnter(Collision collision)
//    {
//        if (hasReset)
//            return;

//        if(collision.collider.CompareTag("Ground"))
//        {
//            hasReset = true;
//            ResetFish();
//        }
//    }

//    private void OnTriggerEnter(Collider other)
//    {
//        if (hasAttached)
//            return;

//        if (other.CompareTag("RodTip"))
//        {
//            FishingRod rod = other.GetComponentInParent<FishingRod>();
//            if (rod == null)
//                return;

//            hasAttached = true;

//            // Enable fish on rod
//            rod.AttachFish(this);

//            // Reset this fish back into bucket
//            ResetFish();
//        }
//    }

//    private void ResetFish()
//    {
//        // Move back to original place
//        transform.SetParent(originalParent);
//        transform.localPosition = originalLocalPosition;
//        transform.localRotation = originalLocalRotation;

//        hasReset = false;
//    }

//    public void AllowReuse()
//    {
//        hasAttached = false;
//        hasReset = false;
//    }
//}


using UnityEngine;

public class Fish : MonoBehaviour
{
    [SerializeField] private Transform fishAnchor;

    private Rigidbody rb;
    private bool isGrabbed;
    private bool isAvailable = true;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        SnapToSocket();
    }

    void LateUpdate()
    {
        if (isAvailable && !isGrabbed)
        {
            SnapToSocket();
        }
    }

    private void SnapToSocket()
    {
        transform.position = fishAnchor.position;
        transform.rotation = fishAnchor.rotation;
    }

    public void OnGrab()
    {
        if (!isAvailable) return;

        isGrabbed = true;
        rb.isKinematic = false;
    }

    public void OnRelease()
    {
        isGrabbed = false;
        rb.isKinematic = true;
    }

    public void OnHooked()
    {
        // Fish is now "used"
        isAvailable = false;
        isGrabbed = false;
        rb.isKinematic = true;

        gameObject.SetActive(false);
    }

    public void AllowReuse()
    {
        isAvailable = true;
        isGrabbed = false;

        gameObject.SetActive(true);
        rb.isKinematic = true;

        SnapToSocket();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!isAvailable) return;

        if (other.CompareTag("RodTip"))
        {
            FishingRod rod = other.GetComponentInParent<FishingRod>();
            if (rod != null)
            {
                rod.AttachFish(this);
            }
        }
    }

}
