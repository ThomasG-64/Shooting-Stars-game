using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PowerUpSpawner : MonoBehaviour
{
    public List<GameObject> powerUps = new List<GameObject>();
    public int maxHeight;
    public int maxWidth;
    public float timeBetweenSpawn;
    Vector3 spawnPos;
    public float timePassed;
    public bool spawning = true;
    public GameObject lastPowerUp;
    public GameObject healthPack;
    public List<GameObject> newPowerUps = new List<GameObject>();
    GameObject gameManager;
    GameObject player;
    System.Random random = new System.Random();

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("Game Manager");
        player = GameObject.Find("Main Ship");
    }

    // Update is called once per frame
    void Update()
    {
        if (timePassed >= timeBetweenSpawn && gameManager.GetComponent<GameManagement>().gameRunning == true)
        {
            Spawn();
        }
    }

    void Spawn()
    {
        Debug.Log("Spawning!");
        int width = random.Next(-maxWidth, maxWidth);
        int height = random.Next(-maxHeight, maxHeight);
        spawnPos = new Vector3(width + this.transform.position.x, height + this.transform.position.y, 0);
        UpdateList();
        int randIndex = random.Next(0, newPowerUps.Count);
        GameObject powerUp = Instantiate(newPowerUps[randIndex], spawnPos, Quaternion.identity);
        lastPowerUp = newPowerUps[randIndex];
        spawning = false;
        Debug.Log(spawning);
        timePassed = 0.0F;



    }

    void FixedUpdate()
    {
        if (spawning)
        {
            timePassed += 0.02F;
        }
        
    }


    void UpdateList()
    {
        newPowerUps = powerUps;

        foreach (GameObject powerUp in powerUps)
        {
            if (powerUp == healthPack && player.GetComponent<Player>().health > 1)
            {
                Debug.Log("Don't need health right now");
                newPowerUps.Remove(powerUp);
            }
            else if (powerUp == lastPowerUp)
            {
                Debug.Log("Previously used");
                newPowerUps.Remove(powerUp);
            }
            else
            {
                Debug.Log("This stays in");
            }
        }
    }
}
