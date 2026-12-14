using UnityEngine;

public class ShipCollisionCenterCalculator : MonoBehaviour
{
    public Vector3 Calculate(LevelTemplate template, ShipSpawnData ship)
    {
        ShipCollisionArea collisionArea = ship.Prefab.CollisionArea;

        Vector3 worldPosition = template.transform.TransformPoint(ship.Position);
        Quaternion worldRotation = template.transform.rotation * ship.Rotation;

        Vector3 centerOffset = collisionArea.transform.position - ship.Prefab.transform.position;
        Quaternion rotationOffset = worldRotation * Quaternion.Inverse(ship.Prefab.transform.rotation);

        return worldPosition + rotationOffset * centerOffset;
    }
}