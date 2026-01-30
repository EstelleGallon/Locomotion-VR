using UnityEngine;

public class Fish : MonoBehaviour
{
    private bool isNearRodTip;
    private FishingRod rod;
    [SerializeField] private FishBucket bucket;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Fish entered trigger with: " + other.name);
        if (other.CompareTag("RodTip"))
        {
            rod = other.GetComponentInParent<FishingRod>();
            isNearRodTip = true;
            OnReleased();
            bucket.ResetBucket();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("RodTip"))
        {
            isNearRodTip = false;
            rod = null;
        }
    }

    public void OnReleased()
    {
        if (isNearRodTip && rod != null)
        {
            rod.AttachFish();
            Destroy(gameObject);
        }
    }
}
