using System;
using UnityEngine;

public class EnemyMovement : MonoBehaviour
{
    private Rigidbody rb;
    [SerializeField] private Transform playerTransform;
    [SerializeField] private float movementSpeed = 30;
    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void FixedUpdate()
    {
        FollowPlayer();
    }

    // Default Movement
    private void FollowPlayer()
    {
        Vector2 DirToPlayer = GetDirectionToPlayer();
        rb.linearVelocity = new Vector3(DirToPlayer.x, rb.linearVelocity.y, DirToPlayer.y) * movementSpeed;
    }

    private void AttackPlayer()
    {

    }

    private Vector2 GetDirectionToPlayer()
    {
        Vector2 HorizontalPlayerPos = new Vector2(playerTransform.position.x, playerTransform.position.z);
        Vector2 HorizontalEnemyPos = new Vector2(transform.position.x, transform.position.z);

        return (HorizontalPlayerPos - HorizontalEnemyPos).normalized;
    }
}
