using BehaviourTrees;

public class PatrolBtLeaf : BtLeaf
{
    public override string name { get; protected set; } = "Patrol";
    
    private int _currentPatrolPointIndex = 0;
    
    public override void Setup()
    {
        // Nothing
    }

    public override EBtStatus Process()
    {
        if (MyManager.MoveTowards(MyManager.patrolPoints[_currentPatrolPointIndex].position))
        {
            _currentPatrolPointIndex++;
            _currentPatrolPointIndex %= MyManager.patrolPoints.Count;
        }
        
        return EBtStatus.Running;
    }
}
