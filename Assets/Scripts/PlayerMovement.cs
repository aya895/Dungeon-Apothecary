using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    // from what i understand, the movement vector stores the input values, rb is the forward direction in the movement's diretion
    private Rigidbody2D rb;
    private Vector2 direction;
    private float speed = 5f;


    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    private void OnMove(InputValue value)
    {
        direction = value.Get<Vector2>();  // get input as a vector2
    }

    // better cuz its called at fixed time intervals rather than every frame
    private void FixedUpdate()
    {
        rb.linearVelocity = direction * speed;
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Walls"))
        {
            // disable input when walls are hit
            direction = Vector2.zero;
        }
    }
}
