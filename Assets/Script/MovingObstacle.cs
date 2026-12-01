
using UnityEngine;

public class MovingObstacle : MonoBehaviour
{
    [Header("Movement Points")]
    [SerializeField] private Transform pointA;
    [SerializeField] private Transform pointB;

    [Header("Movement Settings")]
    [SerializeField] private float moveSpeed = 2f;

    [Header("Animation")]
    [SerializeField] private bool animationEnabled = true;

    private bool movingToB = true;

    void Update()
    {
        if (!animationEnabled)
            return;

        if (pointA == null || pointB == null)
            return;

        Transform target;

        if (movingToB)
        {
            target = pointB;
        }
        else
        {
            target = pointA;
        }

        transform.position = Vector3.MoveTowards(
            transform.position,
            target.position,
            moveSpeed * Time.deltaTime
        );

        if (Vector3.Distance(transform.position, target.position) < 0.01f)
        {
            if (movingToB)
            {
                movingToB = false;
            }
            else
            {
                movingToB = true;
            }
        }
    }
}
