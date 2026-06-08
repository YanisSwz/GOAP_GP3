using UnityEngine;

[System.Serializable]
public class MoveToOre : Action
{
    public override void Enter(ref WorldState worldState) { owner.NavMeshAgent.SetDestination(owner.CurrentChunk.transform.position); }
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
