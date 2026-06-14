using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class MineOre : Goal
{
    public MineOre(Goal goal) : base(goal){}

    public override void Evaluate(WorldProperty worldState)
    {
        weight = World.Instance.OreChunks.Count > 0 ? (int)priority : (int)GoalPriority.None;
    }
}
