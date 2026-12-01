using System;
using System.Collections.Generic;
using UnityEngine;

//учёт количества космолётов и прогресса их посадки на уровне.
public class ShipLandingTracker : MonoBehaviour
{
    [SerializeField] private List<ShipMovement> _shipMovements;//все космолёты

    private readonly HashSet<ShipMovement> _landedShips = new HashSet<ShipMovement>();//успешно посаженные космолёты

    public int TotalCount => _shipMovements.Count;//общее количество
    public int LandedCount => _landedShips.Count;//посаженных
    public int RemainingCount => TotalCount - LandedCount;//оставшиеся

    public event Action<int> LandedCountChanged;
    public event Action AllShipsLanded;

    private void OnEnable()
    {
        foreach (var shipMovement in _shipMovements)
            shipMovement.LandingCompleted += OnLandingCompleted;
    }

    private void OnDisable()
    {
        foreach (var shipMovement in _shipMovements)
            shipMovement.LandingCompleted -= OnLandingCompleted;
    }

    private void OnLandingCompleted(ShipMovement shipMovement)
    {
        bool isAdded = _landedShips.Add(shipMovement);

        if (isAdded == false)
            return;

        LandedCountChanged?.Invoke(LandedCount);

        if (LandedCount == TotalCount)
            AllShipsLanded?.Invoke();
    }
}