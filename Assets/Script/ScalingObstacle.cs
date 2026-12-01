using UnityEngine;

public class ScalingObstacle : MonoBehaviour
{
 [Header("Scale Settings")]
    [SerializeField] private float minScale = 1f;
    [SerializeField] private float maxScale = 5f;
    [SerializeField] private float scaleSpeed = 1f;

    [Header("Animation")]
    [SerializeField] private bool animationEnabled = true;

    private bool isGrowing = true;
    private float currentScale;

    void Start()
    {
        minScale = Mathf.Max(0.01f, minScale);
        maxScale = Mathf.Max(minScale + 0.01f, maxScale);
        scaleSpeed = Mathf.Max(0f, scaleSpeed);

        currentScale = minScale;
        transform.localScale = Vector3.one * currentScale;
    }

    void Update()
    {
        if (!animationEnabled)
            return;

        if (isGrowing)
        {
            currentScale += scaleSpeed * Time.deltaTime;

            if (currentScale >= maxScale)
            {
                currentScale = maxScale;
                isGrowing = false;
            }
        }
        else
        {
            currentScale -= scaleSpeed * Time.deltaTime;

            if (currentScale <= minScale)
            {
                currentScale = minScale;
                isGrowing = true;
            }
        }

        transform.localScale = Vector3.one * currentScale;
    }
}
