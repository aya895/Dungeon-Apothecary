using UnityEngine;

public class WaitingState : EnemyState
{
    private float patienceTimer;
    private float maxPatience = 20f;
    private bool hasTransitioned = false;

    public WaitingState(EnemyInteract enemy, EnemyStateMachine stateMachine): base(enemy, stateMachine) { }

    public override void EnterState()
    {
        patienceTimer = maxPatience;
        hasTransitioned = false;
        enemy.animator.Play("Idle");
    }

    public override void ExitState()
    {
    }

    public override void UpdateState()
    {
        if (!hasTransitioned)
        {
            patienceTimer -= Time.deltaTime;

            if (patienceTimer <= 0)
            {
                hasTransitioned = true;
                enemyState.ChangeState(enemy.angryState);
            }
        }
    }
}
