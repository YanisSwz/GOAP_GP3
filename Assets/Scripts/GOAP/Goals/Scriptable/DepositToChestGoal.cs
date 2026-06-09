using UnityEngine;

[CreateAssetMenu(fileName = "DepositToChestGoal", menuName = "Scriptable Objects/DepositToChestGoal")]
public class DepositToChestGoal : ScriptableGoal
{
    public DepositToChest goal;

    public override Goal GetGoal()
    {
        return goal;
    }
}
