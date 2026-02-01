using System;
using UnityEngine;

public class EnemyTriggerAttack : MonoBehaviour
{
    [SerializeField] protected float maxLifetime = 10;
    [SerializeField] protected float onCollisionDamage = 10;
    [SerializeField] private ParticleSystem OnCollisionEffect;
    protected bool alreadyHit = false;
    protected bool disappearOnTerrain = true;
    public event Action<EnemyTriggerAttack> OnFinished;
    protected event Action OnPlayerCollision;
    protected virtual void Awake()
    {
        Destroy(gameObject, maxLifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        // Terrain check
        if (other.gameObject.layer == LayerMask.NameToLayer("Ground"))
        {
            if (disappearOnTerrain)
            {
                if (OnCollisionEffect != null)
                {
                    Instantiate(OnCollisionEffect, this.transform.position + this.OnCollisionEffect.transform.position, this.OnCollisionEffect.transform.rotation);
                }

                Destroy(gameObject);
                return;
            }
        }

        if (alreadyHit) return;
        if (other.gameObject.CompareTag("Player"))
        {
            PlayerHealth playerHealth = other.gameObject.GetComponent<PlayerHealth>();
            if (playerHealth != null)
            {
                Vector3 hitPoint = other.ClosestPoint(transform.position);
                Vector3 direction = (hitPoint - transform.position).normalized;
                playerHealth.TakeDamage(onCollisionDamage);
                alreadyHit = true;
                OnPlayerCollision?.Invoke();
            }
        }
    }

    private void OnDestroy()
    {
        OnFinished?.Invoke(this);
    }
}
