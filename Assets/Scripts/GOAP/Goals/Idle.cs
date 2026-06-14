using System.Collections.Generic;
using UnityEngine;


[System.Serializable]
public class Idle : Goal
{
    public Idle(Idle other) : base(other) { }

    public override void Evaluate(WorldProperty worldState)
    {
        weight = (int)priority;
    }
}
