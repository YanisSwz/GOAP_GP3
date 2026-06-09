using UnityEngine;

[System.Serializable]
public class CraftIron : Goal
{
    public override void Evaluate(WorldState worldState)
    {
        weight = worldState.CheckProperty(WorldStateProperty.HasOre) ? 1f : 0f;
    }
}
