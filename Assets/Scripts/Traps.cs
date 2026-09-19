using System.Collections;
using UnityEngine;


public class Traps : MonoBehaviour
{
    private enum trapType
    {
        Flame,
        Arrow
    }

    [SerializeField] private float fireTime = 4f;
    [SerializeField] private float arrowTime = 5f;

    [SerializeField] private ParticleSystem alertParticle;
    [SerializeField] private trapType trapsType;
    private Animator animator;

    private void Start()
    {
        animator = GetComponent<Animator>();

        if (trapsType == trapType.Flame)
        {
            StartCoroutine(ThrowTrap(fireTime));
        }
        if (trapsType == trapType.Arrow)
        {
            StartCoroutine(ThrowTrap(arrowTime));
        }
    }

    private void ThrowFlame()
    {
        animator.SetTrigger("FireFlame");
        StartCoroutine(ThrowTrap(fireTime));
    }

    private void ThrowArrow()
    {
        animator.SetTrigger("FireArrow");
        StartCoroutine(ThrowTrap(arrowTime));
    }

    private IEnumerator ThrowTrap(float time)
    {
        yield return new WaitForSeconds(time);
        if (alertParticle != null)
        {
            Instantiate(alertParticle, transform.position, Quaternion.identity);
        }

        yield return new WaitForSeconds(2f); // wait till alert animation play
        if(trapsType == trapType.Flame)
        {
            ThrowFlame();
        }
        else
        {
            ThrowArrow();
        }
    }
}
