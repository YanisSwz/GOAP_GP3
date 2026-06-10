using UnityEngine;

[System.Serializable]
public class Goal
{
    [SerializeField]
    protected string goalName = "";

    [SerializeField]
    protected float weight = 0f;
    public float Weight { get { return weight; } }

    [SerializeField]
    protected WorldStateProperty relevantWorldStateProperties;
    [SerializeField]
    protected WorldStateProperty desiredWorldStateProperties;
    [SerializeField]
    protected WorldStateProperty excludedWorldStateProperties;

    public bool GoalAchieved(WorldState worldState) 
    {
        return worldState.CheckProperty(desiredWorldStateProperties, CompareType.All) && worldState.CheckProperty(excludedWorldStateProperties, CompareType.None);
    }

    public virtual bool IsRelevant(WorldState worldState) { return true; }
    public virtual void Evaluate(WorldState worldState) { }
}
