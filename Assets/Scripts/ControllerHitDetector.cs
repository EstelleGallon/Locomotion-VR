using UnityEngine;

/**
 * Hit Penguin Script
 * This script handles the collision detection between the VR controller and the penguin.
 * When the controller collides with the penguin with sufficient speed, it triggers a jump action
 called on the PenguinJump component attached to the penguin.
 */

public class ControllerHitDetector : MonoBehaviour
{
    private bool hasTriggeredContact = false;
    [SerializeField] private string penguinTag = "penguin";

    [Tooltip("L Touch or R Touch")]
    [SerializeField] private OVRInput.Controller controller;
    
    [Header("Hit Strength Settings")]
    [SerializeField] private float minHitSpeed = 0.4f; // Weakest hit that can cause a jump
    [SerializeField] private float maxHitSpeed = 2.0f; // Strongest hit that can cause a jump

    // Detect when the controller enters the collider of the penguin
    void OnTriggerEnter(Collider other)
    {
        if (!other.gameObject.CompareTag(penguinTag))
            return;

        Debug.Log("hasTriggeredContact: " + hasTriggeredContact);
        if (hasTriggeredContact)
            return;


        hasTriggeredContact = true;

        Vector3 velocity = OVRInput.GetLocalControllerVelocity(controller);
        float speed = velocity.magnitude;

        // Map speed to jump strength
        float strength = Mathf.InverseLerp(minHitSpeed, maxHitSpeed, speed);
        strength = Mathf.Clamp01(strength); // Clamp between 0 and 1
        
        var penguin = other.gameObject.GetComponentInParent<PenguinJump>();
        if (penguin != null) penguin.jump(strength);
        else Debug.LogWarning("PenguinJump component not found on the penguin object.");

        // Trigger haptic feedback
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
