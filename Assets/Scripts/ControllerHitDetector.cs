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


    // Detect when the controller enters the collider of the penguin
    void OnTriggerEnter(Collider other)
    {
        Debug.Log("Trigger entered by: " + other.gameObject.tag);
        if (!other.gameObject.CompareTag(penguinTag))
            return;

        if(hasTriggeredContact)
            return;
        Debug.Log("Penguin hit by controller!");
        hasTriggeredContact = true;
        var penguin = other.gameObject.GetComponentInParent<PenguinController>();
        if (penguin != null) penguin.jump();
    }

    // Detect when the controller exits the collider of the penguin
    void OnTriggerExit(Collider other)
    {
        if (!other.gameObject.CompareTag(penguinTag))
            return;
        hasTriggeredContact = false;
    }
}
