using UnityEngine;

public class FaceFish : MonoBehaviour
{
    [SerializeField] private Transform penguinRoot;
    [SerializeField] private Transform fish;
    [SerializeField] private float turnSpeed = 1f;

    void Update()
    {
        if (!fish.gameObject.activeSelf) return;

        Vector3 dir = fish.position - penguinRoot.position;
        dir.y = 0; // Keep only horizontal direction

        if (dir.sqrMagnitude < 0.1f) return; // Avoid zero-length direction

        float angle = Vector3.Angle(penguinRoot.forward, dir);
        if (angle > 30f) return; // dont turn if too far

        Quaternion targetRot = Quaternion.LookRotation(dir);

        penguinRoot.rotation = Quaternion.Slerp(
            penguinRoot.rotation,
            targetRot,
            Time.deltaTime * turnSpeed
        );
    }
}
