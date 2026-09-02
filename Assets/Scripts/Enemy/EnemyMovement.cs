using Pathfinding;
using System;
using UnityEngine;
using UnityEngine.UI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private float stopPoint = 5f;
    [SerializeField] private float arrivalEpsilon = 0.1f;

    public static event Action OnTimerStarted;
    public static event Action <EnemyMovement> OnMonsterArrived;

    private Rigidbody2D rb;
    private Animator animator;
    private Enemy interact;
    private SpriteRenderer renderer;
    private AIPath aiPath;

    private Vector2 stopDirection;
    public bool hasReachedStopPoint = false;
    public bool isRightSide;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        interact = GetComponent<Enemy>();
        renderer = GetComponent<SpriteRenderer>();
        aiPath = GetComponent<AIPath>();

        if (transform.position.x >= 0)
        {
            stopDirection = new Vector2(stopPoint, transform.position.y);
        }
        else
        {
            stopDirection = new Vector2(-stopPoint, transform.position.y);

        }   
    }

    void Update()
    {
        if (!hasReachedStopPoint)
        {
            transform.position = Vector2.MoveTowards(transform.position, stopDirection, speed * Time.deltaTime);
            Flip();

            if (Vector2.Distance(transform.position, stopDirection) <= arrivalEpsilon)
            {
                EnemyWaiting();
            }
        }
        else
        {
            // force start waiting state
            if (SpawnManager.Instance != null && SpawnManager.Instance.IsFrontOfLine(this, isRightSide))
            {
                if (interact != null && interact.stateMachine != null && interact.stateMachine.currentState == null)
                {
                    EnemyWaiting();
                }
            }
        }

        if (aiPath!= null && aiPath.enabled && aiPath.canMove) {
            FlipAIPath();
        }
    }

    private void Flip()
    {
        float xDiff = stopDirection.x - transform.position.x;
        FlipSprite(xDiff);
    }

    private void FlipAIPath()
    {
        float xVelocity = aiPath.desiredVelocity.x;

        if (Mathf.Abs(xVelocity) > 0.01f)
        {
            FlipSprite(xVelocity);
        }
    }

    private void FlipSprite(float direction)
    {
        if(renderer != null)
        {
            if (direction < 0)
            {
                renderer.flipX = true;
            }
            else if (direction > 0)
            {
                renderer.flipX = false;
            }
        }
    }

    public void StopChasing()
    {
        var aiPath = GetComponent<Pathfinding.AIPath>();
        if (aiPath != null)
        {
            aiPath.canMove = false;
        }
    }

    private void EnemyWaiting()
    {
        hasReachedStopPoint = true;
        bool isFront = SpawnManager.Instance != null && SpawnManager.Instance.IsFrontOfLine(this, isRightSide);

        if (!isFront)
        {
            if (animator != null) 
            {
                animator.Play("Idle");
            }
            return;
        }

        // only start state machine if monster at front of line 
        if (interact != null && interact.stateMachine != null)
        {
            if (interact.stateMachine.currentState == null)
            {
                interact.stateMachine.Initialize(interact.waitState);
                OnMonsterArrived?.Invoke(this);
                OnTimerStarted?.Invoke();
            }
        }
    }

    public void ResumeMovement()
    {
        hasReachedStopPoint = false;        
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasReachedStopPoint && collision.gameObject.CompareTag("Enemy"))
        {
            EnemyWaiting();
        }
    }

    private void OnDestroy()
    {
        if (SpawnManager.Instance != null)
        {
            SpawnManager.Instance.HandleEnemyLine(this, isRightSide);
        }
    }
}