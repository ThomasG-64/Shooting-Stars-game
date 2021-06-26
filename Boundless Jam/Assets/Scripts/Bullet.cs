using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class Bullet : MonoBehaviour
{

    public bool enemy;
    public float speed;
    GameObject gameManager;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    void Awake()
    {
        gameManager = GameObject.Find("Game Manager");
    }

    // Update is called once per frame
    void Update()
    {
        if (gameManager.GetComponent<GameManagement>().frozen == false || enemy == false)
        {
            transform.Translate(Vector2.up * speed * Time.deltaTime);
            Destroy(gameObject, 2f);
        }
        

        if (gameManager.GetComponent<GameManagement>().gameRunning == false)
        {
            speed = 0.0F;
        }

    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {

        if (collision.gameObject.CompareTag("Enemy") && enemy == false)
        {
            collision.gameObject.GetComponent<Enemy>().health -= 1;
            collision.gameObject.GetComponent<Animator>().SetInteger("Health", collision.gameObject.GetComponent<Enemy>().health);
            Destroy(gameObject, 0f);
        }

        if (collision.gameObject.CompareTag("Player") && enemy == true)
        {
            collision.gameObject.GetComponent<Player>().health -= 1;
            collision.gameObject.GetComponent<Animator>().SetInteger("Health", collision.gameObject.GetComponent<Player>().health);
            Destroy(gameObject, 0f);
        }
        if (collision.gameObject.CompareTag("Shield") && enemy == true)
        {
            Destroy(collision.gameObject, 0f);
            Destroy(gameObject, 0f);
        }
    }
}
