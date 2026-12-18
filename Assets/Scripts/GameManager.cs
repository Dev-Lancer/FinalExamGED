using UnityEngine;
using UnityEngine.SocialPlatforms.Impl;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    private int score = 0;
    private bool gameStart = false;
    private bool gameStop = false;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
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
