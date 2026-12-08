using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameHUD : MonoBehaviour
{
    [Header("Health Components")]
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] BossHealth bossHealth;

    [Header("Player HUD")]
    [SerializeField] Slider playerHealthBar;
    [SerializeField] TMP_Text playerHealthText;

    [Header("Boss HUD")]
    [SerializeField] Slider bossHealthBar;
    [SerializeField] TMP_Text bossHealthText;

    void Start()
    {
        // Set the maximum values of both health bars.
        playerHealthBar.maxValue = playerHealth.MaxHealth;
        bossHealthBar.maxValue = bossHealth.MaxHealth;
    }

    void Update()
    {
        UpdatePlayerHealth();
        UpdateBossHealth();
    }

    void UpdatePlayerHealth()
    {
        // Update the player's health bar.
        playerHealthBar.value = playerHealth.CurrentHealth;

        playerHealthText.text =
            Mathf.CeilToInt(playerHealth.CurrentHealth) + " / " +
            Mathf.CeilToInt(playerHealth.MaxHealth);
    }

    void UpdateBossHealth()
    {
        // Update the boss's health bar.
        bossHealthBar.value = bossHealth.CurrentHealth;

        bossHealthText.text =
            Mathf.CeilToInt(bossHealth.CurrentHealth) + " / " +
            Mathf.CeilToInt(bossHealth.MaxHealth);
    }
}