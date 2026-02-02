using UnityEngine;

public class FishingRod : MonoBehaviour
{
    [SerializeField] private GameObject rodFish;

    private Fish sourceFish;

    void Start()
    {
        rodFish.SetActive(false);
    }

    public void AttachFish(Fish fish)
    {
        sourceFish = fish;
        rodFish.SetActive(true);
    }

    // Penguin eats the fish
    public void DetachFish()
    {
        rodFish.SetActive(false);

        if(sourceFish != null)
        {
            sourceFish.AllowReuse();
            sourceFish = null;
        }
    }
}
