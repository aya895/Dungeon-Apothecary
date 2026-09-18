using UnityEngine;
using Pathfinding;

public class ChasingState : EnemyState
{
    public ChasingState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }
    private AIPath aiPath;
    private AIDestinationSetter destinationSetter;
    private EnemyMovement movement;

    private float chaseRadius = 8f;
    private bool hasExitedChase = false; // chase cannot happen if in exit chase

    public override void EnterState()
    {
        enemy.animator.Play("Walk_Angry");
        hasExitedChase = false;
        EnemyStateMachine.chasingEnemies++;
        AudioManager.Instance.PlaySound(AudioManager.Instance.monsterGrowl, 0.3f);

        // free the line slot in queue
        movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.LeaveLine();
            //movement.wasChasing = true;
        }

        // Get A* Pathfinding Components
        aiPath = enemy.GetComponent<AIPath>();
        destinationSetter = enemy.GetComponent<AIDestinationSetter>();

        // Enable AIPath and assign player target
        if (aiPath != null)
        {
            aiPath.canMove = true;
            aiPath.enabled = true;
        }

        if (destinationSetter != null && PlayerPocket.instance != null)
        {
            destinationSetter.target = PlayerPocket.instance.transform;
        }
    }

    public override void ExitState()
    {
        if(EnemyStateMachine.chasingEnemies > 0)
        {
            EnemyStateMachine.chasingEnemies--;
        }

        if (aiPath != null)
        {
            aiPath.canMove = false;
            aiPath.enabled = false;
        }

        var rb = enemy.GetComponent<Rigidbody2D>(); // stop any velocity
        if (rb != null) rb.linearVelocity = Vector2.zero;
    }

    public override void UpdateState()
    {
        var playerPocket = PlayerPocket.instance;
        if (playerPocket == null) return;

        Transform player = playerPocket.transform;
        float distanceToPlayer = Vector2.Distance(enemy.transform.position, player.position);

        // If player leaves chase radius return to Angry state
        if (distanceToPlayer > chaseRadius)
        {
            if (!hasExitedChase)
            {
                hasExitedChase = true;
                movement.wasChasing = true;
                enemyState.ChangeState(enemy.angryState);
            }
        }
    }
}