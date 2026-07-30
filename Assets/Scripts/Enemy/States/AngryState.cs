using UnityEngine;

public class AngryState : EnemyState
{
    private float detectionRadius = 5f; // radius to detect player
    //private bool inChaseState = false; // just making sure the state happens only once


    public AngryState(EnemyInteract enemy, EnemyStateMachine stateMachine) : base(enemy, stateMachine) { }

    public override void EnterState()
    {
        enemy.animator.Play("Idle_Angry");
        //inChaseState = false;
    }

    public override void ExitState()
    {
    }

    public override void UpdateState()
    {
        //if (!inChaseState)
        //{
            Transform player = PlayerPocket.instance?.transform;
            if (player != null)
            {
                // calculate the distance to player
                float distance = Vector2.Distance(enemy.transform.position, player.position);

                // even if player is in range thers a max of 2 chasing enemies
                if (distance <= detectionRadius && EnemyStateMachine.chasingEnemies < 2) 
                {
                    //inChaseState = true;
                    enemyState.ChangeState(enemy.chaseState);
                    //EnemyStateMachine.chasingEnemies++;
                }
            }

        //}

    }
}
