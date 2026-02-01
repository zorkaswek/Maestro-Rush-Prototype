using System;
using Unity.VisualScripting;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    private Rigidbody rb;
    private Action OnEnemyHitCallback;
    [SerializeField] private float bulletDamage = 50;
    [SerializeField] private float bulletSpeed = 20;
    [SerializeField] private float maxTravelDistance = 100;
    [SerializeField] private ParticleSystem onHitEffect;

    [SerializeField] private bool isAOE = false;
    [SerializeField] private LayerMask terrainLayer;
    [SerializeField] private float explosionRadius = 3;
    [SerializeField] private float forceMultiplier = 100;

    public BulletInfo bulletInfo;
    public void Initialise(Vector3 direction, BulletInfo bulletInfo, Action OnEnemyHit)
    {
        rb = GetComponent<Rigidbody>();
        rb.linearVelocity = direction * bulletSpeed;

        OnEnemyHitCallback = OnEnemyHit; // Calling OnEnemyHitCallback calls Weapon.OnEnemyHit Action

        Destroy(gameObject, maxTravelDistance / bulletSpeed);
        this.bulletInfo = bulletInfo;
    }


    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Enemy"))
        {
            OnEnemyHit(other);
        } 
        else if (isAOE && ((1 << other.gameObject.layer) & terrainLayer) != 0
)
        {
            OnTerrainHit(other);
        }
    }

    private void OnEnemyHit(Collider other)
    {
        EnemyHealth enemyHealth = other.GetComponent<EnemyHealth>();
        if (enemyHealth != null)
        {
            OnEnemyHitCallback?.Invoke();
            enemyHealth.HandleHit(bulletDamage, rb.linearVelocity.normalized, transform.position, bulletInfo);
        }
        Instantiate(onHitEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }

    private void OnTerrainHit(Collider other)
    {
        Vector3 hitPosition = other.ClosestPoint(transform.position);

        // Find everything in explosion radius
        Collider[] hits = Physics.OverlapSphere(hitPosition,explosionRadius);

        foreach (Collider hit in hits)
        {
            if (hit.CompareTag("Enemy"))
            {
                EnemyHealth enemy = hit.GetComponent<EnemyHealth>();
                if (enemy != null)
                {
                    Vector3 direction = (hit.transform.position - hitPosition).normalized;
                    enemy.HandleHit(bulletDamage, direction, hitPosition, bulletInfo);
                }
            }

            if (hit.CompareTag("Player"))
            {
                PlayerMovement player = hit.GetComponent<PlayerMovement>();
                if (player != null)
                {
                    Vector3 direction = (hit.transform.position - hitPosition).normalized;
                    float magnitude = explosionRadius - (hit.transform.position - hitPosition).magnitude;
                    player.KnockBackPlayer(direction, magnitude * forceMultiplier);
                }
            }
        }

        Instantiate(onHitEffect, transform.position, Quaternion.identity);
        Destroy(gameObject);
    }
}
