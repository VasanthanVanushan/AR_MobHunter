
using UnityEngine;
using System.Collections;

public class BulletTrailEffect : MonoBehaviour
{
    [Header("Trail Settings")]
    public LineRenderer lineRenderer;

    public float trailDuration = 0.5f;

    private Coroutine hideCoroutine;

    private void Awake()
    {
        if (lineRenderer == null)
        {
            lineRenderer = GetComponent<LineRenderer>();
        }

        if (lineRenderer == null)
        {
            Debug.LogError("Line Renderer is missing!");
            return;
        }

        lineRenderer.enabled = true;
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = 0;

        lineRenderer.widthMultiplier = 0.05f;
    }

    public void ShowTrail(Vector3 start, Vector3 end)
    {
        if (lineRenderer == null)
        {
            Debug.LogError("Line Renderer reference is missing!");
            return;
        }

        if (hideCoroutine != null)
        {
            StopCoroutine(hideCoroutine);
        }

        lineRenderer.enabled = true;
        lineRenderer.positionCount = 2;

        lineRenderer.SetPosition(0, start);
        lineRenderer.SetPosition(1, end);

        Debug.Log("BULLET TRAIL DISPLAYED");
        Debug.Log("Start: " + start);
        Debug.Log("End: " + end);

        hideCoroutine = StartCoroutine(HideTrail());
    }

    private IEnumerator HideTrail()
    {
        yield return new WaitForSecondsRealtime(trailDuration);

        lineRenderer.positionCount = 0;

        hideCoroutine = null;
    }
}
