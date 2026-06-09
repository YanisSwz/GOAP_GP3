using UnityEngine;

[System.Serializable]
public class MineOre : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        weight = worldState.CheckProperty(WorldStateProperty.HasOre) ? 0f : 1f;
    }
}
