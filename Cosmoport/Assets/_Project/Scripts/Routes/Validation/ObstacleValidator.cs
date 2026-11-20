using UnityEngine;
using Zenject;

//не допускать построение маршрута через препятсиве и другие космолеты
public class ObstacleValidator : MonoBehaviour, IRouteConstraint
{
    private SphereCastChecker _castChecker;

    public bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship selectedShip)
    {
        //препятсиве обнаружено - маршрут не допустим
        return !_castChecker.HasHit(lastPointRoute, newPoint, selectedShip.CollisionArea.Radius, selectedShip.transform);
    }

    [Inject]
    private void Construct(SphereCastChecker castChecker)
    {
        _castChecker = castChecker;
    }
}