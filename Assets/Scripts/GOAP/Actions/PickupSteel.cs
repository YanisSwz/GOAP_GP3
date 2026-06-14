using UnityEngine;

[System.Serializable]
public class PickupSteel : Action
{
    public override void Execute(ref WorldProperty worldState)
    {
        if (owner.TargetFurnace == null)
        {
            Fail();
            return;
        }

        if (owner.TargetFurnace.TryPickUp()) 
        {
            isComplete = true;
            ApplyEffects(ref worldState);
        }
        else 
        {
            Fail();
        }
    }
}
