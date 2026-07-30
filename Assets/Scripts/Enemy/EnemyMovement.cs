using UnityEngine;
using UnityEngine.UI;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float speed = 1f;
    [SerializeField] private float stopPoint = 5f;
    [SerializeField] private float arrivalEpsilon = 0.1f;

    private Rigidbody2D rb;
    private Animator animator;
    private EnemyInteract interact;

    private Vector2 stopDirection;
    public bool hasReachedStopPoint = false;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();
        interact = GetComponent<EnemyInteract>();

        if(transform.position.x >= 0)
        {
            stopDirection = new Vector2(stopPoint, transform.position.y);
        }
        else
        {
            stopDirection = new Vector2(-stopPoint, transform.position.y);

        }
        animator.Play("Walk"); // walk animation ay first before any state entering
   
    }

    void Update()
    {
        if (!hasReachedStopPoint)
        {
            transform.position = Vector2.MoveTowards(transform.position, stopDirection, speed * Time.deltaTime);

            if (Vector2.Distance(transform.position, stopDirection) <= arrivalEpsilon)
            {
                hasReachedStopPoint = true;
                EnemyWaiting();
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
        if (interact != null && interact.stateMachine != null && interact.stateMachine.currentState != interact.waitState)
        {
            interact.stateMachine.ChangeState(interact.waitState);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!hasReachedStopPoint && collision.gameObject.CompareTag("Enemy"))
        {
            hasReachedStopPoint = true;
            EnemyWaiting();
        }
    }
}