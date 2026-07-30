using System.Collections;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance {  get; private set; }
    public float spawnPosx = 10f;
    public float spawnPosy = -0.2f;

    public GameObject[] enemies;
    private float spawnTime = 20f;

    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        spawnEnemy();
    }


    private void spawnEnemy()
    {
        int randIdx = Random.Range(0, enemies.Length);
        Instantiate(enemies[randIdx], new Vector3(spawnPosx, spawnPosy, 0), transform.rotation);
        randIdx = Random.Range(0, enemies.Length);
        Instantiate(enemies[randIdx], new Vector3(-spawnPosx, spawnPosy, 0), transform.rotation);
        StartCoroutine(SpawnTimer(spawnTime));
    }

    private IEnumerator SpawnTimer(float spawnTime)
    {
        int randIdx = Random.Range(0, enemies.Length);
        yield return new WaitForSeconds(spawnTime);
        spawnEnemy();
    }
}
