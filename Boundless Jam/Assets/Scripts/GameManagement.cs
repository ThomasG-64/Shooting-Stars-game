using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagement : MonoBehaviour
{
    public bool gameRunning = true;
    public int score;
    [HideInInspector] public Text scoreText;
    [HideInInspector] public Text timeText;
    public int scorePerSecond;
    int time;
    GameObject player;
    float scoreTimePassed = 0.0F;
    // Start is called before the first frame update
    void Start()
    {
        gameRunning = true;
        player = GameObject.Find("Main Ship");
        scoreText = GameObject.Find("Score Text").GetComponent<Text>();
        timeText = GameObject.Find("Time Text").GetComponent<Text>();
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score: " + score.ToString();
        timeText.text = "Time: " + time.ToString();
        if (scoreTimePassed >= 1 && gameRunning)
        {
            scoreTimePassed = 0.0F;
            score += scorePerSecond;
            time += 1;
        }
    }

    public void GameOver()
    {
        Debug.Log("Game Over");
        gameRunning = false;
    }

    public void StartGame()
    {
        if (gameRunning == false)
        {
            SceneManager.LoadScene("Main");
        }
    }

    void FixedUpdate()
    {
        scoreTimePassed += 0.02F;
    }
}
