using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("Boss Health")]
    [SerializeField] float maxHealth = 500f;

    [Header("Damage Settings")]
    [SerializeField] float normalDamageMultiplier = 0.1f;
    [SerializeField] float weakPointDamageMultiplier = 2f;

    float currentHealth;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;

    void Start()
    {
        currentHealth = maxHealth;
    }

    public void TakeDamage(float damage, bool hitWeakPoint)
    {
        if (hitWeakPoint)
        {
            currentHealth -= damage * weakPointDamageMultiplier;
            Debug.Log("TITAN-09: Weak point hit!");
        }
        else
        {
            currentHealth -= damage * normalDamageMultiplier;
            Debug.Log("TITAN-09: Armor absorbed most of the damage!");
        }

        currentHealth = Mathf.Max(0, currentHealth);

        Debug.Log("Boss Health: " + currentHealth);

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    void Die()
    {
        Debug.Log("TITAN-09 has been defeated!");
    }
}
