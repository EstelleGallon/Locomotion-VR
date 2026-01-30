using UnityEngine;

public class Fish : MonoBehaviour
{
    private bool isNearRodTip;
    private FishingRod rod;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("RodTip"))
        {
            rod = other.GetComponentInParent<FishingRod>();
            isNearRodTip = true;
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
