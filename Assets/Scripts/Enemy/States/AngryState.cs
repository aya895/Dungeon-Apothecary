using UnityEngine;

public class AngryState : EnemyState
{
    private float detectionRadius = 6f; // radius to detect player

    public AngryState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void EnterState()
    {
        enemy.animator.Play("Idle_Angry");

        //// free front of line spot to next enmy
        var movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null && SpawnManager.Instance != null)
        {
            SpawnManager.Instance.HandleEnemyLine(movement, movement.isRightSide);
        }
    }

    public override void ExitState()
    {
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
