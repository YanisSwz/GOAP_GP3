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

    [Header("--- Effects ---")]
    [SerializeField]
    protected WorldStateProperty propertiesToAdd;
    [SerializeField]
    protected WorldStateProperty propertiesToRemove;

    public bool CheckPreconditions(WorldState worldState) 
    {
        return worldState.CheckProperty(mustHaveProperties, CompareType.All) && worldState.CheckProperty(mustNotHaveProperties, CompareType.None);
    }

    public bool PartiallySatisfies(WorldState worldState) 
    {
        bool addedProperties = worldState.CheckProperty(propertiesToAdd, CompareType.Any);
        if (propertiesToAdd == WorldStateProperty.None)
            addedProperties = true;
        bool removedProperties = worldState.CheckProperty(propertiesToRemove, CompareType.None);
        return addedProperties && removedProperties;
    }

    public WorldState ApplyEffects(WorldState worldState) 
    {
        WorldState newWorldState = new WorldState(worldState);
        newWorldState.SetProperty(propertiesToAdd, true);
        newWorldState.SetProperty(propertiesToRemove, false);

        return newWorldState;
    }

    public WorldState RegressEffects(WorldState worldState) 
    {
        WorldState newWorldState = new WorldState(worldState);
        newWorldState.SetProperty(propertiesToAdd, false);
        newWorldState.SetProperty(propertiesToRemove, true);

        return newWorldState;
    }

    public void ApplyEffects(ref WorldState worldState)
    {
        worldState.SetProperty(propertiesToAdd, true);
        worldState.SetProperty(propertiesToRemove, false);
    }

    public float GetCost(WorldState worldState) 
    {
        if(costModifiers.Count == 0)
            return baseCost;

        float finalCost = 0f;
        for(int i = 0; i < costModifiers.Count; ++i)
        {
            finalCost += worldState.CheckProperty(costModifiers[i].conditions, costModifiers[i].compareType) ? costModifiers[i].cost : 0f;
        }
        return finalCost;
    }

    public void SetOwner(Agent _owner) { owner = _owner; }
    public virtual bool Enter(ref WorldState worldState) 
    {
        isComplete = false;
        if (!CheckPreconditions(worldState))
        {
            Fail();
            return false;
        }
        return true;
    }
    public virtual void Execute(ref WorldState worldState) {}
    public virtual void Fail() { owner.InvalidatePlan(); }
    public virtual void Exit() {}
    public virtual void Interrupt() {}
}
