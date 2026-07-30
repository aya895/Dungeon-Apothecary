using UnityEngine;

public class ExitingState : EnemyState
{
    private float speed = 1f;
    private Vector2 exitDirection; // direction to move towards exit
    private float exitThreshold = 0.5f;
    private bool hasStartedExit = false;

    public ExitingState(EnemyInteract enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void EnterState()
    {
        enemy.animator.Play("Walk");
        exitDirection = new Vector2(0f, 5f);
        hasStartedExit = true;

        // Stop any chase movement
        var movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.StopChasing();
        }
    }

    public override void ExitState()
    {
    }

    public override void UpdateState()
    {
        if (hasStartedExit)
        {
            enemy.transform.position = Vector2.MoveTowards(enemy.transform.position, exitDirection, speed * Time.deltaTime);

            // theres a point where the object is destroyed before any further movement
            if (Vector2.Distance(enemy.transform.position, exitDirection) <= exitThreshold)
            {
                //Destroy(enemy.gameObject);
                Object.Destroy(enemy.gameObject);
            }

        }
    }
}
