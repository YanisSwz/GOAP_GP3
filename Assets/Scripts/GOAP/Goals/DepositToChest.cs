using System.Collections.Generic;

[System.Serializable]
public class DepositToChest : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        weight = worldState.CheckProperty(WorldStateProperty.HasSteel) ? 1f : 0f;
        List<Furnace> ironFurnaces = World.Instance.GetFurnacesWithIron();
        if (ironFurnaces.Count > 0)
            weight += 1f;
    }
}
