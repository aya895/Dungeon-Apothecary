using System.Collections;
using UnityEngine;

public class Traps : MonoBehaviour
{
    private Animator animator;
    private float fireTime = 3f;

    private void Start()
    {
        animator = GetComponent<Animator>();
        ThrowFlame();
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
}
