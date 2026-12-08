using UnityEngine;

public class BossStateMachine : MonoBehaviour
{
    public enum BossState
    {
        Idle,
        Pursue,
        MechanicalSmash,
        PlasmaCannon,
        GroundShockwave,
        Recovery,
        Dead
    }

    [Header("Current State")]
    [SerializeField] BossState currentState = BossState.Idle;

    [Header("Player")]
    [SerializeField] Transform player;
    [SerializeField] float detectionRange = 25f;

    [Header("Boss Components")]
    [SerializeField] BossHealth bossHealth;
    [SerializeField] BossMovement bossMovement;
    [SerializeField] BossSmashAttack smashAttack;
    [SerializeField] BossPlasmaAttack plasmaAttack;
    [SerializeField] BossShockwaveAttack shockwaveAttack;
    [SerializeField] BossCoreExposure coreExposure;

    public BossState CurrentState => currentState;

    void Start()
    {
        SetCombatEnabled(false);
    }

    void Update()
    {
        // Stop everything when the boss dies.
        if (bossHealth.IsDead)
        {
            if (currentState != BossState.Dead)
            {
                ChangeState(BossState.Dead);
                StopBoss();
            }

            return;
        }

        if (player == null)
            return;

        float distance = Vector3.Distance(
            transform.position,
            player.position
        );

        // Wait until the player enters detection range.
        if (currentState == BossState.Idle)
        {
            if (distance <= detectionRange)
            {
                SetCombatEnabled(true);
                ChangeState(BossState.Pursue);
            }

            return;
        }

        // Determine the boss's current behavior.
        if (coreExposure.IsExposed)
        {
            ChangeState(BossState.Recovery);
        }
        else if (smashAttack.IsAttacking)
        {
            ChangeState(BossState.MechanicalSmash);
        }
        else if (plasmaAttack.IsAttacking)
        {
            ChangeState(BossState.PlasmaCannon);
        }
        else if (shockwaveAttack.IsAttacking)
        {
            ChangeState(BossState.GroundShockwave);
        }
        else
        {
            ChangeState(BossState.Pursue);
        }
    }

    void ChangeState(BossState newState)
    {
        if (currentState == newState)
            return;

        currentState = newState;

        Debug.Log("Boss State: " + currentState);
    }

    void SetCombatEnabled(bool value)
    {
        bossMovement.enabled = value;
        smashAttack.enabled = value;
        plasmaAttack.enabled = value;
        shockwaveAttack.enabled = value;
    }

    void StopBoss()
    {
        // Stop any attacks currently in progress.
        smashAttack.StopAllCoroutines();
        plasmaAttack.StopAllCoroutines();
        shockwaveAttack.StopAllCoroutines();
        coreExposure.StopAllCoroutines();

        SetCombatEnabled(false);

        coreExposure.ResetCore();

        // Remove the boss from the arena.
        gameObject.SetActive(false);

        Debug.Log("TITAN-09 defeated!");
    }
}
