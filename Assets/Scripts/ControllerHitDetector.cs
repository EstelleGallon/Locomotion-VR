using UnityEngine;

/**
 * Hit Penguin Script
 * This script just prints a message when the penguin is hit by the controller for now.
 * Next, it should make the penguin jump.
 */

public class ControllerHitDetector : MonoBehaviour
{
    private bool hasTriggeredContact = false;
    [SerializeField] private string penguinTag = "penguin";

    [Tooltip("Set either L Touch or R Touch")]
    [SerializeField] private OVRInput.Controller controller;
    
    [SerializeField] private float minHitSpeed = 1.0f; // Weakest hit that can cause a jump
    [SerializeField] private float maxHitSpeed = 2.0f; // Strongest hit that can cause a jump

    // Detect when the controller enters the collider of the penguin
    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(penguinTag))
            return;

        if(hasTriggeredContact)
            return;


        hasTriggeredContact = true;

        Vector3 velocity = OVRInput.GetLocalControllerVelocity(controller);
        float speed = velocity.magnitude;

        

        if(speed < minHitSpeed)
        {
            Debug.Log("Hit too weak to cause a jump.");
            return;
        }

        // Map speed to jump strength
        float strength = Mathf.InverseLerp(minHitSpeed, maxHitSpeed, speed);
        strength = Mathf.Clamp01(strength); // Clamp between 0 and 1
        
        var penguin = other.gameObject.GetComponentInParent<PenguinJump>();
        if (penguin != null) penguin.jump(strength);

        OVRInput.SetControllerVibration(0.2f, 0.8f, controller);
        Invoke("stopHaptics", 0.1f);
    }

    // Detect when the controller exits the collider of the penguin
    void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag(penguinTag))
            return;
        hasTriggeredContact = false;
    }

    void stopHaptics()
    {
        OVRInput.SetControllerVibration(0, 0, controller);
    }
}
