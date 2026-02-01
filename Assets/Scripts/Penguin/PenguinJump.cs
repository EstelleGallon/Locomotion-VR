using UnityEngine;
using UnityEngine.InputSystem;

public class PenguinJump : MonoBehaviour
{
    [SerializeField] private float minJump = 2.5f;
    [SerializeField] private float maxJump = 6f;

    private bool isGrounded = true;
    [SerializeField] private Rigidbody penguinRb;

    public void jump(float strength)
    {
        if(!isGrounded) return;

        isGrounded = false;
        float jumpVel = Mathf.Lerp(minJump, maxJump, strength);

        penguinRb.linearVelocity = new Vector3(penguinRb.linearVelocity.x, jumpVel, penguinRb.linearVelocity.z);
    }

    public void setGroundedTrue()
    {
        isGrounded = true;
    }
}
