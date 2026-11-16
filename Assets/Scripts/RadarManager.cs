
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RadarManager : MonoBehaviour
{
    [Header("References")]
    public Transform arCamera;
    public RectTransform radarArea;

    [Header("Radar Dot Prefabs")]
    public GameObject enemyDotPrefab;
    public GameObject medKitDotPrefab;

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
        if (arCamera == null || radarArea == null)
            return;

        // Remove dots for destroyed targets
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

        // Update active target positions
        foreach (RadarTarget target in RadarTarget.ActiveTargets)
        {
            if (target == null)
                continue;

            if (!dots.ContainsKey(target))
            {
                GameObject prefab = target.targetType ==
                    RadarTarget.TargetType.Enemy
                    ? enemyDotPrefab
                    : medKitDotPrefab;

                if (prefab == null)
                    continue;

                GameObject dot = Instantiate(prefab, radarArea);

                dots.Add(
                    target,
                    dot.GetComponent<RectTransform>()
                );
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

            // Keep dots inside radar
            radarPosition = Vector2.ClampMagnitude(
                radarPosition, radarRadius
            );

            dots[target].anchoredPosition = radarPosition;
        }
    }
}
