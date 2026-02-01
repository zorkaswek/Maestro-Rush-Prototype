using System;
using UnityEngine;

public class EnemyHealth : MonoBehaviour, IBulletHittable
{
    [SerializeField] private float maxHealth = 100;
    [SerializeField] private ParticleSystem onHitEffect;
    private float currentHealth;
    public float MaxHealth => maxHealth;
    public float CurrentHealth => currentHealth;
    public bool vulnerable = true;
    public LayerMask enemyLayer;
    public event Action<float> OnHealthChanged;
    public event Action OnBossDeath;

    void Start()
    {
        currentHealth = maxHealth;
        OnHealthChanged?.Invoke(currentHealth);
    }

    private void Die()
    {
        OnBossDeath?.Invoke();
        Destroy(gameObject);
    }

    public void HandleHit(float damage, Vector3 incomingVelocity, Vector3 impactLocation, BulletInfo bulletInfo)
    { 
        if (!vulnerable) return;

        currentHealth -= damage;
        currentHealth = Mathf.Max(0, currentHealth);
        if (onHitEffect != null) Instantiate(onHitEffect, impactLocation, Quaternion.identity);

        OnHealthChanged?.Invoke(currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }
}
