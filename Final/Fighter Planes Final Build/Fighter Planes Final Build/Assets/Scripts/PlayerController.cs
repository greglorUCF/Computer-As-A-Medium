using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{

    public int lives;
    private float speed;

    private bool invincible = false; // new
    private bool hasShield = false;

    private GameManager gameManager;

    private float horizontalInput;
    private float verticalInput;

    private float horizontalScreenLimit = 9.5f;
    private float verticalScreenMax = (float)0;
    private float verticalScreenMin = (float)-3.5;

    public GameObject bulletPrefab;
    public GameObject explosionPrefab;

    public GameObject thrusterPrefab;
    public GameObject shieldPrefab;
    // Start is called before the first frame update
    void Start()
    {
        shieldPrefab.SetActive(false);
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        lives = 3;
        speed = 5.0f;
        gameManager.ChangeLivesText(lives);
    }

    // Update is called once per frame
    void Update()
    {
        Movement();
        Shooting();
    }

    public void LoseALife()
    {
        //lives = lives - 1;
        //lives -= 1;
        if (invincible)
        {
            return;
        }
        if (hasShield == true)
        {
            hasShield = false;
            shieldPrefab.SetActive(false);
            gameManager.ManagePowerupText(0);
            gameManager.PlaySound(2);
            return; // leave, no life lost
        }
        lives--;
        gameManager.ChangeLivesText(lives);
        invincible = true;
        GetComponent<SpriteRenderer>().color =
            new Color(1, 1, 1, 0.4f);
        StartCoroutine(InvincibleOff());
        if (lives == 0)
        {
            Instantiate(explosionPrefab, transform.position, Quaternion.identity);
            Destroy(this.gameObject);
        }
    }

    IEnumerator InvincibleOff()
    {
        yield return new WaitForSeconds(2f);
        invincible = false;
        GetComponent<SpriteRenderer>().color = Color.white;
        gameManager.PlaySound(2);
    }

    IEnumerator SpeedPowerDown()
    {
        yield return new WaitForSeconds(3f);
        speed = 5f;
        thrusterPrefab.SetActive(false);
        gameManager.ManagePowerupText(0);
        gameManager.PlaySound(2);
    }

    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.tag == "Powerup")
        {
            Destroy(whatDidIHit.gameObject);
            int whichPowerup = Random.Range(1, 5);
            gameManager.PlaySound(1);
            switch (whichPowerup)
            {
                case 1:
                    //Picked up speed
                    speed = 10f;
                    StartCoroutine(SpeedPowerDown());
                    thrusterPrefab.SetActive(true);
                    gameManager.ManagePowerupText(1);
                    break;
                case 4:
                    //Picked up shield
                    if (hasShield == false) // do I have one?
                    {
                        hasShield = true;
                        shieldPrefab.SetActive(true);
                    }
                    gameManager.ManagePowerupText(4);
                    break;
            }
        }
    }
    void Shooting()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            Instantiate(bulletPrefab, transform.position + new Vector3(0, 0.5f, 0), Quaternion.identity);
        }
    }

    void Movement()
    {
        //Read the input from the player
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");
        //Move the player
        transform.Translate(new Vector3(horizontalInput, verticalInput, 0) * Time.deltaTime * speed);

        float clampedY = Mathf.Clamp(transform.position.y, verticalScreenMin, verticalScreenMax);
        Vector3 position = transform.position;
        position.y = clampedY;
        transform.position = position;
        //Player leaves the screen horizontally
        if (transform.position.x > horizontalScreenLimit || transform.position.x <= -horizontalScreenLimit)
        {
            transform.position = new Vector3(transform.position.x * -1, transform.position.y, 0);
        }

    }
}
