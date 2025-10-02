using UnityEngine;

namespace BehaviourTrees.Nodes
{
    public class IdleBtLeaf : BtLeaf
    {
        public override string name { get; protected set; } = "Idle";
        public override void Setup()
        {
            // Nothing
        }
        public override EBtStatus Process()
        {
            if (Vector2.Distance(MyManager.transform.position, MyManager.startPosition) > .1f)
            {
                Debug.Log("RUUUN, FOREST, RUUUN!");
                MyManager.MoveTowards(MyManager.startPosition);
                return EBtStatus.Running;
            }
            Debug.Log("ZZzz...");
            return EBtStatus.Success;
        }
    }
}