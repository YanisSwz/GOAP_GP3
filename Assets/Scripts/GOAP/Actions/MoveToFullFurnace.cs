using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class MoveToFullFurnace : MoveTo
{
    protected override void PickTarget()
    {
        float closest = Mathf.Infinity;
        List<Furnace> availableFurnaces = World.Instance.GetFurnacesWithIron();
        foreach (Furnace furnace in availableFurnaces)
        {
            float dist = Vector3.Distance(owner.transform.position, furnace.transform.position);
            if (dist < closest)
            {
                closest = dist;
                target = furnace.gameObject;
                owner.TargetFurnace = furnace;
            }
        }
    }

    public override void Execute(ref WorldProperty worldState)
    {
        if (owner.TargetFurnace == null || !owner.TargetFurnace.HasIron())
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
        owner.TargetFurnace = null;
    }
}
