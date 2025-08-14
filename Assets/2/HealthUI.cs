using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class HealthUI : MonoBehaviour
{
    public PlayerHealth playerHealth;
    public TextMeshProUGUI healthText;

    void Start()
    {
        playerHealth.OnHealthChanged += UpdateHealthUI;
    }

    void UpdateHealthUI(int currentHealth)
    {
        healthText.text = $"HP: {currentHealth}";
    }

    void OnDestroy()
    {
        playerHealth.OnHealthChanged -= UpdateHealthUI; // メモリリーク防止
    }
}