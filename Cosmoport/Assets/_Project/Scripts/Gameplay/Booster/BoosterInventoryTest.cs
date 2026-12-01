using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Zenject;

public class BoosterInventoryTest : IInitializable
{
    private readonly BoosterInventory _boosterInventory;

    [Inject]
    public BoosterInventoryTest(BoosterInventory boosterInventory)
    {
        _boosterInventory = boosterInventory;
    }

    public void Initialize()
    {
        _boosterInventory.AddBooster();
    }
}