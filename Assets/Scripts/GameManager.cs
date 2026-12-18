using TMPro;
using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    [SerializeField] private Player playerHealth;
    [SerializeField] private GameObject gameOverPanel;

    private int score = 0;
    private bool gameStart = false;
    private bool gameStop = false;
    public Transform[] SpawnPointsFormationA;
    public Transform[] SpawnPointsFormationB;
    public AlienSpawn alienSpawner;
    public AlienFactory factory;
    private int alienCount;
    private bool isDirty = false;
    public TextMeshProUGUI scoreText;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
    }

    private void Start()
    {
        alienCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
        SpawnEnemy();
    }

    public void respawnEnemy()
    {
        
        SpawnEnemy();
    }

  public void SpawnEnemy()
    {
        if (alienCount <= 0)
        {
            int num = Random.Range(0, 2);
            if (num == 0)
            {
                for (int i = 0; i < SpawnPointsFormationA.Length; i++)
                {
                    if (i % 3 == 0)
                        factory.SpawnAlien(AlienFactory.AlienType.Elite, SpawnPointsFormationA[i]);
                    else
                        factory.SpawnAlien(AlienFactory.AlienType.Normal, SpawnPointsFormationA[i]);
                }
            }

            else
            {
                for (int i = 0; i < SpawnPointsFormationB.Length; i++)
                {
                    if (i % 3 == 0)
                        factory.SpawnAlien(AlienFactory.AlienType.Elite, SpawnPointsFormationB[i]);
                    else
                        factory.SpawnAlien(AlienFactory.AlienType.Normal, SpawnPointsFormationB[i]);
                }
            }
        }
    }

    private void Update()
    {
        if (isDirty)
        {
            alienCount = GameObject.FindGameObjectsWithTag("Enemy").Length;
            scoreText.text = "Score: " + score.ToString();
            isDirty = false;
            SpawnEnemy();
        }
    }

    public void setDirtyFlagTrue()
    {
        isDirty = true;
    }

    public void AddScore(int amount)
    {
        score += amount;
        Debug.Log("Score: " + score);
    }

    public void StartGame()
    {
        gameStart = true;
        gameStop = false;
    }

    public void EndGame()
    {
        gameStop = true;
        gameStart = false;
    }
}
