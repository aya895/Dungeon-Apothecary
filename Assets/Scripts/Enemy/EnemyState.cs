using UnityEngine;

public class EnemyState
{
    protected Enemy enemy;
    protected EnemyStateMachine enemyState;

    public EnemyState(Enemy enemy, EnemyStateMachine enemyState)
    {
        this.enemy = enemy;
        this.enemyState = enemyState;
    }

    public virtual void EnterState() { }
    public virtual void ExitState( ) { }
    public virtual void UpdateState() { }
}   
