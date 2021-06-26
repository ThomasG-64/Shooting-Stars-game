using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rocket : MonoBehaviour
{
    private GameObject[] multipleEnemies;
    public float speed;
    public float BoomRadius;
    private Animator anim;
    public GameObject gameManager;
    public GameObject Player;
    public Transform closestEnemy;
    public bool enemyContact;
    // Start is called before the first frame update
    void Start()
    {

    }
    void Awake()
    {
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
        float distanceToEnemy = Vector3.Distance(transform.position, closestEnemy.transform.position);

        if (distanceToEnemy <= BoomRadius && gameManager.GetComponent<GameManagement>().frozen == false)
        {
            anim.SetBool("Boom", true);
            speed = 0.5f;
            Destroy(gameObject, 0.4f);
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
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy"))
        {
            collision.gameObject.GetComponent<Enemy>().health -= 1;
            collision.gameObject.GetComponent<Animator>().SetInteger("Health", collision.gameObject.GetComponent<Enemy>().health);
        }
    }
}
