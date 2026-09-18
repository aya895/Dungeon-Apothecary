using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public Rigidbody2D rb;
    public Animator animator;

    private Vector2 direction;
    private float speed = 5f;
    private bool flipped = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();        
    }

    private void OnMove(InputValue value)
    {
        direction = value.Get<Vector2>(); 
    }
 

    private void FixedUpdate()
    {
        if(direction != Vector2.zero)
        {
            animator.SetBool("isMoving", true);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.PlayFootsteps();
            }
        }
        else
        {
            animator.SetBool("isMoving", false);
            if (AudioManager.Instance != null)
            {
                AudioManager.Instance.StopFootsteps();
            }
        }

        rb.linearVelocity = direction * speed;

        if(direction.x < 0 && !flipped)
        {
            Flip();
        }
        else if (direction.x > 0 && flipped)
        {
            Flip();
        }
    }


    // stop movement when walls, chests hit
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Walls") || collision.gameObject.CompareTag("Chests"))
        {            
            direction = Vector2.zero;
        }        
    }    

    private void Flip()
    {
        if (flipped)
        {
            flipped = false;
        }
        else
        {
            flipped = true;
        }

        Vector2 localScale = transform.localScale;
        localScale.x *= -1;
        transform.localScale = localScale;
    }
}
