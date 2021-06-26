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
    public bool Rocket = false;
    public bool Shield = false;
    public bool Spikes = false;
    [HideInInspector] public GameObject powerUpSpawner;
    [HideInInspector] public float powerUpTime;
    [HideInInspector] public GameObject powerBarFill;
    [HideInInspector] public GameObject powerBarIcon;
    [HideInInspector] public Slider powerBar;
    public bool usingPower = false;
    [HideInInspector] public bool frozen = false;
    public int multiplier = 1;
    

    // Start is called before the first frame update
    void Start()
    {
        gameRunning = true;
        player = GameObject.Find("Main Ship");
        scoreText = GameObject.Find("Score Text").GetComponent<Text>();
        powerUpSpawner = GameObject.Find("Power Up Spawner");
        powerBarFill = GameObject.Find("Fill");
        powerBarIcon = GameObject.Find("Icon");
        powerBar = GameObject.Find("Power Up Timer Bar").GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        powerBar.value = powerUpTime;
        scoreText.text = "Score: " + score.ToString();
        if (scoreTimePassed >= 1 && gameRunning)
        {
            scoreTimePassed = 0.0F;
            score += scorePerSecond;
        }

        if (powerUpTime <= 0.0F && usingPower == true)
        {
            frozen = false;
            multiplier = 1;
            usingPower = false;
            Rocket = false;
            Spikes = false;
            Shield = false;
            powerUpSpawner.GetComponent<PowerUpSpawner>().spawning = true;
            
        }

        if (usingPower == false)
        {
            powerUpTime = 0.0F;
            powerBarIcon.GetComponent<Image>().color = new Color(255, 255, 255, 0);
        }
        else
        {
            powerBarIcon.GetComponent<Image>().color = new Color(255, 255, 255, 255);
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
