using System;
using System.Collections.Generic;
using UnityEngine;

public class ShipLandingTracker : MonoBehaviour
{
    [SerializeField] private List<ShipMovement> _shipMovements;

    private readonly HashSet<ShipMovement> _landedShips = new HashSet<ShipMovement>();

    public int TotalCount => _shipMovements.Count;
    public int LandedCount => _landedShips.Count;
    public int RemainingCount => TotalCount - LandedCount;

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