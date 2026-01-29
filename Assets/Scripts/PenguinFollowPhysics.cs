using UnityEngine;

public class PenguinFollowPhysics : MonoBehaviour
{
    [SerializeField] private Rigidbody physicsBody;

    void LateUpdate()
    {
        if (physicsBody != null)
        {
            transform.position = physicsBody.position;
            //transform.rotation = physicsBody.rotation;
        }
    }
}
