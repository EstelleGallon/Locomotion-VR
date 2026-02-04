using UnityEngine;
using UnityEngine.InputSystem;

// Controls the penguin's jumping behavior
public class PenguinJump : MonoBehaviour
{
    private Rigidbody rb;
    private bool isGrounded = true;
    [SerializeField] private string groundTag = "Ground";
    [SerializeField] private float minJump = 2.5f;
    [SerializeField] private float maxJump = 6f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    
    // Makes the penguin jump with a strength between 0 and 1
    public void jump(float strength)
    {
        if (!isGrounded) return;

        isGrounded = false;
        float jumpVel = Mathf.Lerp(minJump, maxJump, strength);

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpVel, rb.linearVelocity.z);
    }

    // Detect collision with the ground, penguin can jump again
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
