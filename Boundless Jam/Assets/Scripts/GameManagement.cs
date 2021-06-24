using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagement : MonoBehaviour
{
    GameObject player;
    public bool gameRunning = true;
    
    
    public int score;
    [HideInInspector] public Text scoreText;
    public int scorePerSecond;
    float scoreTimePassed = 0.0F;

    [HideInInspector] public GameObject powerUpSpawner;
    [HideInInspector] public float powerUpTime;
    [HideInInspector] public Text powerUpTimeText;
    public bool usingPower = false;
    [HideInInspector] public bool frozen = false;
    

    // Start is called before the first frame update
    void Start()
    {
        gameRunning = true;
        player = GameObject.Find("Main Ship");
        scoreText = GameObject.Find("Score Text").GetComponent<Text>();
        powerUpTimeText = GameObject.Find("Time Text").GetComponent<Text>();
        powerUpSpawner = GameObject.Find("Power Up Spawner");
    }

    // Update is called once per frame
    void Update()
    {
        scoreText.text = "Score: " + score.ToString();
        powerUpTimeText.text = "Power Up Time: " + powerUpTime.ToString();
        if (scoreTimePassed >= 1 && gameRunning)
        {
            scoreTimePassed = 0.0F;
            score += scorePerSecond;
        }

        if (powerUpTime <= 0.0F && usingPower == true)
        {
            frozen = false;
            usingPower = false;
            powerUpSpawner.GetComponent<PowerUpSpawner>().spawning = true;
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
        if (usingPower)
        {
            powerUpTime -= 0.02F;
        }
    }
}
