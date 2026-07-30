using UnityEngine;

public class CalmingState : EnemyState
{
    private float calmDuration = 1.5f;
    private bool hasExited = false;

    public CalmingState(EnemyInteract enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void EnterState()
    {
        enemy.animator.Play("Healed");
        calmDuration = 1.5f;
        hasExited = false;

        // disable A* movement
        var aiPath = enemy.GetComponent<Pathfinding.AIPath>();
        if (aiPath != null) aiPath.canMove = false;

        var movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null) movement.StopChasing();
    }

    public override void UpdateState()
    {
        if (!hasExited)
        {
            calmDuration -= Time.deltaTime;

            if (calmDuration <= 0f)
            {
                hasExited = true;
                enemyState.ChangeState(enemy.exitState);
            }
        }
    }
}