using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;
    public bool canShoot;
    public Vector2 destination;
    public float speed = 3.0F;
    public GameObject gameManager;
    // Start is called before the first frame update
    void Start()
    {
        gameManager = GameObject.Find("Game Manager");
    }

    // Update is called once per frame
    void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(this.transform.position, destination, step);
        if (gameManager.GetComponent<GameManagement>().gameRunning == false)
        {
            speed = 0.0F;
        }

        if (health <= 0)
        {
            DestroySelf();
        }

        if (new Vector2(this.transform.position.x, this.transform.position.y) == destination)
        {
            DestroySelf();
        }
    }

    public void DestroySelf()
    {
        Destroy(this.gameObject);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("Hit something");
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log("Hit a player");
            collision.gameObject.GetComponent<Player>().health -= 1;
            collision.gameObject.GetComponent<Animator>().SetInteger("Health", collision.gameObject.GetComponent<Player>().health);
            Destroy(gameObject, 0f);
        }
    }

}
