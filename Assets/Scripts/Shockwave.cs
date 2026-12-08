using UnityEngine;

public class ShockWave : MonoBehaviour
{
    [Header("Shockwave Settings")]
    [SerializeField] float expansionSpeed = 8f;
    [SerializeField] float maxRadius = 12f;
    [SerializeField] float damage = 30f;
    [SerializeField] float jumpHeightRequired = 0.8f;
    [SerializeField] float waveThickness = 0.5f;
    [SerializeField] int segments = 100;

    LineRenderer line;
    Transform player;

    float currentRadius = 0.5f;
    float playerGroundHeight;
    bool hasHitPlayer;

    void Awake()
    {
        line = GetComponent<LineRenderer>();
        line.positionCount = segments;
        line.loop = true;
        line.useWorldSpace = false;
    }

    public void Initialize(Transform target, float groundHeight)
    {
        player = target;
        playerGroundHeight = groundHeight;
    }

    void Update()
    {
        float previousRadius = currentRadius;

        // Expand the shockwave.
        currentRadius += expansionSpeed * Time.deltaTime;

        DrawCircle();
        CheckPlayerHit(previousRadius);

        if (currentRadius >= maxRadius)
        {
            Destroy(gameObject);
        }
    }

    void DrawCircle()
    {
        for (int i = 0; i < segments; i++)
        {
            float angle = i * Mathf.PI * 2f / segments;

            float x = Mathf.Cos(angle) * currentRadius;
            float z = Mathf.Sin(angle) * currentRadius;

            line.SetPosition(i, new Vector3(x, 0f, z));
        }
    }

    void CheckPlayerHit(float previousRadius)
    {
        if (player == null || hasHitPlayer)
            return;

        Vector3 difference = player.position - transform.position;
        difference.y = 0f;

        float distance = difference.magnitude;

        // Check whether the expanding ring reaches the player.
        if (distance >= previousRadius - waveThickness &&
            distance <= currentRadius + waveThickness)
        {
            float jumpHeight =
                player.position.y - playerGroundHeight;

            if (jumpHeight < jumpHeightRequired)
            {
                PlayerHealth health =
                    player.GetComponent<PlayerHealth>();

                if (health != null)
                {
                    health.TakeDamage(damage);

                    Debug.Log("Player hit by Ground Shockwave!");
                }
            }
            else
            {
                Debug.Log("Player jumped over the shockwave!");
            }

            hasHitPlayer = true;
        }
    }
}
