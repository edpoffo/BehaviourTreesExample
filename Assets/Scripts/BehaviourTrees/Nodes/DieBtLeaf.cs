using UnityEngine;

namespace BehaviourTrees.Nodes
{
    public class DieBtLeaf : BtLeaf
    {
        public override string name { get; protected set; } = "Die";
        public override void Setup()
        {
            // Nothing
        }

        public override EBtStatus Process()
        {
            if (MyManager.currentHp > 0)
            {
                return EBtStatus.Failure;
            }
            
            Debug.Log("Oh... I died....");
            Object.Destroy(MyManager.gameObject);
            return EBtStatus.Success;
        }
    }   
}
