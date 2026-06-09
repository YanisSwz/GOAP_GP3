using UnityEngine;

[CreateAssetMenu(fileName = "MineOreGoal", menuName = "Scriptable Objects/MineOreGoal")]
public class MineOreGoal : ScriptableGoal
{
    public MineOre goal;

    public override Goal GetGoal()
    {
        return goal;
    }
}
