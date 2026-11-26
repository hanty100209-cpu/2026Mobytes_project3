using _JHY.Scripts;
using _KTH._02_Scripts.CoreLib.Feedback;
using UnityEngine;

public class EnemyHitFeedback : MonoBehaviour
{
    private JHY_HealthModule _health;
    private FeedbackPlayer _player;

    private void Awake()
    {
        _health = GetComponent<JHY_HealthModule>();
        _player = GetComponentInChildren<FeedbackPlayer>();
        _health.OnDamaged += _player.PlayAllFeedback;
    }

    private void OnDestroy() => _health.OnDamaged -= _player.PlayAllFeedback;
}
