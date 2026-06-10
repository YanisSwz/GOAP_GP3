using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class GetIron : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        List<Furnace> fullFurnaces = World.Instance.GetFurnacesWithIron();
        WorldStateProperty state = WorldStateProperty.HasIron;
        state |= WorldStateProperty.IsNearOre;
        weight = (worldState.CheckProperty(state, CompareType.None) && fullFurnaces.Count > 0) ? maxWeight : 0f;
    }
}
