using UnityEngine;

namespace BehaviourTrees.Nodes
{
    public class RunFromTargetBtLeaf : BtLeaf
    {
        public override string name { get; protected set; }
        public override void Setup()
        {
            // Nothing
        }

        public override EBtStatus Process()
        {
            MyManager.FleeFrom(MyManager.target.position);
            return EBtStatus.Running;
        }
    }
}