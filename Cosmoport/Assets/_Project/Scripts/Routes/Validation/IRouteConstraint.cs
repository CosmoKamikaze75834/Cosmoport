using UnityEngine;

//контракт проверки ограничений
public interface IRouteConstraint

    //маршрут допустим?
{                //последн€€ точка маршрута
    bool IsValid(Vector3 lastPointRoute, Vector3 newPoint, Ship ship);
}