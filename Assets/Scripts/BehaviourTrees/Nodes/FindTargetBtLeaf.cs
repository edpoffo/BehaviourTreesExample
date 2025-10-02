using System.Collections;
using System.Collections.Generic;
using BehaviourTrees;
using UnityEngine;

public class FindTargetBtLeaf : BtLeaf
{
    public override string name { get; protected set; } = "FindTarget";
    public override void Setup()
    {
        // Nothing
    }

    public override EBtStatus Process()
    {
        return MyManager.FindEnemiesNearMe() ? EBtStatus.Success : EBtStatus.Failure;
    }
}
