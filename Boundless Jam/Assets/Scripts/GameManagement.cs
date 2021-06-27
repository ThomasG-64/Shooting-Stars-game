using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManagement : MonoBehaviour
{
    GameObject player;
    public bool gameRunning = true;

    public GameObject gameOverCanvas;
    public GameObject playCanvas;
    [HideInInspector] public Text finalHighScoreText;
    [HideInInspector] public Text finalScoreText;
    [HideInInspector] public int score;
    [HideInInspector] public Text scoreText;
    public int scorePerSecond;
    float scoreTimePassed = 0.0F;
    [HideInInspector] public GameObject powerUpSpawner;
    [HideInInspector] public float powerUpTime;
    [HideInInspector] public GameObject powerBarFill;
    [HideInInspector] public GameObject powerBarIcon;
    [HideInInspector] public Slider powerBar;
    public bool usingPower = false;
    [HideInInspector] public bool frozen = false;
    [HideInInspector] public bool Rocket = false;
    [HideInInspector] public bool Shield = false;
    [HideInInspector] public bool Spikes = false;
    [HideInInspector] public GameObject shieldObject;
    public AudioSource music;
    [HideInInspector] public int highScore;
    [HideInInspector] public Text highScoreText;
    public int multiplier = 1;
    

    // Start is called before the first frame update
    void Start()
    {
        finalHighScoreText = GameObject.Find("Final High Score Text").GetComponent<Text>();
        finalScoreText = GameObject.Find("Final Score Text").GetComponent<Text>();
        gameOverCanvas.SetActive(false);
        playCanvas.SetActive(true);
        gameRunning = true;
        music.volume = PlayerPrefs.GetFloat("Music Volume");
        music.Play();
        player = GameObject.Find("Main Ship");
        scoreText = GameObject.Find("Score Text").GetComponent<Text>();
        powerUpSpawner = GameObject.Find("Power Up Spawner");
        powerBarFill = GameObject.Find("Fill");
        powerBarIcon = GameObject.Find("Icon");
        powerBar = GameObject.Find("Power Up Timer Bar").GetComponent<Slider>();
        highScoreText = GameObject.Find("High Score Text").GetComponent<Text>();
        highScore = PlayerPrefs.GetInt("High Score");
        
    }

    // Update is called once per frame
    void Update()
    {
        powerBar.value = powerUpTime;
        scoreText.text = score.ToString();
        highScoreText.text = highScore.ToString();
        if (scoreTimePassed >= 1 && gameRunning)
        {
            scoreTimePassed = 0.0F;
            score += scorePerSecond;
        }
        if (shieldObject == null && Shield == true)
        {
            Debug.Log("Shield was destroyed");
            powerUpTime = -1.0F;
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
        gameOverCanvas.SetActive(true);
        playCanvas.SetActive(false);
        finalScoreText.text = "Score: " + score.ToString();
        if (score > highScore)
        {
            PlayerPrefs.SetInt("High Score", score);
            finalHighScoreText.text = "New high score!";
        }
        else
        {
            finalHighScoreText.text = "High: " + highScore.ToString();
        }
        gameRunning = false;
        music.Stop();
        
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
