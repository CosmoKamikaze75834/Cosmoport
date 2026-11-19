using System;
using UnityEngine;

public interface IRouteInput
{
    event Action<Vector2> PointerPressed;
    event Action<Vector2> PointerMoved;
    event Action PointerReleased;
}