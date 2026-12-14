using UnityEngine;

public class BoxColliderGeometry
{
    public Vector3 Center { get; }
    public Quaternion Rotation { get; }
    public Vector3 HalfSize { get; }

    public BoxColliderGeometry(Vector3 center, Quaternion rotation, Vector3 halfSize)
    {
        Center = center;
        Rotation = rotation;
        HalfSize = halfSize;
    }
}