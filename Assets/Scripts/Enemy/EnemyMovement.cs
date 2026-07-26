using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private float speed = 2f;
    private float stopPoint = 5;
    private Vector2 direction;
    //private Rigidbody2D rb;

    private void Start()
    {
        //rb = GetComponent<Rigidbody2D>();

        if (transform.position.x >= 0)
        {
            direction = new Vector2(stopPoint, transform.position.y);
        }
        else
        {
            direction = new Vector2(-stopPoint, transform.position.y);
        }

    }
    void Update()
    {
        //Vector2 target = rb.position + direction * speed * Time.fixedDeltaTime;
        //rb.MovePosition(target);

        //Vector2 target = transform.position + direction * speed * Time.fixedDeltaTime;
        transform.position = Vector2.MoveTowards(transform.position, direction, speed * Time.deltaTime);
    }
}
