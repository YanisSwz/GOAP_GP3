using UnityEngine;

[System.Serializable]
public class CollectOre : Action
{
    public override void Enter(ref WorldState worldState)
    {
    }

    public override void Execute(ref WorldState worldState)
    {
        owner.CurrentChunk.ReserveOre();
        if (owner.CurrentChunk.PickUpOre())
        {
            isComplete = true;
            ApplyEffects(ref worldState);
        }
    }
}
