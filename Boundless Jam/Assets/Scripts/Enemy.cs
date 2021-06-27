using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;
    public bool canShoot;
    [HideInInspector] public Vector3 destination;
    public float startingSpeed = 3.0F;
    [HideInInspector] public float speed;
    [HideInInspector] public GameObject gameManager;
    public GameObject bullet;
    [HideInInspector] public GameObject player;
    public float shootRadius;
    public float bulletSpeed;
    public float timeBetweenShots;
    public int pointsValue;
    float timePassed;
    public Animator animator;
    public Color frozenColor;
    public AudioSource explosionSound;
 
    // Start is called before the first frame update
    void Awake()
    {
        explosionSound.volume = PlayerPrefs.GetFloat("Effects Volume");
        gameManager = GameObject.Find("Game Manager");
        player = GameObject.Find("Main Ship");
        animator = this.gameObject.GetComponent<Animator>();
        speed = startingSpeed;
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.GetComponent<GameManagement>().gameRunning == false)
        {
            speed = 0.0F;
        }
        else if (gameManager.GetComponent<GameManagement>().frozen == true)
        {
            this.gameObject.GetComponent<SpriteRenderer>().color = frozenColor;
            speed = 0.0F;
        }
        else
        {
            speed = startingSpeed;
            this.gameObject.GetComponent<SpriteRenderer>().color = new Color (255, 255, 255, 255);
        }

        float step = speed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(this.transform.position, destination, step);
        float distanceToPlayer = Vector2.Distance(transform.position, player.transform.position);

        if (canShoot == true && distanceToPlayer <= shootRadius && gameManager.GetComponent<GameManagement>().frozen == false)
        {
            transform.up = player.transform.position - transform.position;
        }
        else
        {
            transform.up = destination - transform.position;
        }


        if (new Vector3(this.transform.position.x, this.transform.position.y, 0) == destination)
        {
            Destroy(this.gameObject);
        }

        if (canShoot == true && timePassed >= timeBetweenShots && distanceToPlayer <= shootRadius && gameManager.GetComponent<GameManagement>().gameRunning == true && gameManager.GetComponent<GameManagement>().frozen == false)
        {
            Shoot();
        }
        
    }

    public void DestroySelf()
    {
        Destroy(this.gameObject);
        gameManager.GetComponent<GameManagement>().score += pointsValue * gameManager.GetComponent<GameManagement>().multiplier;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
 
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.gameObject.GetComponent<Player>().health -= 1;
            collision.gameObject.GetComponent<Animator>().SetInteger("Health", collision.gameObject.GetComponent<Player>().health);
            health = 0;
            animator.SetInteger("Health", health);
        }

        if (collision.gameObject.CompareTag("Shield"))
        {
            Destroy(collision.gameObject);
            DestroySelf();
        }
    }

    void Shoot()
    {
        timePassed = 0.0F;
        GameObject newBullet = Instantiate(bullet, this.transform.position, this.transform.rotation);
        newBullet.GetComponent<Bullet>().enemy = true;
        newBullet.GetComponent<Bullet>().speed = bulletSpeed;
    }
    void FixedUpdate()
    {
        timePassed += 0.02F;
    }

    public void DisableShooting()
    {
        canShoot = false;
    }

    public void ExplodeSound()
    {
        explosionSound.Play();
    }
}
