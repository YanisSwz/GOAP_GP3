using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GetIron : Goal
{
    public GetIron(GetIron goal) : base(goal) { }

    public override void Evaluate(WorldProperty worldState)
    {
        List<Furnace> fullFurnaces = World.Instance.GetFurnacesWithIron();
        WorldStateProperty state = WorldStateProperty.HasIron;
        state |= WorldStateProperty.IsNearOre;
        weight = (worldState.CheckProperty(state, CompareType.None) && fullFurnaces.Count > 0) ? (int)priority : (int)GoalPriority.None;
    }
}
