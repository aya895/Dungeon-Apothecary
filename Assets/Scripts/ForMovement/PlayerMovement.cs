using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // from what i understand, the direction vector stores the input, rb is the forward direction in the movement's diretion
    private Rigidbody2D rb;
    private Vector2 direction;
    private float speed = 5f;
    private bool flipped = false;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnMove(InputValue value)
    {
        direction = value.Get<Vector2>(); 
    }
 

    // better cuz its called at fixed time intervals rather than every frame
    private void FixedUpdate()
    {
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


    // stop movement when walls, chests or other hit
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Walls") || collision.gameObject.CompareTag("Chests"))
        {            
            direction = Vector2.zero;
        }        
    }    

    // handles player flipping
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
