using Pathfinding;
using System.IO;
using UnityEngine;

public class ExitingState : EnemyState
{
    private Vector2 exitPosition; // position of the exit (find wit tage isnt the best solution btw)
    private AIPath aiPath;
    private AIDestinationSetter destinationSetter;

    private float exitTime = 15f;
    private float timer;

    public ExitingState(Enemy enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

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
            // stop it from re-overriding aiPath.destination every frame
            destinationSetter.enabled = false;
        }

        if (aiPath != null && exitPosition != null)
        {
            aiPath.destination = exitPosition;
            aiPath.canMove = true;
            aiPath.enabled = true;
        }

        if(enemy != null)
        {
            enemy.interactText.SetActive(false); // hide it if it was active
        }
    }

    public override void ExitState()
    {
    }

    public override void UpdateState()
    {
        timer -= Time.deltaTime;
        if (timer <= 0f)
        {
            Object.Destroy(enemy.gameObject);
        }

    }

}
