using System.Collections;
using UnityEngine;

public class BossShockwaveAttack : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] Transform player;
    [SerializeField] float playerGroundHeight = 1f;

    [Header("Attack Settings")]
    [SerializeField] float attackRange = 12f;
    [SerializeField] float warningTime = 2f;
    [SerializeField] float attackCooldown = 10f;

    [Header("Prefabs")]
    [SerializeField] GameObject shockwavePrefab;
    [SerializeField] GameObject warningPrefab;

    [Header("Boss Components")]
    [SerializeField] BossMovement bossMovement;
    [SerializeField] BossSmashAttack smashAttack;
    [SerializeField] BossPlasmaAttack plasmaAttack;
    [SerializeField] BossCoreExposure coreExposure;

    bool isAttacking;
    float nextAttackTime;

    public bool IsAttacking => isAttacking;

    void Start()
    {
        nextAttackTime = Time.time + attackCooldown;
    }

    void Update()
    {
        if (player == null || isAttacking)
            return;

        // Prevent overlapping attacks.
        if (smashAttack.IsAttacking || plasmaAttack.IsAttacking)
            return;

        Vector3 difference = player.position - transform.position;
        difference.y = 0f;

        float distance = difference.magnitude;

        if (distance <= attackRange &&
            Time.time >= nextAttackTime)
        {
            StartCoroutine(PerformShockwave());
        }
    }

    IEnumerator PerformShockwave()
    {
        isAttacking = true;

        // Disable movement and other attacks.
        bossMovement.enabled = false;
        smashAttack.enabled = false;
        plasmaAttack.enabled = false;

        Vector3 attackPosition = transform.position;
        attackPosition.y = 0.05f;

        GameObject warning = Instantiate(
            warningPrefab,
            attackPosition,
            Quaternion.identity
        );

        Debug.Log("TITAN-09 is preparing Ground Shockwave!");

        yield return new WaitForSeconds(warningTime);

        Destroy(warning);

        // Spawn the expanding shockwave.
        GameObject wave = Instantiate(
            shockwavePrefab,
            attackPosition,
            Quaternion.identity
        );

        wave.GetComponent<ShockWave>().Initialize(
            player,
            playerGroundHeight
        );

        Debug.Log("TITAN-09 used Ground Shockwave!");

        // Wait until the shockwave finishes.
        while (wave != null)
        {
            yield return null;
        }
        yield return StartCoroutine(coreExposure.ExposeCore());

        nextAttackTime = Time.time + attackCooldown;

        bossMovement.enabled = true;
        smashAttack.enabled = true;
        plasmaAttack.enabled = true;

        isAttacking = false;
    }
}
