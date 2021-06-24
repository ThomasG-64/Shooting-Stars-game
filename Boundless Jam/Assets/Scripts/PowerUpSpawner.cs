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
    GameObject gameManager;
    System.Random random = new System.Random();

    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("Game Manager");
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
        GameObject powerUp = Instantiate(powerUps[random.Next(0, powerUps.Count)], spawnPos, Quaternion.identity);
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
}
