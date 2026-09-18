using UnityEngine;

public class AngryState : EnemyState
{
    public AngryState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    private float detectionRadius = 6f; // radius to detect player

    public override void EnterState()
    {
        enemy.animator.Play("Idle_Angry");
    }

    public override void UpdateState()
    {
        Transform player = PlayerPocket.instance?.transform;
        if (player != null)
        {
            float distance = Vector2.Distance(enemy.transform.position, player.position);

            // even if player is in range theres a max of 2 chasing enemies
            if (distance <= detectionRadius && EnemyStateMachine.chasingEnemies < 2)
            {
                enemyState.ChangeState(enemy.chaseState);
            }
        }
    }
}
