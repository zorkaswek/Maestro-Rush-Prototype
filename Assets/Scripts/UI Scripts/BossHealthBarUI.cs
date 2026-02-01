using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;

public class BossHealthBarUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI textMeshPro;
    [SerializeField] private Slider slider;
    [SerializeField] private EnemyHealth enemyHealth;

    void OnEnable()
    {
        if (enemyHealth == null)
        {
            Debug.LogError("EnemyHealth is not assigned!");
            return;
        }

        enemyHealth.OnHealthChanged += UpdateHealth;
    }

    void Start()
    {
        slider.maxValue = enemyHealth.MaxHealth;
        UpdateHealth(enemyHealth.CurrentHealth);
    }

    void OnDisable()
    {
        if (enemyHealth != null)
        {
            enemyHealth.OnHealthChanged -= UpdateHealth;
        }
    }

    private void UpdateHealth(float currentHealth)
    {
        if (currentHealth > 0)
        {
            textMeshPro.text = $"{(int)Math.Ceiling(currentHealth)}/{enemyHealth.MaxHealth}";
        }
        else
        {
            textMeshPro.text = "DEAD";
        }
            slider.value = currentHealth;
    }
}
