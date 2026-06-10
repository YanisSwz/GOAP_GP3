using System.Collections.Generic;

[System.Serializable]
public class DepositToChest : Goal
{
    public override bool IsRelevant(WorldState worldState)
    {
        return worldState.CheckProperty(relevantWorldStateProperties);
    }

    public override void Evaluate(WorldState worldState)
    {
        List<Furnace> fullFurnaces = World.Instance.GetFurnacesWithIron();
        weight = (worldState.CheckProperty(WorldStateProperty.HasOre, CompareType.None) && fullFurnaces.Count > 0) ? 3f : 0f;
    }
}
