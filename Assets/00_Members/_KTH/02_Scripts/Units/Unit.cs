using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

namespace _00_Members._KTH._02_Scripts.Units
{
    public abstract class Unit : MonoBehaviour
    {
        public UnitAttackBase AttackCompo { get; protected set; }
        public AgentRenderer RendererCompo { get; protected set; }
        
        public bool Initialize(UnitData data)
        {
            if (data == null)
            {
                Debug.LogError("UnitDataSO가 연결되지 않았습니다.", this);
                return false;
            }

            AttackCompo = GetComponentInChildren<UnitAttackBase>();
            RendererCompo = GetComponentInChildren<AgentRenderer>();
            SpriteRenderer spriteRenderer = GetComponentInChildren<SpriteRenderer>();
            if (AttackCompo == null || RendererCompo == null || spriteRenderer == null)
            {
                Debug.LogError("유닛 프리팹에 공격 또는 렌더링 컴포넌트가 누락됐습니다.", this);
                return false;
            }

            RendererCompo.Init(data.Visual.Prefab, spriteRenderer, data.Visual.VisualSprite);
            AttackCompo.Initialize(data, this);
            return true;
        }
    }
}
