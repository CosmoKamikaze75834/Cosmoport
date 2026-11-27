using System.Collections.Generic;
using UnityEngine;

//поиск конкретно площадки
public class LandingPadDetector : MonoBehaviour
{
    [SerializeField] private List<LandingPad> _landingPads;

    public LandingPad FindPad(Vector3 endPoint)
    {
        foreach (LandingPad pad in _landingPads)
        {
            if (pad.LandingArea.ContainsPoint(endPoint))
            {
                return pad;
            }
        }

        return null;
    }

    public LandingPad FindReservedPad(Ship ship)
    {
        foreach (LandingPad pad in _landingPads)
        {
            if (pad.IsReservedFor(ship))
                return pad;
        }

        return null;
    }
}