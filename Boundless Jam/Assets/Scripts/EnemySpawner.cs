using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    public int maxWidth = 11;
    public int maxHeight = 5;
    public List<GameObject> enemies = new List<GameObject>();
    public float timeBetweenSpawn;

    float timePassed;
    [HideInInspector] public Vector3 spawnPos = new Vector3 (0,0,0);
    [HideInInspector] public Vector3 destinationPos;
    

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
        if (timePassed >= timeBetweenSpawn && gameManager.GetComponent<GameManagement>().gameRunning == true && gameManager.GetComponent<GameManagement>().frozen == false)
        {
            SpawnEnemy();
        }
    }

    void FixedUpdate()
    {
        timePassed += 0.02F;
    }

    void SpawnEnemy()
    {
        timePassed = 0.0F;
        /*determine if its on the sides or top / bottom */
        bool onSides = random.NextDouble() > 0.5;
        bool goAcross = random.NextDouble() > 0.5;
        if (onSides)
        {
            int posOrNeg = (random.Next(0, 2) * 2) - 1;
            int width =  posOrNeg * maxWidth;
            int height = random.Next(-maxHeight, maxHeight);
            spawnPos = new Vector3(width + this.transform.position.x, height + this.transform.position.y, 0);
            if (goAcross)
            {
                height = random.Next(-maxHeight, maxHeight);
                destinationPos = new Vector3(-width + this.transform.position.x, height + this.transform.position.y, 0);
            }
            else
            {
                width = random.Next(-maxWidth, maxWidth);
                height = (random.Next(0, 1) * 2 - 1) * maxHeight;
                destinationPos = new Vector3(width + this.transform.position.x, height + this.transform.position.y, 0);
            }
        }
        else
        {
            int posOrNeg = (random.Next(0, 2) * 2) - 1;
            int height = posOrNeg * maxHeight;
            int width = random.Next(-maxWidth, maxWidth);
            spawnPos = new Vector3(width + this.transform.position.x, height + this.transform.position.y, 0);

            if (goAcross)
            {
                width = random.Next(-maxWidth, maxWidth);
                destinationPos = new Vector3(width + this.transform.position.x, -height + this.transform.position.y, 0);
            }
            else
            {
                width = (random.Next(0, 1) * 2 - 1) * maxWidth;
                height = random.Next(-maxHeight, maxHeight);
                destinationPos = new Vector3(width + this.transform.position.x, height + this.transform.position.y, 0);
            }
        }

        GameObject enemy = Instantiate(enemies[random.Next(0, enemies.Count)], spawnPos, Quaternion.identity);
        enemy.GetComponent<Enemy>().destination = destinationPos;


    }
}
