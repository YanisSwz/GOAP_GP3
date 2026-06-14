using System.Collections.Generic;

[System.Serializable]
public class DepositToChest : Goal
{
    public DepositToChest(DepositToChest goal) : base(goal) { }

    public override void Evaluate(WorldProperty worldState)
    {
        weight = worldState.CheckProperty(WorldStateProperty.HasIron) ? (int)priority : (int)GoalPriority.None;
    }
}
