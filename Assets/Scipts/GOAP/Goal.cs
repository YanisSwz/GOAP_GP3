using UnityEngine;

[System.Serializable]
public class Goal
{
    [SerializeField]
    private float weight = 0f;

    [SerializeField]
    private WorldStateProperty desiredWorldStateProperties;
    [SerializeField]
    private WorldStateProperty excludedWorldStateProperties;

    public bool GoalAchieved(WorldState worldState) 
    {
        return worldState.CheckProperty(desiredWorldStateProperties, CompareType.All) && worldState.CheckProperty(excludedWorldStateProperties, CompareType.None);
    }
}
