using UnityEngine;

[System.Serializable]
public class MoveToOre : MoveTo
{
    protected override void PickTarget()
    {
        float closest = Mathf.Infinity;
        foreach (OreChunk chunk in World.Instance.OreChunks)
        {
            float dist = Vector3.Distance(owner.transform.position, chunk.transform.position);
            if (dist < closest)
            {
                closest = dist;
                target = chunk.gameObject;
                owner.TargetChunk = chunk;
            }
        }
    }

    public override void Fail()
    {
        base.Fail();
        owner.TargetChunk = null;
    }
}
