using Pathfinding;
using UnityEngine;

public class CalmingState : EnemyState
{
    public CalmingState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    private AIPath aiPath;
    private EnemyMovement movement;

    private float calmDuration = 1.5f;
    private bool hasExited = false;

    public override void EnterState()
    {
        enemy.healParticle.Play();
        enemy.scoreIncrease.Play();

        AudioManager.Instance.PlaySound(AudioManager.Instance.monsterHeal);
        enemy.animator.Play("Healed");
        enemy.floatingCure.gameObject.SetActive(false);
        calmDuration = 1.5f;
        hasExited = false;

        // disable A* movement
        aiPath = enemy.GetComponent<AIPath>();
        if (aiPath != null) aiPath.canMove = false;

        // disable collider
        var collider = enemy.GetComponent<CircleCollider2D>();
        if (collider != null) collider.enabled = false;

        // free slot in line
        movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.LeaveLine();
        }

        // unpushable enemy
        if (enemy.rb != null && movement.wasChasing == true)
        {
            enemy.rb.linearVelocity = Vector2.zero;
            enemy.rb.bodyType = RigidbodyType2D.Kinematic;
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
                enemy.rb.bodyType = RigidbodyType2D.Dynamic;
                enemyState.ChangeState(enemy.exitState);
            }
        }
    }
}