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
    
    [SerializeField] private float minHitSpeed = 0.4f; // Weakest hit that can cause a jump
    [SerializeField] private float maxHitSpeed = 2.0f; // Strongest hit that can cause a jump

    // Detect when the controller enters the collider of the penguin
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("ControllerHitDetector: OnTriggerEnter with " + other.gameObject.name);
        Debug.Log("ControllerHitDetector: Other tag is " + other.gameObject.tag);
        Debug.Log("ControllerHitDetector: Penguin tag is " + penguinTag);
        Debug.Log(other.gameObject.CompareTag(penguinTag) ? "Tags match!" : "Tags do not match.");
        // Equals(other.gameObject.tag, penguinTag)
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
        
        var penguin = other.gameObject.GetComponentInParent<PenguinController>();
        if (penguin != null) penguin.jump(strength);
        else Debug.LogWarning("PenguinController component not found on the penguin object.");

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
