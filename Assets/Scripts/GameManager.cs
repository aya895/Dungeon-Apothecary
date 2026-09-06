using System;
using System.IO;
using UnityEngine;
using UnityEngine.SceneManagement;

    [System.Serializable]
    public class SaveData
    {
        public int highScore;
    }

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public static event Action<int> OnScoreChanged;
    public static event Action<int> OnHighScoreChanged;
    public static int monstersHealed = 0;
    public static int highScore = 0;


    // difficulity numbers
    public static int patienceTimer = 20;
    public int spawnTime = 8;

    public int minPatienceTimer = 8;
    public int minSpawnTime = 3;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            LoadHighScore();
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        Enemy.OnMonsterHealed += IncrementHealedMonsters;
        Enemy.OnMonsterTrapDeath += DecrementScore;
        HealthController.OnPlayerDeath += GameOver;
        MenuUIHandler.OnPlayClicked += ResetProgress;
        GameOverUI.OnRetryClicked += ResetProgress;
    }

    private void OnDisable()
    {
        Enemy.OnMonsterHealed -= IncrementHealedMonsters;        
        Enemy.OnMonsterTrapDeath -= DecrementScore;
        HealthController.OnPlayerDeath -= GameOver;
        MenuUIHandler.OnPlayClicked -= ResetProgress;
        GameOverUI.OnRetryClicked -= ResetProgress;
    }

    private void ResetProgress()
    {
        monstersHealed = 0;
        patienceTimer = 20;
        spawnTime = 8;

        EnemyStateMachine.chasingEnemies = 0;
        HealthController.currentHearts = 3;

        OnScoreChanged?.Invoke(monstersHealed);
        //ScoreSaved.score = 0;
    }

    private void GameOver()
    {
        // load game over scene & pass score 
        SaveHighScore();
        SceneManager.LoadScene(2);
        //play sad music
    }

    public void IncrementHealedMonsters()
    {
        monstersHealed++;
        OnScoreChanged?.Invoke(monstersHealed);

        if (monstersHealed % 5 == 0 && spawnTime > minSpawnTime)
        {
            spawnTime--;
        }

        if (monstersHealed % 3 == 0 && patienceTimer > minPatienceTimer)
        {
            patienceTimer--;
        }
    }

    private void DecrementScore()
    {
        monstersHealed = Mathf.Max(0, monstersHealed - 1); // non-negative score
        OnScoreChanged?.Invoke(monstersHealed);
    }

    public void SaveHighScore()
    {
        // if new score is higer than previous then notify ui & save this score
        if(monstersHealed > highScore)
        {
            highScore = monstersHealed;
            SaveData data = new SaveData() { highScore = highScore };
            string json = JsonUtility.ToJson(data);
            File.WriteAllText(Application.persistentDataPath + "/saveFile.json", json);
            OnHighScoreChanged?.Invoke(highScore);
        }
    }

    public int LoadHighScore() // when opening the game again load the last higest score 
    {
        string path = Application.persistentDataPath + "/saveFile.json";
        if (File.Exists(path))
        {
            //string json = File.ReadAllText(path);
            //SaveData data = JsonUtility.FromJson<SaveData>(json);
            //highScore = data.highScore;
            try
            {
                string json = File.ReadAllText(path);
                if (!string.IsNullOrEmpty(json))
                {
                    SaveData data = JsonUtility.FromJson<SaveData>(json);
                    highScore = data.highScore;
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load save file: " + e.Message);
                highScore = 0;
            }
        }
        OnHighScoreChanged?.Invoke(highScore);
        return highScore;
    }
}
