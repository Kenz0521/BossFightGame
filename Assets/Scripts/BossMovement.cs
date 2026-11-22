using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    [Header("Player")]
    [SerializeField] Transform player;

    [Header("Movement")]
    [SerializeField] float moveSpeed = 2f;
    [SerializeField] float stoppingDistance = 5f;
    [SerializeField] float rotationSpeed = 5f;

    void Update()
    {
        if (player == null)
        {
            return;
        }

        FollowPlayer();
    }

    void FollowPlayer()
    {
        // Find the direction toward the player.
        Vector3 direction = player.position - transform.position;

        // Keep the boss upright.
        direction.y = 0f;

        float distance = direction.magnitude;

        // Turn toward the player.
        if (direction.sqrMagnitude > 0.001f)
        {
            Quaternion targetRotation =
                Quaternion.LookRotation(direction);

            transform.rotation = Quaternion.Slerp(
                transform.rotation,
                targetRotation,
                rotationSpeed * Time.deltaTime
            );
        }

        // Move closer until the boss reaches attack range.
        if (distance > stoppingDistance)
        {
            transform.position +=
                direction.normalized * moveSpeed * Time.deltaTime;
        }
    }
}
