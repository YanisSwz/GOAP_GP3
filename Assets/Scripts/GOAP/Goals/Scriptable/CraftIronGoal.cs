using UnityEngine;

[CreateAssetMenu(fileName = "CraftIronGoal", menuName = "Scriptable Objects/CraftIronGoal")]
public class CraftIronGoal : ScriptableGoal
{
    public CraftIron goal;

    public override Goal GetGoal()
    {
        return goal;
    }
}
