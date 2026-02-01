using System;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    public event Action<float, float> OnHealthChanged;
    public event Action OnDeath;

    public GameOverScreen gameOverScreen;

    [SerializeField] public PlayerMovement playerMovementScript;

    public float MaxHealth 
    { 
        get => maxHealth; 
        private set => maxHealth = value; 
    }
    private float maxHealth = 100;

    public float CurrentHealth
    {
        get => currentHealth;
        private set
        {
            float oldHealth = currentHealth;
            currentHealth = value;
            OnHealthChanged?.Invoke(oldHealth, currentHealth);
        }
    }
    private float currentHealth;

    private void Awake()
    {
        CurrentHealth = MaxHealth;
    }
    void Update()
    {
        if (CurrentHealth <= 0)
        {
            //playerMovementScript.enabled = false;
            //this.enabled = false;
            Die();
        }
    }

    public void TakeDamage(float damage)
    {
        CurrentHealth -= damage;
    }

    private void Die()
    {
        gameObject.SetActive(false);
        gameOverScreen.ActivateGameOverScreen();
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
    }

    // public void TakeDamage(float damage, Vector3 hitDirection, Vector3 impactLocation)
    // {
    //     CurrentHealth -= damage;
    // }
}
