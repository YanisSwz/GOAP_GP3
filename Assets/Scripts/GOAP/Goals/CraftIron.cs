using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CraftIron : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        List<Furnace> availableFurnaces = World.Instance.GetAvailableFurnaces(Furnace.OreCost);
        weight = (worldState.CheckProperty(WorldStateProperty.HasOre) && availableFurnaces.Count > 0) ? maxWeight : 0f;
    }
}
