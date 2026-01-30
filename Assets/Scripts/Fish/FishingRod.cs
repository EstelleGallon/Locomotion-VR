using UnityEngine;

public class FishingRod : MonoBehaviour
{
    [SerializeField] private GameObject rodFish;

    public void AttachFish()
    {
        rodFish.SetActive(true);
    }
}

