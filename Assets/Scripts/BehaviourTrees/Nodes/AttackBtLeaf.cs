using UnityEngine;

namespace BehaviourTrees.Nodes
{
    public class AttackBtLeaf : BtLeaf
    {
        public override string name { get; protected set; }
        public override void Setup()
        {
            // Nothing
        }

        public override EBtStatus Process()
        {
            Debug.Log("Bati!");
            return EBtStatus.Success;
        }
    }
}