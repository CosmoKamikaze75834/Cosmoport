using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapBoundsTest : MonoBehaviour
{
    [SerializeField] private LevelTemplate _template;
    [SerializeField] private Transform _testPoint;

    [ContextMenu("Test Map Bounds")]
    private void TestBounds()
    {
        bool isInside = _template.MapBounds.Contains(_testPoint.position);

        Debug.Log($"Point: {_testPoint}. Inside map: {isInside}");
    }
}
