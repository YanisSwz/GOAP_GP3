using UnityEngine;

[System.Serializable]
public class SmeltOre : Action
{
    public override void Enter(ref WorldState worldState)
    {
        owner.CurrentFurnace.TryCraft(1);
        isComplete = true;
        ApplyEffects(ref worldState);
    }

    public override void Execute(ref WorldState worldState)
    {
    }
}
