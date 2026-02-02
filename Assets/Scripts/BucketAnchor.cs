using UnityEngine;

public class BucketAnchor : MonoBehaviour
{

    [SerializeField] private Transform bucketAnchor;

    void LateUpdate()
    {
        transform.position = bucketAnchor.position;
    }
}
