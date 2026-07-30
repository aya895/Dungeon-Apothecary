using UnityEngine;

public class Doors : MonoBehaviour
{
    private Animator animator;
    private Collider2D collider;

    void Start()
    {

        animator = GetComponent<Animator>();
        collider = GetComponent<Collider2D>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            animator.SetBool("EnemyEnter", true);
            collider.enabled = false;
        }        
    }
}
