using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Player : MonoBehaviour
{
    public GameObject rocket;
    public GameObject bullet;
    public float DashDistance;
    public float DashSpeed;
    public Vector2 DashDestination;
    public bool Dashing;
    public int maxHealth = 2;
    public int health;
    public Animator animator;
    public GameObject gameManager;
<<<<<<< Updated upstream
    public GameObject Shield;
=======
    public AudioSource dashSound;
    public AudioSource explodeSound;
>>>>>>> Stashed changes
    // Start is called before the first frame update
    void Start()
    {
        dashSound.volume = PlayerPrefs.GetFloat("Effects Volume");
        explodeSound.volume = PlayerPrefs.GetFloat("Effects Volume");
        gameManager = GameObject.Find("Game Manager");
        health = maxHealth;
    }

    // Update is called once per frame
    void Update()
    {
        float step = DashSpeed * Time.deltaTime;
        if (Dashing)
        {
            transform.position = Vector2.MoveTowards(this.transform.position, DashDestination, step);
            if (new Vector2 (this.transform.position.x, this.transform.position.y) == DashDestination)
            {
                Dashing = false;
                animator.SetBool("Dashing", false);
            }
        }
        if (gameManager.GetComponent<GameManagement>().Shield == true)
        {
            
            var newShield = Instantiate(Shield, this.transform.position, this.transform.rotation);
            newShield.transform.parent = GameObject.Find("Main Ship").transform;
        }
        

    }

    public void Shoot()
    {
        if (gameManager.GetComponent<GameManagement>().Rocket == true)
        {
        Instantiate(rocket, this.transform.position, this.transform.rotation);
        }
        else
        {
        Instantiate(bullet, this.transform.position, this.transform.rotation);
        }
        
    }

    public void Dash()
    {
        float ypos = DashDistance * Mathf.Sin(Mathf.PI * (this.transform.localEulerAngles.z + 90)/180) + this.transform.position.y;
        float xpos = DashDistance * Mathf.Cos(Mathf.PI * (this.transform.localEulerAngles.z + 90) / 180) + this.transform.position.x;
        DashDestination = new Vector2(xpos, ypos);
        Dashing = true;
        animator.SetBool("Dashing", true);
        DashSound();
    }

    public void GameOver()
    {
  
        gameManager.GetComponent<GameManagement>().GameOver();
    }

    public void DashSound()
    {
        dashSound.time = 0.70F;
        dashSound.Play();
    }
    
    public void ExplodeSound()
    {
        explodeSound.Play();
    }
}
