using UnityEngine;

[System.Serializable]
public class Goal
{
    [SerializeField]
    private float weight = 0f;

    [SerializeField]
    private WorldState desiredWorldState;

    public bool GoalAchieved(WorldState worldState) 
    {
        return worldState.CheckProperty(desiredWorldState.Properties, CompareType.All);
    }
}
