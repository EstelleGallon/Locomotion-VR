using UnityEngine;

public class BucketGrab : MonoBehaviour
{
    [SerializeField] private string controllerTag = "Controller";
    [SerializeField] private GameObject grabbableFish;


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag(controllerTag))
        {
            if(grabbableFish != null)
            {
                grabbableFish.SetActive(true);
            }
        }
    }
}
