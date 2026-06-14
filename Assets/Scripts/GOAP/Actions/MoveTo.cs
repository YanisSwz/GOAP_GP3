using UnityEngine;

[System.Serializable]
public class MoveTo : Action
{
    protected GameObject target = null;

    protected virtual void PickTarget() { }

    public override bool Enter(ref WorldProperty worldState) 
    {
        if (!base.Enter(ref worldState))
            return false;

        PickTarget();
        if (target == null)
        {
            Fail();
            return false;
        }
        owner.NavMeshAgent.SetDestination(target.transform.position);
        return true;
    }

    public override void Execute(ref WorldProperty worldState) 
    {
        if(target == null) 
        {
            Fail();
            return;
        }
        
        if (owner.ReachedDestination())
        {
            isComplete = true;
            owner.NavMeshAgent.SetDestination(owner.transform.position);
            ApplyEffects(ref worldState);
        }
    }

    public override void Fail()
    {
        base.Fail();
        owner.NavMeshAgent.SetDestination(owner.transform.position);
    }

    public override void Interrupt() 
    {
        owner.NavMeshAgent.SetDestination(owner.transform.position);
    }
}
