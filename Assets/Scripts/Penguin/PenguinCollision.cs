using UnityEngine;

public class PenguinCollision : MonoBehaviour
{
    [SerializeField] private string groundTag = "Ground";
    [SerializeField] private PenguinJump penguinJump;

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(groundTag))
        {
            penguinJump.setGroundedTrue();
        }
    }
}
