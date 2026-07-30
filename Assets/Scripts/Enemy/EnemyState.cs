using UnityEditor.AnimatedValues;
using UnityEngine;

public class EnemyState
{
    protected EnemyInteract enemy;
    protected EnemyStateMachine enemyState;

    public EnemyState(EnemyInteract enemy, EnemyStateMachine enemyState)
    {
        this.enemy = enemy;
        this.enemyState = enemyState;
    }

    public virtual void EnterState() { }
    public virtual void ExitState( ) { }
    public virtual void UpdateState() { }
}   
