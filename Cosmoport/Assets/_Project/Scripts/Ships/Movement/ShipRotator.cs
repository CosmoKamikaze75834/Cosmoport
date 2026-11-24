using UnityEngine;

public class ShipRotator
{
    private const float MinDirectionMagnitude = 0.001f;
    private const float HorizontalDirectionY = 0f;

    private readonly Transform _shipTransform;
    private readonly float _rotationSpeed;

    public ShipRotator(Transform shipTransform, float rotationSpeed)
    {
        _shipTransform = shipTransform;
        _rotationSpeed = rotationSpeed;
    }

    public bool TryCalculateTargetRotation(Vector3 direction, out Quaternion targetRotation)
    {
        direction.y = HorizontalDirectionY;

        if (direction.sqrMagnitude <= MinDirectionMagnitude * MinDirectionMagnitude)
        {
            targetRotation = _shipTransform.rotation;
            return false;
        }

        targetRotation = Quaternion.LookRotation(direction);

        return true;
    }

    public void RotateTowards(Quaternion targetRotation)
    {
        _shipTransform.rotation = Quaternion.RotateTowards(_shipTransform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }
}