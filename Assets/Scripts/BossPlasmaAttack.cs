using System.Collections;
using UnityEngine;

public class BossPlasmaAttack : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] Transform player;

    [Header("Attack Settings")]
    [SerializeField] float minimumRange = 6f;
    [SerializeField] float maximumRange = 20f;
    [SerializeField] float chargeTime = 1.5f;
    [SerializeField] float attackCooldown = 4f;

    [Header("Projectile")]
    [SerializeField] GameObject plasmaPrefab;
    [SerializeField] Transform firePoint;

    [Header("Boss Components")]
    [SerializeField] BossMovement bossMovement;
    [SerializeField] BossSmashAttack smashAttack;
    [SerializeField] BossCoreExposure coreExposure;

    bool isAttacking;
    float nextAttackTime;
    public bool IsAttacking => isAttacking;

    void Update()
    {
        if (player == null || isAttacking)
            return;

        if (smashAttack.IsAttacking)
            return;

        Vector3 difference = player.position - transform.position;
        difference.y = 0f;

        float distance = difference.magnitude;

        if (distance >= minimumRange &&
            distance <= maximumRange &&
            Time.time >= nextAttackTime)
        {
            StartCoroutine(PerformPlasmaAttack());
        }
    }

    IEnumerator PerformPlasmaAttack()
    {
        isAttacking = true;

        // Stop movement and prevent melee attacks.
        bossMovement.enabled = false;
        smashAttack.enabled = false;

        Debug.Log("TITAN-09 is charging Plasma Cannon!");

        // Give the player time to prepare.
        yield return new WaitForSeconds(chargeTime);

        // Aim toward the player's current position.
        Vector3 targetPosition =
            player.position + Vector3.up * 0.5f;

        Vector3 direction =
            (targetPosition - firePoint.position).normalized;

        GameObject projectile = Instantiate(
            plasmaPrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        // Prevent the projectile from hitting the boss.
        Collider projectileCollider =
            projectile.GetComponent<Collider>();

        Collider[] bossColliders =
            GetComponentsInChildren<Collider>();

        foreach (Collider bossCollider in bossColliders)
        {
            Physics.IgnoreCollision(
                projectileCollider,
                bossCollider
            );
        }

        PlasmaProjectile plasma =
            projectile.GetComponent<PlasmaProjectile>();

        plasma.Launch(direction);

        Debug.Log("TITAN-09 fired Plasma Cannon!");
        yield return StartCoroutine(coreExposure.ExposeCore());

        nextAttackTime = Time.time + attackCooldown;

        // Allow movement and melee attacks again.
        bossMovement.enabled = true;
        smashAttack.enabled = true;

        isAttacking = false;
    }
}
