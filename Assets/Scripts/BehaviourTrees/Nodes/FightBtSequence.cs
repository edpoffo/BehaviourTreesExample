using UnityEngine;

namespace BehaviourTrees.Nodes
{
    public class FightBtSequence : BtSequence
    {
        public override string name { get; protected set; } = "Fight sequence";
        public override void Setup()
        {
            AddChild(new ChaseBtLeaf());
            AddChild(new AttackBtLeaf());
        }
    }
}