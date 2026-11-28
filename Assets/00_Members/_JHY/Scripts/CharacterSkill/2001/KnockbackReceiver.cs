using UnityEngine;

// 예전 넉백 컴포넌트. 지금은 EnemyStatusReceiver가 넉백을 처리한다.
// (이 컴포넌트가 붙어 있는 프리팹이 있어도 동작하도록 남겨 둠)
public class KnockbackReceiver : MonoBehaviour
{
    public void Knockback(Vector2 dir, float distance, float duration)
    {
        var status = GetComponent<EnemyStatusReceiver>();
        if (status == null) status = gameObject.AddComponent<EnemyStatusReceiver>();

        status.Knockback(dir, distance, duration);
    }
}
