using UnityEngine;

public class Doors : MonoBehaviour
{
    private Animator animator;

    void Start()
    {
        animator = GetComponent<Animator>();
    }


    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            animator.SetBool("EnemyEnter", true);
            collision.collider.enabled = false;
        }        
    }
}
