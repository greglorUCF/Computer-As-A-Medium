using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{

    public GameObject playerPrefab;
    public GameObject enemyOnePrefab;
    public GameObject enemyTwoPrefab;
    public GameObject cloudPrefab;
    public GameObject coinPrefab;

    public TextMeshProUGUI livesText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI bossDefeatText;

    public GameObject shieldPrefab;
    public GameObject powerupPrefab;
    public GameObject audioPlayer;
    public AudioClip powerupSound;
    public AudioClip powerdownSound;
    public TextMeshProUGUI powerupText;
    public GameObject bossPrefab;

    public float horizontalScreenSize;
    public float verticalScreenSize;

    public int score;

    private bool bossSpawned = false;

    // Start is called before the first frame update
    void Start()
    {
        horizontalScreenSize = 10f;
        verticalScreenSize = 6.5f;
        score = 0;
        Instantiate(playerPrefab, transform.position, Quaternion.identity);
        CreateSky();
        InvokeRepeating("CreateCoin", 1, 3);
        InvokeRepeating("CreateEnemy", 1, 3);
        InvokeRepeating("CreateEnemyTwo", 1, 1.5f);
        StartCoroutine(SpawnPowerup());
        powerupText.text = "No powerups yet!";
        bossDefeatText.text = "Boss Incoming!";
    }

    // Update is called once per frame
    void Update()
    {
        transform.Translate(Vector3.down * 1f * Time.deltaTime);
    }

    void CreateEnemy()
    {
        Instantiate(enemyOnePrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.Euler(180, 0, 0));
    }
    void CreateEnemyTwo()
    {
        Instantiate(enemyTwoPrefab, new Vector3(Random.Range(-9f, 9f), 6.5f, 0), Quaternion.identity);
    }
    void CreateSky()
    {
        for (int i = 0; i < 60; i++)
        {
            Instantiate(cloudPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize), Random.Range(-verticalScreenSize, verticalScreenSize), 0), Quaternion.identity);
        }

    }
    void CreateCoin()
    {
        for (int i = 0; i < 1; i++)
        {
            Instantiate(coinPrefab, new Vector3(Random.Range(-horizontalScreenSize, horizontalScreenSize) * 0.9f, verticalScreenSize, 0), Quaternion.identity);
        }
    }
    public void AddScore(int earnedScore)
    {
        score = score + earnedScore;
        scoreText.text = ("Score:" + score);

        if (score >= 200 && bossSpawned == false)
        {
            SpawnBoss();
        }
    }

    void SpawnBoss()
    {
        bossSpawned = true;
        Instantiate(bossPrefab, new Vector3(0, verticalScreenSize - 2f, 0), Quaternion.identity);
    }

    public void ChangeLivesText(int currentLives)
    {
        livesText.text = "Lives: " + currentLives;
    }

    void CreatePowerup()
    {
        Instantiate(powerupPrefab, new Vector3(Random.Range(-horizontalScreenSize * 0.8f, horizontalScreenSize * 0.8f), verticalScreenSize, 0), Quaternion.identity);
    }

    IEnumerator SpawnPowerup()
    {
        float spawnTime = Random.Range(3, 5);
        yield return new WaitForSeconds(spawnTime);
        CreatePowerup();
        StartCoroutine(SpawnPowerup());
    }

    public void ManagePowerupText(int powerupType)
    {
        switch (powerupType)
        {
            case 1:
                powerupText.text = "Speed!";
                break;
            case 4:
                powerupText.text = "Shield!";
                break;
            default:
                powerupText.text = "No powerups yet!";
                break;
        }
    }

    public void PlaySound(int whichSound)
    {
        switch (whichSound)
        {
            case 1:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(powerupSound);
                break;
            case 2:
                audioPlayer.GetComponent<AudioSource>().PlayOneShot(powerdownSound);
                break;
        }
    }

    public void DefeatBoss(int bossWhere)
    {
        switch (bossWhere)
        {
            case 1:
                bossDefeatText.text = "The Boss is Here!";
                break;
            case 2:
                bossDefeatText.text = "You Won!\r\nContinue with Freeplay";
                break;
            default:
                bossDefeatText.text = "Boss Incoming!";
                break;
        }
    }

	public void WinGame()
	{
    Debug.Log("YOU WIN!");
	}
}
