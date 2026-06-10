using UnityEngine;

[System.Serializable]
public class MineOre : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        weight = 1f;
    }
}
