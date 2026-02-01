//using UnityEngine;

//public class FishingRod : MonoBehaviour
//{
//    [SerializeField] private GameObject rodFish;

//    private Fish sourceFish;

//    void Start()
//    {
//        rodFish.SetActive(false);
//    }

//    public void AttachFish(Fish fish)
//    {
//        sourceFish = fish;
//        rodFish.SetActive(true);
//    }


//    public void DetachFish()
//    {
//        rodFish.SetActive(false);

//        if(sourceFish != null)
//        {
//            sourceFish.AllowReuse();
//            sourceFish = null;
//        }
//    }
//}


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
        if (sourceFish != null) return;

        sourceFish = fish;

        // Disable the bucket fish
        sourceFish.OnHooked();

        // Enable visual fish on rod
        rodFish.SetActive(true);
    }

    // when penguin catches fish off the rod
    public void DetachFish()
    {
        rodFish.SetActive(false);

        if (sourceFish != null)
        {
            sourceFish.AllowReuse();
            sourceFish = null;
        }
    }
}
