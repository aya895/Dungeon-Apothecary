using UnityEngine;

public class EnemyStateMachine
{
    public static EnemyStateMachine Instance { get; private set; }
    public EnemyState currentState;
    public static int chasingEnemies;

    public void Initialize(EnemyState startingState)
    {
        currentState = startingState;
        currentState.EnterState();

    }
    public void ChangeState(EnemyState state)
    {
        if (currentState != state)
        {
            currentState.ExitState();
            currentState = state;
            currentState.EnterState();
        }
    }
}
