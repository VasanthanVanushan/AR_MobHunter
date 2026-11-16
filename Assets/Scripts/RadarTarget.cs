
using System.Collections.Generic;
using UnityEngine;

public class RadarTarget : MonoBehaviour
{
    public enum TargetType
    {
        Enemy,
        MedKit
    }

    public TargetType targetType;

    public static List<RadarTarget> ActiveTargets =
        new List<RadarTarget>();

    private void OnEnable()
    {
        if (!ActiveTargets.Contains(this))
            ActiveTargets.Add(this);
    }

    private void OnDisable()
    {
        ActiveTargets.Remove(this);
    }
}
