using UnityEngine;

public enum GoalPriority : int
{
    None = 0,
    Default = 1,
    Low = 2, 
    Medium = 3, 
    High = 4
}

[System.Serializable]
public class Goal
{
    public Goal(Goal goal) 
    {
        relevantWorldProperties = new (goal.relevantWorldProperties);
        desiredWorldProperties = new (goal.desiredWorldProperties);
        excludedWorldProperties = new (goal.excludedWorldProperties);
        goalName = goal.Name;
        priority = goal.priority;
        weight = goal.weight;
    }

    [SerializeField]
    protected string goalName = "";
    public string Name {  get { return goalName; } }
    [SerializeField]
    protected GoalPriority priority = GoalPriority.Default;

    protected int weight = 0;
    public int Weight { get { return weight; } }

    [SerializeField]
    protected WorldProperty relevantWorldProperties;
    [SerializeField]
    protected WorldProperty desiredWorldProperties;
    [SerializeField]
    protected WorldProperty excludedWorldProperties;

    public WorldProperty DesiredProperties { get { return desiredWorldProperties; } }
    public WorldProperty ExcludedProperties { get { return excludedWorldProperties; } }

    public bool GoalAchieved(WorldProperty worldState) 
    {
        return worldState.CheckProperty(desiredWorldProperties.Properties, CompareType.All) && worldState.CheckProperty(excludedWorldProperties.Properties, CompareType.None);
    }

    public virtual bool IsRelevant(WorldProperty worldState) { return worldState.CheckProperty(relevantWorldProperties.Properties); }
    public virtual void Evaluate(WorldProperty worldState) { }
}
