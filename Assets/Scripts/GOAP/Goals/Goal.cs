using UnityEngine;

[System.Serializable]
public class Goal
{
    [SerializeField]
    protected string goalName = "";
    public string Name {  get { return goalName; } }
    [SerializeField]
    protected float weight = 0f;
    [SerializeField]
    protected float maxWeight = 0f;
    public float Weight { get { return weight; } }

    [SerializeField]
    protected WorldStateProperty relevantWorldStateProperties;
    [SerializeField]
    protected WorldStateProperty desiredWorldStateProperties;
    [SerializeField]
    protected WorldStateProperty excludedWorldStateProperties;

    public WorldState GetWorldState() 
    {
        return new WorldState(desiredWorldStateProperties);
    }

    public bool GoalAchieved(WorldState worldState) 
    {
        return worldState.CheckProperty(desiredWorldStateProperties, CompareType.All) && worldState.CheckProperty(excludedWorldStateProperties, CompareType.None);
    }

    public virtual bool IsRelevant(WorldState worldState) { return worldState.CheckProperty(relevantWorldStateProperties); }
    public virtual void Evaluate(WorldState worldState) { }
}
