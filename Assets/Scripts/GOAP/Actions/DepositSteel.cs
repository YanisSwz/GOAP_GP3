[System.Serializable]
public class DepositSteel : Action
{
    public override void Execute(ref WorldState worldState)
    {
        owner.TargetChest.DepositIron();
        isComplete = true;
        ApplyEffects(ref worldState);
    }
}
