using System;
using System.Collections.Generic;

public class ShipPadBalanceConstraint : ILevelGenerationConstraint
{
    private const int InitialCount = 1;

    public bool Validate(LevelGenerationContext context)
    {
        if (context.Ships.Count != context.LandingPads.Count)
            return false;

        Dictionary<ShipType, int> shipCounts = new Dictionary<ShipType, int>();
        Dictionary<ShipType, int> landingPadCounts = new Dictionary<ShipType, int>();

        CountByShipType(shipCounts, context.Ships, ship => ship.Prefab.ShipType);
        CountByShipType(landingPadCounts, context.LandingPads, landingPad => landingPad.Prefab.ShipType);

        foreach (KeyValuePair<ShipType, int> ship in shipCounts)
        {
            if (landingPadCounts.ContainsKey(ship.Key) == false)
                return false;

            if (landingPadCounts[ship.Key] != ship.Value)
                return false;
        }

        return true;
    }

    private void CountByShipType<T>(Dictionary<ShipType, int> counts, IReadOnlyList<T> objects, Func<T, ShipType> shipTypeSelector)
    {
        foreach (T item in objects)
        {
            ShipType shipType = shipTypeSelector(item);

            if (counts.ContainsKey(shipType))
                counts[shipType]++;
            else
                counts.Add(shipType, InitialCount);
        }
    }
}