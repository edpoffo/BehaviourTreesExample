using UnityEngine;

namespace BehaviourTrees.Nodes
{
    public class IsLowHealthBtLeaf : BtLeaf
    {
        public override string name { get; protected set; }
        public override void Setup()
        {
            // Nothing
        }

        public override EBtStatus Process()
        {
            return MyManager.currentHp < MyManager.maxHp * MyManager.lowLifePercentage
                ? EBtStatus.Success 
                : EBtStatus.Failure;
        }
    }
}