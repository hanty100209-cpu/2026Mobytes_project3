using System.Collections;
using UnityEngine;
using _JHY.Scripts;
using _00_Members._JJB.Script;

public class Vol_Skill1_HTY : MonoBehaviour, IUseSkill_HTY
{
    [Header("불타는 필드 설정")]
    [SerializeField] private float _damageTime = 10f;
    [SerializeField] private float _damageAmount = 20f;

    private Coroutine _activeSkill;

    public void UseSkill()
    {
        if (_activeSkill != null)
        {
            StopCoroutine(_activeSkill);
        }

        _activeSkill = StartCoroutine(CoVolcanicFieldRoutine());
    }

    private IEnumerator CoVolcanicFieldRoutine()
    {
        StartCoroutine(CoDamageRoutine());

        yield return null;
    }

    private IEnumerator CoDamageRoutine()
    {
        
        WaitForSeconds wait = new WaitForSeconds(_damageTime);
        while (true)
        {
            yield return wait;
            Debug.Log("대지가 불타오릅니다");
            JHY_HealthModule[] enemies = FindObjectsByType<JHY_HealthModule>(FindObjectsSortMode.None);
            foreach (var enemyHealth in enemies)
            {
                if(enemyHealth.gameObject.TryGetComponent(out JJBTowerHealthBarUI tower))
                {
                    continue;
                }

                if (enemyHealth != null && !enemyHealth.IsDead)
                {
                    MapSkillVfx_KBG.Hit(enemyHealth.transform.position);
                    enemyHealth.GetDamage(gameObject, Mathf.RoundToInt(_damageAmount));
                }
            }
        }
    }

    private void OnDisable()
    {
        StopAllCoroutines();
    }
}