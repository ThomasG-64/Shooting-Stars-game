using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagement : MonoBehaviour
{
    public bool gameRunning = true;
    GameObject player;
    // Start is called before the first frame update
    void Start()
    {
        gameRunning = true;
        player = GameObject.Find("Main Ship");
    }

    // Update is called once per frame
    void Update()
    {
        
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
}
