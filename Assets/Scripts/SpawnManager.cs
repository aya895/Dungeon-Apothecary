using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnManager : MonoBehaviour
{
    public static SpawnManager Instance { get; private set; }
    public float spawnPosx = 20f;
    public float spawnPosy = -0.2f;

    public GameObject[] enemies;

    // using this to adjust their lines :)
    private int maxLineSize = 5;
    private List<EnemyMovement> rightLine = new List<EnemyMovement>();
    private List<EnemyMovement> leftLine = new List<EnemyMovement>();

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
    }

    private void Start()
    {
        SpawnEnemy();
    }


    private void SpawnEnemy()
    {
        if (rightLine.Count < maxLineSize)
        {
            SpawnOneline(spawnPosx, true);
        }
        if (leftLine.Count < maxLineSize)
        {
            SpawnOneline(-spawnPosx, false);
        }

        if (GameManager.Instance != null)
        {
            StartCoroutine(SpawnTimer(GameManager.Instance.spawnTime));
        }
    }

    private void SpawnOneline(float xPos, bool isRightSide)
    {
        int randIdx = Random.Range(0, enemies.Length);
        GameObject enemy = Instantiate(enemies[randIdx], new Vector2(xPos, spawnPosy), transform.rotation);

        var movement = enemy.GetComponent<EnemyMovement>();
        if (movement != null)
        {
            movement.isRightSide = isRightSide;

            if (isRightSide)
            {
                rightLine.Add(movement);

            }
            else
            {
                leftLine.Add(movement);
            }
        }
    }

    public void HandleEnemyLine(EnemyMovement enemy, bool isRightSide)
    {
        var line = isRightSide ? rightLine : leftLine;
        line.Remove(enemy);

        if (line.Count > 0)
        {
            line[0].ResumeMovement();
        }

    }

    private IEnumerator SpawnTimer(float spawnTime)
    {
        yield return new WaitForSeconds(spawnTime);
        SpawnEnemy();
    }

    public bool IsFrontOfLine(EnemyMovement enemy, bool isRightSide)
    {
        var line = isRightSide ? rightLine : leftLine;
        return line.Count > 0 && line[0] == enemy;
    }
}
