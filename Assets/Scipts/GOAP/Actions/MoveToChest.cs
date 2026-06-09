using UnityEngine;

[System.Serializable]
public class MoveToChest : Action
{
    public override void Enter(ref WorldState worldState) 
    {
        owner.NavMeshAgent.SetDestination(owner.CurrentChest.transform.position);
        owner.CurrentFurnace = null;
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
