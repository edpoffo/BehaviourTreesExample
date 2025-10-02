using UnityEngine;

namespace BehaviourTrees.Nodes.RootNodes
{
    public class GuardRootNode : BtSelector
    {
        public override string name { get; protected set; } = "Guard Root node";
        public override void Setup()
        {
            AddChild(new DieBtLeaf());
            AddChild(new BattleBtSequence());
            AddChild(new PatrolBtLeaf());
        }
    }
}