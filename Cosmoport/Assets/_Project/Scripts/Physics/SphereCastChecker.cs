using UnityEngine;

// Выполнение физической проверки между двумя точками
public class SphereCastChecker : MonoBehaviour
{
    [SerializeField] private LayerMask _layerMask;

    //есть ли препятсиве?
    //ignoredTransform - Корневой объект выбранного космолёта, коллайдеры которого необходимо игнорировать.
    public bool HasHit(Vector3 startPoint, Vector3 endPoint, float radius, Transform ignoredTransform)
    {
        Vector3 displacement = endPoint - startPoint;
        Vector3 direction = displacement.normalized;
        float distance = displacement.magnitude;

        if (distance <= Mathf.Epsilon)
            return false;

        RaycastHit[] hits = Physics.SphereCastAll(startPoint, radius, direction, distance, _layerMask, QueryTriggerInteraction.Ignore);

        foreach (var hit in hits)
        {
            if (hit.collider.transform.IsChildOf(ignoredTransform))
                continue;

            return true;
        }

        return false;
    }
}