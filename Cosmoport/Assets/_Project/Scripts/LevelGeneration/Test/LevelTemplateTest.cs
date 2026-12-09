using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LevelTemplateTest : MonoBehaviour
{
    [SerializeField] private LevelTemplate _template;

    [ContextMenu("Test Level Template")]
    private void TestTemplate()
    {
        if (_template == null)
        {
            Debug.LogError("LevelTemplate is not assigned.");
            return;
        }

        Debug.Log($"Template: {_template.name}");

        PrintPoints("Landing pads", _template.LandingPadPoints);
        PrintPoints("Ships", _template.ShipSpawnPoints);
        PrintPoints("Obstacles", _template.ObstaclePoints);
    }

    private void PrintPoints(string groupName, IReadOnlyList<Transform> points)
    {
        Debug.Log($"{groupName} count: {points.Count}");

        foreach (Transform point in points)
        {
            Vector3 localPosition = _template.transform.InverseTransformPoint(point.position);

            Debug.Log($"{point.name}: {localPosition}");
        }
    }
}
