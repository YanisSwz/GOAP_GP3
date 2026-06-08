using UnityEngine;

[System.Serializable]
public class MoveToFurnace : Action
{
    public override void Enter(ref WorldState worldState) 
    { 
        owner.NavMeshAgent.SetDestination(owner.CurrentFurnace.transform.position);
        owner.CurrentChunk = null;
    }
    public override void Execute(ref WorldState worldState) 
    {
        if (owner.ReachedDestination())
        {
            isComplete = true;
            owner.NavMeshAgent.SetDestination(owner.transform.position);
            ApplyEffects(ref worldState);
        }
    }

    public override void Interrupt() { }
}
