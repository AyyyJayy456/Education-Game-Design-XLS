using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using static UnityEngine.GraphicsBuffer;

// This script is for if the enemy is targeting the player
public class EnemyPlayerMovement : MonoBehaviour
{
    // The variables below are for if the enemy is tracking the player.
    [SerializeField] Transform playerTransform;
    [SerializeField] Rigidbody2D enemyRigidbody;
    [SerializeField] float requiredPlayerDistance = 5f;
    [SerializeField] float requiredDestroyDistance = 0.5f;

    // Speed of Enemy. Honing is if enemy tracks the player
    [SerializeField] float defaultSpeed = 1f;
    [SerializeField] float honingSpeed = 2f;

    enum enemyStates { CLUNG, HONE, DESTROY };
    private enemyStates currentState = enemyStates.CLUNG;

    void Awake()
    {
        enemyRigidbody = GetComponent<Rigidbody2D>();
    }

    void Start()
    {
        if (playerTransform == null)
        {
            playerTransform = GameObject.FindGameObjectWithTag("Player").transform;
        }
    }

    // Update is called once per frame
    void Update()
    {
        DetermineState();
        SetBehavior();
    }

    void DetermineState()
    {
        float currentDistance = Vector2.Distance(enemyRigidbody.position, playerTransform.position);

        if (currentDistance > requiredPlayerDistance)
        {
            currentState = enemyStates.CLUNG;
        }
        else if (currentDistance > requiredDestroyDistance)
        {
            currentState = enemyStates.HONE;
        }
        else
        {
            currentState = enemyStates.DESTROY;
        }
    }

    void SetBehavior()
    {
        switch (currentState)
        {
            case enemyStates.CLUNG:
                {
                    transform.position += Vector3.down * defaultSpeed * Time.deltaTime;
                    //look toward default direction
                    //float angle = Mathf.Atan2(-1f, 0f) * Mathf.Rad2Deg;
                    //transform.rotation = Quaternion.Euler(0f, 0f, angle - 90f);

                    //Rotate towards facing downwards
                    Quaternion targetRotation = Quaternion.Euler(0f, 0f, 0);

                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation,
                        75 * Time.deltaTime
                    );

                    break;
                }
            case enemyStates.HONE:
                {
                    Vector2 target = playerTransform.position;
                    transform.position = Vector2.MoveTowards(transform.position, target, honingSpeed * Time.deltaTime);


                    //Rotate towards player
                    Vector2 direction = -(target - (Vector2)transform.position).normalized;
                    float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
                    Quaternion targetRotation = Quaternion.Euler(0f, 0f, angle - 90f);

                    transform.rotation = Quaternion.RotateTowards(
                        transform.rotation,
                        targetRotation, 
                        75 * Time.deltaTime
                    );

                    break;
                }
            case enemyStates.DESTROY:
                {
                    Destroy(gameObject);
                    break;
                }
        }
    }

}
