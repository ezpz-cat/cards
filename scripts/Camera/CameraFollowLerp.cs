using UnityEngine;
using System.Collections;

public class CameraFollowLerp : MonoBehaviour
{
    public static CameraFollowLerp Instance;

    public float moveDuration = 0.8f;
    public Vector3 offset = new Vector3(0, 0, -10f); // default camera z

    void Awake()
    {
        Instance = this;
    }

    public void Follow(Vector3 worldPosition)
    {
        StopAllCoroutines();
        StartCoroutine(LerpTo(worldPosition));
    }

    private IEnumerator LerpTo(Vector3 targetPosition)
    {
        Vector3 start = transform.position;
        Vector3 end = targetPosition + offset;

        float t = 0f;
        while (t < 1f)
        {
            t += Time.deltaTime / moveDuration;

            // Quadratic ease-in-out
            float eased = t < 0.5f
                ? 2f * t * t
                : -1f + (4f - 2f * t) * t;

            transform.position = Vector3.Lerp(start, end, eased);
            yield return null;
        }

        transform.position = end;
    }
}