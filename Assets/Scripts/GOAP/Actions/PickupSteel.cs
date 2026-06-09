using UnityEngine;

[System.Serializable]
public class PickupSteel : Action
{
    public override void Execute(ref WorldState worldState)
    {
        if (owner.CurrentFurnace.TryPickUp()) 
        {
            isComplete = true;
            ApplyEffects(ref worldState);
        }
    }
}
