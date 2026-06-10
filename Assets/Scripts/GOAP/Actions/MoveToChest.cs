using UnityEngine;

[System.Serializable]
public class MoveToChest : MoveTo
{
    protected override void PickTarget()
    {
        float closest = Mathf.Infinity;
        foreach (Chest chest in World.Instance.Chests)
        {
            float dist = Vector3.Distance(owner.transform.position, chest.transform.position);
            if (dist < closest)
            {
                closest = dist;
                target = chest.gameObject;
                owner.TargetChest = chest;
            }
        }
    }

    public override void Fail()
    {
        base.Fail();
        owner.TargetChest = null;
    }
}
