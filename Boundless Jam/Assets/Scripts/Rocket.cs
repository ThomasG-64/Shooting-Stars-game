using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    private GameObject[] multipleEnemies;
    public float speed;
    public float BoomRadius;
    public float KillRadius;
    private Animator anim;
    public GameObject gameManager;
    public GameObject Player;
    public Transform closestEnemy;
    public bool enemyContact;
    public AudioSource explosionSound;
    // Start is called before the first frame update
    void Start()
    {

    }
    void Awake()
    {
        explosionSound.volume = PlayerPrefs.GetFloat("Effects Volume");
        Player = GameObject.Find("Main Ship");
        gameManager = GameObject.Find("Game Manager");
        anim = GetComponent<Animator>();
        closestEnemy = null;
        enemyContact = false;
    }

    // Update is called once per frame
    void Update()
    {
        closestEnemy = getClosestEnemy();
            transform.Translate(Vector2.up * speed * Time.deltaTime);
            Destroy(gameObject, 4f);

        if (gameManager.GetComponent<GameManagement>().gameRunning == false)
        {
            speed = 0.0F;
        }
        float distanceToEnemy = Vector2.Distance(transform.position, closestEnemy.transform.position);

        if (distanceToEnemy <= BoomRadius && gameManager.GetComponent<GameManagement>().frozen == false)
        {
            anim.SetTrigger("Boom");
            speed = 0.00F;
        }
    }
    public Transform getClosestEnemy()
    {
        multipleEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        float ClosestDistance = Mathf.Infinity;
        Transform trans = null;
        foreach(GameObject go in multipleEnemies)
        {
            float CurrentDistance;
            CurrentDistance = Vector2.Distance(transform.position, go.transform.position);
            if (CurrentDistance < ClosestDistance)
            {
                ClosestDistance = CurrentDistance;
                trans = go.transform;
            }
        }
        return trans;
    }

    public void DestroySelf()
    {
        Destroy(this.gameObject);
    }

    public void DestroyEnemies()
    {
        multipleEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in multipleEnemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance <= KillRadius)
            {
                enemy.GetComponent<Enemy>().health = 0;
                enemy.GetComponent<Animator>().SetInteger("Health", enemy.GetComponent<Enemy>().health);
            }
        }
    }

    public void SlowEnemies()
    {
        multipleEnemies = GameObject.FindGameObjectsWithTag("Enemy");
        foreach (GameObject enemy in multipleEnemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);
            if (distance <= BoomRadius)
            {
                enemy.GetComponent<Enemy>().speed /= 3;
            }
            else
            {
                Debug.Log(distance);
            }
        }
    }

    public void ExplosionSound()
    {
        explosionSound.Play();
    }
    
}
