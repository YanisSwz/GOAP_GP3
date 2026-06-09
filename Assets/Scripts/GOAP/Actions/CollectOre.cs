using System.Collections.Generic;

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
            owner.AddOre(1);
            List<Furnace> availableFurnaces = World.Instance.GetAvailableFurnaces(owner.OreCount);
            if (availableFurnaces.Count > 0)
            {
                isComplete = true;
                ApplyEffects(ref worldState);
            }
            else 
            {
                owner.InvalidatePlan();
            }
        }
    }
}
