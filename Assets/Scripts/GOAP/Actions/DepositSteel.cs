[System.Serializable]
public class DepositSteel : Action
{
    public override void Execute(ref WorldProperty worldState)
    {
        owner.TargetChest.DepositIron();
        isComplete = true;
        ApplyEffects(ref worldState);
    }
}
