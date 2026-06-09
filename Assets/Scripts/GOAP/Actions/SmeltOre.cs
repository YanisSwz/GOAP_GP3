using UnityEngine;

[System.Serializable]
public class SmeltOre : Action
{
    public override void Enter(ref WorldState worldState)
    {
        owner.CurrentFurnace.TryCraft(owner.OreCount);
        owner.AddOre(-Furnace.OreCost);
        isComplete = true;
        ApplyEffects(ref worldState);
    }

    public override void Execute(ref WorldState worldState)
    {

    }
}
