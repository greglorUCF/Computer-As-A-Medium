using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class Boss : MonoBehaviour
{
    public int health = 20;
    public GameObject explosionPrefab;

    public float moveSpeed = 2f;
    private float horizontalLimit = 8f;
    private int direction = 1;

    private GameManager gameManager;

    void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameManager>();
        gameManager.DefeatBoss(1);
    }

    void Update()
    {
        transform.Translate(Vector3.right * direction * moveSpeed * Time.deltaTime);

        if (transform.position.x >= horizontalLimit)
        {
            direction = -1;
        }

        if (transform.position.x <= -horizontalLimit)
        {
            direction = 1;
        }
    }

    private void OnTriggerEnter2D(Collider2D whatDidIHit)
    {
        if (whatDidIHit.tag == "Weapons")
        {
            Destroy(whatDidIHit.gameObject);
            health--;

            if (health <= 0)
            {
                Instantiate(explosionPrefab, transform.position, Quaternion.identity);
                gameManager.DefeatBoss(2);
                Destroy(gameObject);
            }
        }

        if (whatDidIHit.tag == "Player")
        {
            whatDidIHit.GetComponent<PlayerController>().LoseALife();
        }

    }
}