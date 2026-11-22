using UnityEngine;

public class BossWeakPoint : MonoBehaviour
{
    public BossHealth bossHealth;

    public void HitWeakPoint(float damage)
    {
        if (bossHealth != null)
        {
            bossHealth.TakeDamage(damage, true);
        }
    }
}
