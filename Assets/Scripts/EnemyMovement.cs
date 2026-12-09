using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// This script is for if the enemy is NOT targeting the player.
public class EnemyMovement : MonoBehaviour
{
    // Enemy rigidbody and default speed.
    [SerializeField] Rigidbody2D enemyRigidbody;
    [SerializeField] float defaultSpeed = 1f;

    [SerializeField] GameManager manager;

    // Bottom Collider
    [SerializeField] Transform bottomCollider;

    [HideInInspector] public bool wasBreached = false;

    void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        GameObject gmObj = GameObject.Find("GameManager");
        if (gmObj != null)
        {
            manager = gmObj.GetComponent<GameManager>();
        }
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += Vector3.down * defaultSpeed * Time.deltaTime;
    }

    void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Bottom"))
        {
            if (manager != null)
            {
                manager.IncreaseBreached();
            }
            Destroy(gameObject);
        }
    }
}
