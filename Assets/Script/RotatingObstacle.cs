
using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    [Header("Rotation Settings")]
    [SerializeField] private Vector3 rotationAxis = Vector3.up;
    [SerializeField] private float rotationSpeed = 90f;

    [Header("Animation")]
    [SerializeField] private bool animationEnabled = true;

    void Update()
    {
        if (!animationEnabled)
            return;

        if (rotationAxis.sqrMagnitude == 0f)
            return;

        transform.Rotate(
            rotationAxis.normalized,
            rotationSpeed * Time.deltaTime,
            Space.Self
        );
    }
}
