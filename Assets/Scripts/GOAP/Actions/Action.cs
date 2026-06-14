using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[System.Serializable]
public struct CostModifier
{
    public WorldStateProperty conditions;
    public CompareType compareType;
    public float cost;
}

[System.Serializable]
public class Action
{
    protected Agent owner = null;
    protected bool isComplete = false;
    public bool IsComplete { get { return isComplete; } }


    [SerializeField]
    protected string actionName;
    public string Name { get { return actionName; } }

    [Header("--- Cost ---")]
    [SerializeField]
    protected float baseCost = 1f;
    [SerializeField]
    protected List<CostModifier> costModifiers = new List<CostModifier>();

    [Header("--- Preconditions ---")]
    [SerializeField]
    protected WorldStateProperty mustHaveProperties;
    [SerializeField]
    protected WorldStateProperty mustNotHaveProperties;
    public WorldStateProperty MustNotHaveProperties { get { return mustNotHaveProperties; }}

    [Header("--- Effects ---")]
    [SerializeField]
    protected WorldStateProperty propertiesToAdd;
    [SerializeField]
    protected WorldStateProperty propertiesToRemove;

    public bool CheckPreconditions(WorldProperty worldState)
    {
        return worldState.CheckProperty(mustHaveProperties, CompareType.All) && worldState.CheckProperty(mustNotHaveProperties, CompareType.None);
    }

    public bool CheckPreconditions(Goal goal)
    {
        bool mustHave = goal.ExcludedProperties.CheckProperty(mustHaveProperties, CompareType.None);
        bool mustNotHave = goal.DesiredProperties.CheckProperty(mustNotHaveProperties, CompareType.None);

        return mustHave && mustNotHave;
    }

    public bool PartiallySatisfies(Goal goal)
    {
        bool addedProperties = goal.DesiredProperties.CheckProperty(propertiesToAdd, CompareType.Any);
        bool removedProperties = goal.ExcludedProperties.CheckProperty(propertiesToRemove, CompareType.Any);

        return addedProperties || removedProperties;
    }

    public WorldProperty ApplyEffects(WorldProperty worldState)
    {
        WorldProperty newWorldState = new WorldProperty(worldState);
        newWorldState.SetProperty(propertiesToAdd, true);
        newWorldState.SetProperty(propertiesToRemove, false);

        return newWorldState;
    }

    public Goal RegressEffects(Goal goal)
    {
        Goal newGoal = new Goal(goal);
        newGoal.DesiredProperties.SetProperty(propertiesToAdd, false);
        newGoal.ExcludedProperties.SetProperty(propertiesToRemove, false);
        newGoal.DesiredProperties.SetProperty(mustHaveProperties, true);
        
        return newGoal;
    }

    public void ApplyEffects(ref WorldProperty worldState)
    {
        worldState.SetProperty(propertiesToAdd, true);
        worldState.SetProperty(propertiesToRemove, false);
    }

    public float GetCost(WorldProperty worldState)
    {
        if (costModifiers.Count == 0)
            return baseCost;

        float finalCost = 0f;
        for (int i = 0; i < costModifiers.Count; ++i)
        {
            finalCost += worldState.CheckProperty(costModifiers[i].conditions, costModifiers[i].compareType) ? costModifiers[i].cost : 0f;
        }
        return finalCost;
    }

    public void SetOwner(Agent _owner) { owner = _owner; }
    public virtual bool Enter(ref WorldProperty worldState)
    {
        isComplete = false;
        if (!CheckPreconditions(worldState))
        {
            Fail();
            return false;
        }
        return true;
    }
    public virtual void Execute(ref WorldProperty worldState) { }
    public virtual void Fail() { owner.InvalidatePlan(); }
    public virtual void Exit() { }
    public virtual void Interrupt() { }
}
