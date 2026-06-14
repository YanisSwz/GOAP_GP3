using UnityEngine;

[CreateAssetMenu(fileName = "IdleGoal", menuName = "Scriptable Objects/IdleGoal")]
public class IdleGoal : ScriptableGoal
{
    public Idle goal;

    public override Goal GetGoal()
    {
        return goal;
    }
}
