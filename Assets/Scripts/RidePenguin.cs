using UnityEngine;

public class RidePenguin : MonoBehaviour
{
    [SerializeField] private Transform seatAnchor;

    void LateUpdate()
    {
        transform.position = seatAnchor.position;
    }
}
