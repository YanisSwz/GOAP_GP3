using UnityEngine;

[System.Serializable]
public class Action
{
    [SerializeField]
    private string actionName;
    public string Name { get { return actionName; } }

    [SerializeField]
    private float cost = 0f;
    public float Cost {  get { return cost; } }

    [Header("--- Preconditions ---")]
    [SerializeField]
    private WorldStateProperty mustHaveProperties;
    [SerializeField]
    private WorldStateProperty mustNotHaveProperties;

    [Header("--- Effects ---")]
    [SerializeField]
    private WorldStateProperty propertiesToAdd;
    [SerializeField]
    private WorldStateProperty propertiesToRemove;

    public bool CheckPreconditions(WorldState worldState) 
    {
        return worldState.CheckProperty(mustHaveProperties, CompareType.All) && worldState.CheckProperty(mustNotHaveProperties, CompareType.None);
    }

    public WorldState ApplyEffects(WorldState worldState) 
    {
        WorldState newWorldState = new WorldState(worldState);
        newWorldState.SetProperty(propertiesToAdd, true);
        newWorldState.SetProperty(propertiesToRemove, false);

        return newWorldState;
    }
}
