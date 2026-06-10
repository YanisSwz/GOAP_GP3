using System.Collections.Generic;

[System.Serializable]
public class CollectOre : Action
{
    public override void Execute(ref WorldState worldState)
    {
        if(owner.TargetChunk == null) 
        {
            Fail();
            return;
        }

        owner.TargetChunk.ReserveOre();
        if (owner.TargetChunk.PickUpOre(1))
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
                Fail();
            }
        }
    }
}
