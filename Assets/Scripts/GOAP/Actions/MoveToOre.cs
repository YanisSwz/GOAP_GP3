using UnityEngine;

[System.Serializable]
public class MoveToOre : Action
{
    public override void Enter(ref WorldState worldState) 
    {
        // TODO: add null check if we gathered all the map's minerals
        if (!owner.CurrentChunk)
            owner.SetClosestChunk();
        owner.NavMeshAgent.SetDestination(owner.CurrentChunk.transform.position);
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
