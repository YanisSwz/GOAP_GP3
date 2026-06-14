using UnityEngine;

[System.Serializable]
public class SmeltOre : Action
{
    public override void Execute(ref WorldProperty worldState)
    {
        if(owner.TargetFurnace == null || !owner.TargetFurnace.CanCraft(owner.OreCount)) 
        {
            Fail();
            return;
        }

        owner.TargetFurnace.TryCraft(owner.OreCount);
        owner.AddOre(-Furnace.OreCost);
        isComplete = true;
        ApplyEffects(ref worldState);
    }
}
