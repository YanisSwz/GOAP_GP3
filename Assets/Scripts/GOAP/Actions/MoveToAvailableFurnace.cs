using UnityEngine;
using System.Collections.Generic;

[System.Serializable]
public class MoveToAvailableFurnace : MoveTo
{
    protected override void PickTarget()
    {
        float closest = Mathf.Infinity;
        List<Furnace> availableFurnaces = World.Instance.GetAvailableFurnaces(owner.OreCount);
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

    public override void Fail()
    {
        base.Fail();
        owner.TargetFurnace = null;
    }
}
