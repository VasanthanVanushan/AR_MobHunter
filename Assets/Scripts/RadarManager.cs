
using System.Collections.Generic;
using UnityEngine;

public class RadarManager : MonoBehaviour
{
    [Header("References")]
    public Transform arCamera;
    public RectTransform radarArea;
    public GameObject enemyDotPrefab;

    [Header("Radar Settings")]
    public float radarRange = 30f;
    public float radarRadius = 90f;

    private Dictionary<RadarTarget, RectTransform> dots =
        new Dictionary<RadarTarget, RectTransform>();

    void Update()
    {
        UpdateRadar();
    }

    void UpdateRadar()
    {
        if (arCamera == null) return;

        // Remove dots for destroyed enemies
        List<RadarTarget> removed = new List<RadarTarget>();

        foreach (var pair in dots)
        {
            if (pair.Key == null)
                removed.Add(pair.Key);
        }

        foreach (var target in removed)
        {
            if (dots[target] != null)
                Destroy(dots[target].gameObject);

            dots.Remove(target);
        }

        // Update active enemy positions
        foreach (RadarTarget target in RadarTarget.ActiveTargets)
        {
            if (target == null) continue;

            if (!dots.ContainsKey(target))
            {
                GameObject dot = Instantiate(
                    enemyDotPrefab, radarArea);

                dots.Add(
                    target,
                    dot.GetComponent<RectTransform>());
            }

            // Calculate position relative to camera direction
            Vector3 direction =
                target.transform.position - arCamera.position;

            Quaternion yawRotation =
                Quaternion.Euler(0, arCamera.eulerAngles.y, 0);

            Vector3 localDirection =
                Quaternion.Inverse(yawRotation) * direction;

            Vector2 radarPosition = new Vector2(
                localDirection.x,
                localDirection.z
            );

            // Convert world distance into radar distance
            radarPosition =
                radarPosition / radarRange * radarRadius;

            // Keep dots inside the radar
            radarPosition = Vector2.ClampMagnitude(
                radarPosition, radarRadius);

            dots[target].anchoredPosition = radarPosition;
        }
    }
}
