using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using _JHY.Scripts;
using _00_Members._JJB.Script;

public class Vol_Skill2_HTY : MonoBehaviour,IUseSkill_HTY
{
    [Header("파이어 볼 설정")]
    [SerializeField] private float _fireballSpanwTiem = 5f;
    [SerializeField] private int _damage = 10;
    [SerializeField] private int _fireCount = 2;
    [SerializeField] private FireballProjectile_HTY _fireballPrefab;
    [SerializeField] private SpriteRenderer _coreSrCompo;
    [SerializeField] private Sprite _fireIcon;

    private Sprite _originalSprite;
    private Coroutine _activeCoroutine;
    private bool _isActivated = false;

    private void Awake()
    {
        if (_coreSrCompo != null)
        {
            _originalSprite = _coreSrCompo.sprite;
        }
    }

    public void UseSkill()
    {
        if (_isActivated) return;

        if (_activeCoroutine != null)
        {
            StopCoroutine(_activeCoroutine);
        }

        _activeCoroutine = StartCoroutine(CoFireballRoutine());
    }

    private IEnumerator CoFireballRoutine()
    {
        Debug.Log("스킬 사용됨");
        _isActivated = true;
        _coreSrCompo.sprite = _fireIcon;

        WaitForSeconds wait = new(_fireballSpanwTiem);

        while (_isActivated)
        {
            yield return wait;
            SearchAndFire();
        }
    }

    private void SearchAndFire()
    {
        JHY_HealthModule[] enemys = FindObjectsByType<JHY_HealthModule>(FindObjectsSortMode.None);
        if (enemys == null || enemys.Length == 0) return;
        List<JHY_HealthModule> sortedEnemies = new List<JHY_HealthModule>(enemys);
        foreach(var enemy in sortedEnemies)
        {
            if(enemy.gameObject.TryGetComponent(out JJBTowerHealthBarUI tower))
            {
                sortedEnemies.Remove(enemy);
                break;
            }
        }
        sortedEnemies.RemoveAll(e => e.IsDead);

        if (sortedEnemies.Count == 0) return;
        sortedEnemies.Sort((a, b) =>
        {
            float distA = Vector3.SqrMagnitude(a.transform.position - transform.position);
            float distB = Vector3.SqrMagnitude(b.transform.position - transform.position);
            return distA.CompareTo(distB);
        });
        int targetCount = Mathf.Min(_fireCount, sortedEnemies.Count);

        for (int i = 0; i < targetCount; i++)
        {
            JHY_HealthModule target = sortedEnemies[i];
            if (target != null && _fireballPrefab != null)
            {
                FireballProjectile_HTY fireball = Instantiate(_fireballPrefab, transform.position, Quaternion.identity);
                fireball.Init(gameObject, target, _damage);
            }
        }
    }
    public void DeactivateSkill()
    {
        if (!_isActivated) return;

        if (_activeCoroutine != null)
        {
            StopCoroutine(_activeCoroutine);
            _activeCoroutine = null;
        }
        if (_coreSrCompo != null)
        {
            _coreSrCompo.sprite = _originalSprite;
        }

        _isActivated = false;
    }
}