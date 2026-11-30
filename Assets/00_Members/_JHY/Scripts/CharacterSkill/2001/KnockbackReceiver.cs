using UnityEngine;

public class KnockbackReceiver : MonoBehaviour
{
    public void Knockback(Vector2 dir, float distance, float duration)
    {
        EnemyStatusReceiver status = GetComponent<EnemyStatusReceiver>();

        if (status == null)
            status = gameObject.AddComponent<EnemyStatusReceiver>();

        status.Knockback(dir, distance, duration);
    }
}
