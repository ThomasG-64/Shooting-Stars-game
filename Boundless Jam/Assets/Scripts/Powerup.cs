using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Powerup : MonoBehaviour
{
    public bool Healthpack;
    public bool Shield;
    public bool Freeze;
    public bool Multiplier;
    public bool Rocket;
    public bool Spikes;
    [HideInInspector] public GameObject gameManager;
    [HideInInspector] public GameObject powerUpSpawner;
    [HideInInspector] public GameObject powerBarIcon;
    [HideInInspector] public GameObject powerBarFill;
    [HideInInspector] public GameObject player;
    [HideInInspector] public Slider powerBar;
    public float useTime;
    public float timeAlive;
    public Sprite fillSprite;
    bool used = false;
    public float despawnRadius;
<<<<<<< Updated upstream
=======
    public GameObject shield;
    public AudioSource powerUpSound;
>>>>>>> Stashed changes

    Animator animator;
    // Start is called before the first frame update
    void Start()
    {
        powerUpSound.volume = PlayerPrefs.GetFloat("Effects Volume");
        gameManager = GameObject.Find("Game Manager");
        powerUpSpawner = GameObject.Find("Power Up Spawner");
        powerBarFill = GameObject.Find("Fill");
        powerBarIcon = GameObject.Find("Icon");
        player = GameObject.Find("Player");
        animator = this.gameObject.GetComponent<Animator>();
        powerBar = GameObject.Find("Power Up Timer Bar").GetComponent<Slider>();

    }

    // Update is called once per frame
    void Update()
    {
        if (timeAlive <= 0 && used == false)
        {
            Destroy(this.gameObject);
            powerUpSpawner.GetComponent<PowerUpSpawner>().spawning = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            used = true;
            animator.SetTrigger("Use");
            powerBarIcon.GetComponent<Image>().sprite = this.gameObject.GetComponent<SpriteRenderer>().sprite;
            powerBarFill.GetComponent<Image>().sprite = fillSprite;
            powerUpSound.Play();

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
                powerBar.maxValue = useTime;
                Destroy(this.gameObject);
                
            }
            if (Multiplier)
            {
                gameManager.GetComponent<GameManagement>().multiplier = 2;
                gameManager.GetComponent<GameManagement>().usingPower = true;
                gameManager.GetComponent<GameManagement>().powerUpTime = useTime;
                powerBar.maxValue = useTime;
                Destroy(this.gameObject);
            }
            if (Rocket)
            {
                gameManager.GetComponent<GameManagement>().Rocket = true;
                gameManager.GetComponent<GameManagement>().usingPower = true;
                gameManager.GetComponent<GameManagement>().powerUpTime = useTime;
                powerBar.maxValue = useTime;
                Destroy(this.gameObject);
            }
            if (Shield)
            {
                gameManager.GetComponent<GameManagement>().Shield = true;
                gameManager.GetComponent<GameManagement>().usingPower = true;
                gameManager.GetComponent<GameManagement>().powerUpTime = useTime;
                powerBar.maxValue = useTime;
<<<<<<< Updated upstream
=======
                var newShield = Instantiate(shield, collision.gameObject.transform.position, collision.gameObject.transform.rotation);
                newShield.transform.parent = GameObject.Find("Main Ship").transform;
                gameManager.GetComponent<GameManagement>().shieldObject = newShield;
>>>>>>> Stashed changes
                Destroy(this.gameObject);
            }
            if (Spikes)
            {
                gameManager.GetComponent<GameManagement>().Spikes = true;
                gameManager.GetComponent<GameManagement>().usingPower = true;
                gameManager.GetComponent<GameManagement>().powerUpTime = useTime;
                powerBar.maxValue = useTime;
                Destroy(this.gameObject);
            }

        }
    }

    void FixedUpdate()
    {
        timeAlive -= 0.02F;
    }
}
