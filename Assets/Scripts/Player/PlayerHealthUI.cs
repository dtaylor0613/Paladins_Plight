using UnityEngine;
using UnityEngine.UI;

public class PlayerHealthUI : MonoBehaviour
{
    [Header("References")]
    public PlayerHealth playerHealth;
    public Slider healthSlider;

    void Awake()
    {
        if (healthSlider == null)
        {
            healthSlider = GetComponent<Slider>();
        }
    }

    void Start()
    {
        UpdateHealthBar();
    }

    void Update()
    {
        UpdateHealthBar();
    }

    void UpdateHealthBar()
    {
        if (playerHealth == null || healthSlider == null)
            return;

        // Set the maximum health value
        healthSlider.maxValue = playerHealth.maxHealth;

        // Update the displayed health
        healthSlider.value = playerHealth.currentHealth;
    }
}