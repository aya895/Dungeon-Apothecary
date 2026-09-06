using UnityEngine;

public class CalmingState : EnemyState
{
    private float calmDuration = 1.5f;
    private bool hasExited = false;

    public CalmingState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void EnterState()
    {
        enemy.animator.Play("Healed");
        enemy.floatingCure.gameObject.SetActive(false);
        calmDuration = 1.5f;
        hasExited = false;

        // disable A* movement
        var aiPath = enemy.GetComponent<Pathfinding.AIPath>();
        if (aiPath != null) aiPath.canMove = false;

        // disable collider
        var collider = enemy.GetComponent<CircleCollider2D>();
        if (collider != null) collider.enabled = false;

        var movement = enemy.GetComponent<EnemyMovement>();
        //if (movement != null) 
        //{
        //    movement.StopChasing();            
        //}
        //if (movement != null && SpawnManager.Instance != null)
        //{
        //    SpawnManager.Instance.HandleEnemyLine(movement, movement.isRightSide);
        //}
        if (movement != null)
        {
            movement.LeaveLine();
        }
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