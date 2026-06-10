using System.Collections.Generic;

[System.Serializable]
public class DepositToChest : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        weight = worldState.CheckProperty(WorldStateProperty.HasIron) ? maxWeight : 0f;
    }
}
