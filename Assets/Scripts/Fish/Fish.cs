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
using Oculus.Interaction;

public class Fish : MonoBehaviour
{
    [SerializeField] private Transform fishAnchor;

    private Rigidbody rb;
    private Grabbable grabbable;

    private bool isGrabbed = false;
    private bool isAvailable = true; // can be hooked

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        grabbable = GetComponent<Grabbable>();

        rb.isKinematic = true;

        grabbable.WhenPointerEventRaised += OnPointerEvent;

        SnapToSocket();
        Debug.Log("Fish Awake, isAvailable: " + isAvailable + ", isGrabbed: " + isGrabbed);
    }

        private void Update()
    {
        isGrabbed = grabbable.SelectingPoints.Count > 0;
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


    private void OnDestroy()
    {
        if (grabbable != null)
            grabbable.WhenPointerEventRaised -= OnPointerEvent;
    }

    private void OnPointerEvent(PointerEvent evt)
    {
        if (!isAvailable) return;

        switch (evt.Type)
        {
            case PointerEventType.Select:
                OnGrab();
                break;

            case PointerEventType.Unselect:
                OnRelease();
                break;
        }
    }

    private void OnGrab()
    {
        isGrabbed = true;
        rb.isKinematic = false;
    }

    private void OnRelease()
    {
        isGrabbed = false;
        rb.isKinematic = true;

        SnapToSocket();
    }

    public void OnHooked()
    {
        // when hooked onto rod, make unavailable
        isAvailable = false;
        isGrabbed = false;
        rb.isKinematic = true;

        gameObject.SetActive(false);
    }

    public void AllowReuse()
    {
        // when penguin eats fish, make available again
        isAvailable = true;
        isGrabbed = false;

        gameObject.SetActive(true);
        rb.isKinematic = true;

        SnapToSocket();
    }

    // when fish collides with rod tip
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
