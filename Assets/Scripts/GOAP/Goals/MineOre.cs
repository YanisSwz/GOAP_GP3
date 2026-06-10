using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MineOre : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        List<Furnace> fullFurnaces = World.Instance.GetFurnacesWithIron();
        weight = (fullFurnaces.Count == 0 && World.Instance.OreChunks.Count > 0) ? maxWeight : 0f;
    }
}
