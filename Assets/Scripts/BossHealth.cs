using UnityEngine;

public class BossHealth : MonoBehaviour
{
    [Header("Boss Health")]
    [SerializeField] float maxHealth = 1000f;

    [Header("Damage Settings")]
    [SerializeField] float normalDamageMultiplier = 0.1f;
    [SerializeField] float weakPointDamageMultiplier = 2f;

    float currentHealth;
    bool coreExposed;
    bool isDead;

    public float CurrentHealth => currentHealth;
    public float MaxHealth => maxHealth;
    public bool CoreExposed => coreExposed;
    public bool IsDead => isDead;

    void Start()
    {
        currentHealth = maxHealth;
        coreExposed = false;
    }

    public void SetCoreExposed(bool exposed)
    {
        coreExposed = exposed;
    }

    public void TakeDamage(float damage, bool hitWeakPoint)
    {
        if (isDead)
            return;

        if (hitWeakPoint && coreExposed)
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
        isDead = true;

        Debug.Log("TITAN-09 has been defeated!");
    }
}
