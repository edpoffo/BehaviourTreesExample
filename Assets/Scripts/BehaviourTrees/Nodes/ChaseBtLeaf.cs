using BehaviourTrees;
using UnityEngine;

public class ChaseBtLeaf : BtLeaf
{
    public override string name { get; protected set; } = "Chase";
    public override void Setup()
    {
        // Nothing
    }

    public override EBtStatus Process()
    {
        if (!MyManager.enemiesNearMe.Contains(MyManager.target)){
            return EBtStatus.Failure;  // Lost the target.
        }

        if (MyManager.IsTargetInRangeOfAttack())
        {
            return EBtStatus.Success;
        }

        MyManager.MoveTowards(MyManager.target.position);
        return EBtStatus.Running;
    }
}
