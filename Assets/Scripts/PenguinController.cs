using UnityEngine;
using UnityEngine.InputSystem;

// Controls the penguin's jumping behavior
public class PenguinController : MonoBehaviour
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
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void jump(float strength)
    {
        Debug.Log("PenguinController: Requested jump with strength " + strength);
        if (!isGrounded) return;

        Debug.Log("PenguinController: jump with strength " + strength);

        isGrounded = false;
        float jumpVel = Mathf.Lerp(minJump, maxJump, strength);

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpVel, rb.linearVelocity.z);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
