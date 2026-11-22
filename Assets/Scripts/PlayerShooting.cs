using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShooting : MonoBehaviour
{
    [Header("Shooting")]
    [SerializeField] GameObject projectilePrefab;
    [SerializeField] Transform firePoint;
    [SerializeField] float fireRate = 0.3f;

    [Header("Camera")]
    [SerializeField] Camera playerCamera;

    PlayerInput playerInput;
    InputAction shootAction;

    float nextFireTime;

    void Awake()
    {
        playerInput = GetComponent<PlayerInput>();

        shootAction = playerInput.actions.FindAction("Shoot");
    }

    void Update()
    {
        if (shootAction.IsPressed() && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + fireRate;
        }
    }

    void Shoot()
    {
        Vector3 direction = playerCamera.transform.forward;

        GameObject projectile = Instantiate(
            projectilePrefab,
            firePoint.position,
            Quaternion.LookRotation(direction)
        );

        PlayerProjectile projectileScript =
            projectile.GetComponent<PlayerProjectile>();

        projectileScript.Launch(direction);

        Collider[] playerColliders = GetComponentsInChildren<Collider>();

        Collider projectileCollider =
            projectile.GetComponent<Collider>();

        foreach (Collider playerCollider in playerColliders)
        {
            Physics.IgnoreCollision(projectileCollider, playerCollider);
        }
    }
}
