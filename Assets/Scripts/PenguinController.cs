using UnityEngine;

public class PenguinController : MonoBehaviour
{
    [SerializeField] private float jumpForce = 1.5f;
    private Rigidbody rb;
    private bool isGrounded = true;
    [SerializeField] private string groundTag = "Ground";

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

    public void jump()
    {
        if(!isGrounded) return;

        isGrounded = false;
        rb.linearVelocity = new Vector3(rb.linearVelocity.x, jumpForce, rb.linearVelocity.z);
        //rb.AddForce(Vector3.up * jumpForce, ForceMode.VelocityChange);
    }


    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
}
