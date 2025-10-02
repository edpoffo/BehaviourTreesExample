namespace BehaviourTrees.Nodes
{
    public class FightFlightBtSelector : BtSelector
    {
        public override string name { get; protected set; }
        public override void Setup()
        {
            AddChild(new BattleFleeBtSequence());
            AddChild(new FightBtSequence());
        }
    }
}