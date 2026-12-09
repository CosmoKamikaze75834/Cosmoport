using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "Level Generation/Object Catalog")]
public class LevelObjectCatalog : ScriptableObject
{
    [SerializeField] private List<Ship> _ships;
    [SerializeField] private List<LandingPad> _landingPads;
    [SerializeField] private List<Obstacle> _obstacles;

    public IReadOnlyList<Ship> Ships => _ships;
    public IReadOnlyList<LandingPad> LandingPads => _landingPads;
    public IReadOnlyList<Obstacle> Obstacles => _obstacles;
}