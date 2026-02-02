using UnityEngine;

public class SeatAnchor : MonoBehaviour
{
    [SerializeField] private Transform seatAnchor;

    void LateUpdate()
    {
        transform.position = seatAnchor.position;
    }
}
