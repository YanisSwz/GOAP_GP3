using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CraftIron : Goal
{
    public CraftIron(CraftIron goal) : base(goal) { }

    public override void Evaluate(WorldProperty worldState)
    {
        List<Furnace> availableFurnaces = World.Instance.GetAvailableFurnaces(Furnace.OreCost);
        weight = (worldState.CheckProperty(WorldStateProperty.HasOre) && availableFurnaces.Count > 0) ? (int)priority : (int)GoalPriority.None;
    }
}
