using System.Collections;
using UnityEngine;

public class Traps : MonoBehaviour
{
    [SerializeField] private float fireTime = 3f;
    [SerializeField] private float arrowTime = 4f;
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();
        if (gameObject.name.Contains("Flame"))
        {
            StartCoroutine(FlameTimer(fireTime));
        }
        if (gameObject.name.Contains("Arrow"))
        {
            StartCoroutine(ArrowTimer(arrowTime));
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
