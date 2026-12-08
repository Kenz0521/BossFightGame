using System.Collections;
using UnityEngine;

public class BossSmashAttack : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] Transform player;

    [Header("Attack Settings")]
    [SerializeField] float attackRange = 5f;
    [SerializeField] float attackDamage = 25f;
    [SerializeField] float warningTime = 1.5f;
    [SerializeField] float attackCooldown = 3f;
    [SerializeField] float smashRadius = 2.5f;

    [Header("Effects")]
    [SerializeField] GameObject warningPrefab;

    [Header("Recovery")]
    [SerializeField] BossCoreExposure coreExposure;
    [SerializeField] BossMovement bossMovement;
    [SerializeField] BossPlasmaAttack plasmaAttack;
    [SerializeField] BossShockwaveAttack shockwaveAttack;

    bool isAttacking;
    float nextAttackTime;
    public bool IsAttacking => isAttacking;

    void Update()
    {
        if (player == null || isAttacking)
            return;
        if (plasmaAttack.IsAttacking ||
    shockwaveAttack.IsAttacking)
            return;

        Vector3 difference = player.position - transform.position;
        difference.y = 0f;

        float distance = difference.magnitude;

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            StartCoroutine(PerformSmash());
        }
    }

    IEnumerator PerformSmash()
    {
        isAttacking = true;
        bossMovement.enabled = false;

        // Choose where the attack will land.
        Vector3 attackPosition = player.position;
        attackPosition.y = 0.05f;

        // Display the warning circle.
        GameObject warning = null;

        if (warningPrefab != null)
        {
            warning = Instantiate(
                warningPrefab,
                attackPosition,
                Quaternion.identity
            );
        }

        Debug.Log("TITAN-09 is preparing Mechanical Smash!");

        // Give the player time to dodge.
        yield return new WaitForSeconds(warningTime);

        Debug.Log("TITAN-09 used Mechanical Smash!");

        // Check whether the player is still inside the area.
        Vector3 playerPosition = player.position;
        Vector3 difference = playerPosition - attackPosition;
        difference.y = 0f;

        if (difference.magnitude <= smashRadius)
        {
            PlayerHealth health =
                player.GetComponent<PlayerHealth>();

            if (health != null)
            {
                health.TakeDamage(attackDamage);
            }
        }

        // Remove the warning.
        if (warning != null)
        {
            Destroy(warning);
        }

        // Expose the energy core during recovery.
        yield return StartCoroutine(coreExposure.ExposeCore());

        // Resume normal behavior.
        bossMovement.enabled = true;

        nextAttackTime = Time.time + attackCooldown;
        isAttacking = false;
    }
}
