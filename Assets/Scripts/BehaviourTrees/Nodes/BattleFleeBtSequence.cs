using UnityEngine;

namespace BehaviourTrees.Nodes
{
    public class BattleFleeBtSequence : BtSequence
    {
        public override string name { get; protected set; } = "Battle flee sequence";
        public override void Setup()
        {
            AddChild(new IsLowHealthBtLeaf());
            AddChild(new RunFromTargetBtLeaf());
        }
    }
}