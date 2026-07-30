using System.Collections;
using UnityEngine;

public class Traps : MonoBehaviour
{
    private Animator animator;
    private float fireTime = 3f;
    private float arrowTime = 4f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        if (gameObject.name.Contains("Flame"))
        {
            ThrowFlame();
        }
        if (gameObject.name.Contains("Arrow"))
        {
            ThrowArrow();
        }
    }

    private void ThrowFlame()
    {
        animator.SetTrigger("Fire");
        StartCoroutine(FlameTimer(fireTime));
    }

    private IEnumerator FlameTimer(float time)
    {
        yield return new WaitForSeconds(time);
        ThrowFlame();
    }

    private void ThrowArrow()
    {
        animator.SetTrigger("Fire");
        StartCoroutine(ArrowTimer(arrowTime));
    }

    private IEnumerator ArrowTimer(float time)
    {
        yield return new WaitForSeconds(time);
        ThrowArrow();
    }
}
