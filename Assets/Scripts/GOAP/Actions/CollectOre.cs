using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class CollectOre : Action
{
    [SerializeField]
    private float miningRate = 1f;
    private float miningTime = 0f;

    public override bool Enter(ref WorldProperty worldState)
    {
        if (!base.Enter(ref worldState))
            return false;

        miningTime = Time.time;
        return true;
    }

    public override void Execute(ref WorldProperty worldState)
    {
        if(owner.TargetChunk == null) 
        {
            Fail();
            return;
        }

        if (Time.time >= miningTime + miningRate)
        {
            owner.TargetChunk.ReserveOre();
            if (owner.TargetChunk.PickUpOre(1))
            {
                owner.AddOre(1);
                if (owner.OreCount >= Furnace.OreCost)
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
}
