using UnityEngine;

[CreateAssetMenu(fileName = "CollectOreAction", menuName = "Scriptable Objects/CollectOreAction")]
public class CollectOreAction : ScriptableAction
{
    public CollectOre action;

    public override Action GetAction() {  return action; }
}
