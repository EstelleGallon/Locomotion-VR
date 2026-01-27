using UnityEngine;

/**
 * Hit Penguin Script
 * This script just prints a message when the penguin is hit by the controller for now.
 * Next, it should make the penguin jump.
 */

public class hitPenguin : MonoBehaviour
{

    public OVRInput.Controller controller;
    [SerializeField] private bool isInColliser;
    private GameObject hitObject;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isInColliser)
        {
            Debug.Log("Controller is in Penguin Collider");
        }
        
    }

    // Detect when the controller enters the collider of the penguin
    void OnTriggerEnter(Collider other)
    {
        Debug.Log(
        $"TRIGGER: me={gameObject.name} other={other.gameObject.name}"
        );
        if (other.gameObject.name.Contains("Penguin")) 
        {
            Debug.Log("Hit the Penguin!");
            isInColliser = true;
            hitObject = other.gameObject;
        }
    }

    // Detect when the controller exits the collider of the penguin
    void OnTriggerExit(Collider other)
    {
        Debug.Log(
        $"TRIGGER EXIT: me={gameObject.name} other={other.gameObject.name}"
        );
        if (other.gameObject.name.Contains("Penguin")) 
        {
            Debug.Log("Exited the Penguin Collider");
            isInColliser = false;
            hitObject = null;
        }
    }
}
