using UnityEngine;

[System.Serializable]
public class SmeltOre : Action
{
    public override void Execute(ref WorldState worldState)
    {
        if(owner.TargetFurnace == null) 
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
