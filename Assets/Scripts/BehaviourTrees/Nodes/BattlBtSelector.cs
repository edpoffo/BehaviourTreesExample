namespace BehaviourTrees.Nodes
{
    public class BattleBtSequence : BtSequence
    {
        public override string name { get; protected set; } = "Battle Selector";
        public override void Setup()
        {
            AddChild(new FindTargetBtLeaf());
            AddChild(new FightFlightBtSelector());
        }
    }
}