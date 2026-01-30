using UnityEngine;
using UnityEngine.Events;

public class MyGrab : MonoBehaviour
{
    public OVRInput.Controller controller;

    [Header("Grab Events")]
    public UnityEvent<GameObject> OnGrab;
    public UnityEvent<GameObject> OnRelease;

    private float triggerValue;
    private bool isInCollider;
    private bool isSelected;
    private GameObject selectedObj;

    void Update()
    {
        triggerValue = OVRInput.Get(OVRInput.Axis1D.PrimaryHandTrigger, controller);

        if (!isInCollider || selectedObj == null) return;

        if (!isSelected && triggerValue > 0.95f)
        {
            Grab();
        }
        else if (isSelected && triggerValue < 0.95f)
        {
            Release();
        }
    }

    void Grab()
    {
        isSelected = true;
        selectedObj.transform.parent.transform.parent = transform;
        OnGrab?.Invoke(selectedObj);
    }

    void Release()
    {
        isSelected = false;
        selectedObj.transform.parent.transform.parent = null;
        OnRelease?.Invoke(selectedObj);
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("objectT"))
        {
            isInCollider = true;
            selectedObj = other.gameObject;
        }
    }

    void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("objectT"))
        {
            isInCollider = false;
            selectedObj = null;
        }
    }
}
