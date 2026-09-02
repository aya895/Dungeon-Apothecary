
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static int monstersHealed = 0;

    // difficulity numbers
    public static int patienceTimer = 20;
    public int spawnTime = 8;

    public int minPatienceTimer = 8;
    public int minSpawnTime = 4;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        Enemy.OnMonsterHealed += IncrementHealedMonsters;
        HealthController.OnPlayerDeath += GameOver;
        MenuUIHandler.OnPlayClicked += ResetProgress;
    }

    private void OnDisable()
    {
        Enemy.OnMonsterHealed -= IncrementHealedMonsters;        
        HealthController.OnPlayerDeath -= GameOver;
        MenuUIHandler.OnPlayClicked -= ResetProgress;
    }

    private void ResetProgress()
    {
        monstersHealed = 0;
        patienceTimer = 20;
        spawnTime = 8;

        EnemyStateMachine.chasingEnemies = 0;
        HealthController.currentHearts = 3;
    }

    private void GameOver()
    {
        // load game over scene & pass higest score 
    }

    public void IncrementHealedMonsters()
    {
        monstersHealed++;

        if (monstersHealed % 5 == 0 && spawnTime > minSpawnTime)
        {
            spawnTime--;
        }

        if (monstersHealed % 3 == 0 && patienceTimer > minPatienceTimer)
        {
            patienceTimer--;
        }
    }
}
