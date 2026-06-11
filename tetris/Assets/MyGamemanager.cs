using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;
using Unity.VisualScripting;

public class MyGamemanager : MonoBehaviour
{
    public static MyGamemanager instance;
    public TextMeshProUGUI scoreText;
    public GameObject gameoverText;

    public int score;
    public bool gameOver;

    void Start()
    {
        score = 0;
        gameOver = false;
        UpdateScoreUI();
    }

    public void Awake()
    {
        instance = this;
    }
    public void AddScore(int amount)
    {
        score += amount;
        UpdateScoreUI();
    }

    public void UpdateScoreUI()
    {
        scoreText.text = "Score: " + score;
    }

    public void ShowGameOver()
    {
        gameOver = true;
        gameoverText.SetActive(true);
    }
    void Update()
    {
        
    }

    public bool isGameOver()
    {
        return gameOver;
    }
}
