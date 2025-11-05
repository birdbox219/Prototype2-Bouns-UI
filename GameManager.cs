using System;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }
    public event EventHandler OnGameOver;
    public event EventHandler OnPlayerHit;
    public event EventHandler OnAddScore;
    

    private int score = 0;
    private int lives = 3;
    

    private void Awake()
    {
        Instance = this;
    }



    public void AddScore(int scoramount)
    {
        OnAddScore?.Invoke(this, EventArgs.Empty);
        score += scoramount;
        Debug.Log("Score: " + score);
    }


    public void PlayerHit()
    {
        lives--;

        if (lives <= 0)
        {
            OnGameOver?.Invoke(this, EventArgs.Empty);
            Debug.Log("Game Over! Final Score: " + score);
            Time.timeScale = 0;
            // Additional game over logic can be added here
        }
        else
        {
            OnPlayerHit?.Invoke(this, EventArgs.Empty);
            Debug.Log("Player hit! Lives remaining: " + lives);
        }
    }

    

    public int GetScore()
    {
        return score;
    }

    public int GetLives()
    {
        return lives;
    }
    









}
