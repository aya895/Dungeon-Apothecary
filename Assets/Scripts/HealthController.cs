using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class HealthController : MonoBehaviour
{
    private int currentHearts;
    private float iframesDuration = 1.5f;
    private int iframesFlashes = 1;
    private SpriteRenderer rendrer;

    void Start()
    {
        currentHearts = 3;
        rendrer = GetComponent<SpriteRenderer>();
    }

    public void takeDamage()
    {
        currentHearts--;
        Debug.Log("health is :" + currentHearts);
        StartCoroutine(invurnerability()); // i-frames when damages
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.name.Contains("FlameThrower") ||
            collision.gameObject.name.Contains("Arrows"))
        {
            takeDamage();         
        }
    }

    private IEnumerator invurnerability()
    {
        Physics2D.IgnoreLayerCollision(10, 11, true);
        for (int i = 0; i < iframesFlashes; i++)
        { 
            yield return new WaitForSeconds(iframesDuration /(iframesFlashes * 2));
            rendrer.color = Color.red;
            yield return new WaitForSeconds(1);
        }
        Physics2D.IgnoreLayerCollision(10, 11, false);
    }
}
