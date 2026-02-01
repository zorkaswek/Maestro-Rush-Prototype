using TMPro;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// This class takes care of the health UI of the player. It is attached to a TMP component together with 
/// the health slider and changes the text every time that it's needed I.E. every time the player is hit.
/// </summary>
public class HealthUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _textMeshPro;
    [SerializeField] private Slider _slider;
    [SerializeField] private PlayerHealth playerHealth;

    void OnEnable()
    {
        if (playerHealth == null)
        {
            Debug.LogError("PlayerHealth script is not assigned in the inspector!");
            return;
        }

        playerHealth.OnHealthChanged += UpdateHealthText;
    }

    private void Start()
    {
        UpdateHealthText(playerHealth.CurrentHealth, playerHealth.CurrentHealth);
    }

    // Unsubscribe from all events on disable.
    void OnDisable()
    {
        if (playerHealth != null)
        {
            playerHealth.OnHealthChanged -= UpdateHealthText;
        }
    }

    private void UpdateHealthText(float oldHealth, float newHealth)
    {
        _textMeshPro.text = newHealth.ToString() + "/" + playerHealth.MaxHealth.ToString();
        _slider.value = (newHealth / playerHealth.MaxHealth) * 100; // calculate percentage bar filled.
    }
}
