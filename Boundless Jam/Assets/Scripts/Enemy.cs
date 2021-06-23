using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;
    public bool canShoot;
    public Vector3 destination;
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
        transform.position = Vector3.MoveTowards(this.transform.position, destination, step);
        transform.up = destination - transform.position;

        if (gameManager.GetComponent<GameManagement>().gameRunning == false)
        {
            speed = 0.0F;
        }

        if (new Vector3(this.transform.position.x, this.transform.position.y, 0) == destination)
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
