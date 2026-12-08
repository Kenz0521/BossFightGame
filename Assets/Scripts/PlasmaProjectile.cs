using UnityEngine;

public class PlasmaProjectile : MonoBehaviour
{
    [SerializeField] float speed = 15f;
    [SerializeField] float damage = 15f;
    [SerializeField] float lifetime = 5f;

    Rigidbody rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    public void Launch(Vector3 direction)
    {
        rb.linearVelocity = direction.normalized * speed;

        Destroy(gameObject, lifetime);
    }

    void OnCollisionEnter(Collision collision)
    {
        PlayerHealth playerHealth =
            collision.collider.GetComponentInParent<PlayerHealth>();

        if (playerHealth != null)
        {
            playerHealth.TakeDamage(damage);

            Debug.Log("Player hit by Plasma Cannon!");
        }

        Destroy(gameObject);
    }
}
