using Pathfinding;
using UnityEngine;

public class ExitingState : EnemyState
{
    public ExitingState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    private AIPath aiPath;
    private AIDestinationSetter destinationSetter;

    private Vector2 exitPosition; // position of the exit (find wit tag wasnt the best solution btw)
    private float exitTime = 15f;
    private float timer;

    public override void EnterState()
    {
        destinationSetter = enemy.GetComponent<AIDestinationSetter>();
        aiPath = enemy.GetComponent<AIPath>();
        enemy.gameObject.GetComponent<CircleCollider2D>().enabled = false; // no more interactions with enemy
        enemy.animator.Play("Walk");
        exitPosition = new Vector2(0f, 5f);
        timer = exitTime;

        // Stop any chase movement
        var movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.StopChasing();
        }

        // setting AI target to door
        GameObject doorObj = GameObject.FindWithTag("Exit_Door");  
        exitPosition = new Vector2(0f, 5f);

        if (destinationSetter != null)
        {
            destinationSetter.enabled = false;
        }

        if (aiPath != null && exitPosition != null)
        {
            aiPath.destination = exitPosition;
            aiPath.canMove = true;
            aiPath.enabled = true;
        }
    }

    public override void UpdateState()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            enemy.smokeParticle.transform.SetParent(null);
            enemy.smokeParticle.Play();
            Object.Destroy(enemy.gameObject);
        }

    }

}
