using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    public int health;
    public bool canShoot;
    public Vector2 destination;
    public float speed = 3.0F;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        float step = speed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(this.transform.position, destination, step);
        
        if (health <= 0)
        {
            Destroy(this.gameObject);
        }

        if (new Vector2(this.transform.position.x, this.transform.position.y) == destination)
        {
            Destroy(this.gameObject);
        }
    }

}
