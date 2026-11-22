using UnityEngine;

public class PlayerProjectile : MonoBehaviour
{
    [SerializeField] float speed = 30f;
    [SerializeField] float damage = 20f;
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
        BossWeakPoint weakPoint =
            collision.collider.GetComponentInParent<BossWeakPoint>();

        if (weakPoint != null)
        {
            weakPoint.HitWeakPoint(damage);
        }
        else
        {
            BossHealth boss =
                collision.collider.GetComponentInParent<BossHealth>();

            if (boss != null)
            {
                boss.TakeDamage(damage, false);
            }
        }

        Destroy(gameObject);
    }
}
