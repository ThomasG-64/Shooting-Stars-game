using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Powerup : MonoBehaviour
{
    public bool Healthpack;
    public bool Shield;
    public bool Freeze;
    [HideInInspector] public GameObject gameManager;
    [HideInInspector] public GameObject powerUpSpawner;
    public float useTime;
    public float timeAlive;
    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("Game Manager");
        powerUpSpawner = GameObject.Find("Power Up Spawner");
        animator = this.gameObject.GetComponent<Animator>();
    }
    void Awake()
    {
        Destroy(this.gameObject, timeAlive);
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            animator.SetTrigger("Use");
            if (Healthpack)
            {
                collision.gameObject.GetComponent<Player>().health += 1;
                collision.gameObject.GetComponent<Animator>().SetInteger("Health", collision.gameObject.GetComponent<Player>().health);
                powerUpSpawner.GetComponent<PowerUpSpawner>().spawning = true;
                Destroy(this.gameObject);
            }
            if (Freeze)
            {
                gameManager.GetComponent<GameManagement>().frozen = true;
                gameManager.GetComponent<GameManagement>().usingPower = true;
                gameManager.GetComponent<GameManagement>().powerUpTime = useTime;
                Destroy(this.gameObject);
                
            }
            if (Shield)
            {
                
            }
            
        }
    }
}
