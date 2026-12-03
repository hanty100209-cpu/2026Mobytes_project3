using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using UnityEngine;
using UnitData = _00_Members._KTH._02_Scripts.Data.UnitDataSO;

namespace _00_Members._KTH._02_Scripts.Units
{
    public class Unit : MonoBehaviour
    {
        public UnitData Data { get; private set; }
        public UnitAttackBase AttackCompo { get; protected set; }
        public AgentRenderer RendererCompo { get; protected set; }

        public Vector3 FootPosition => RendererCompo != null ? RendererCompo.transform.position : transform.position;

        public Vector3 CenterPosition
        {
            get
            {
                if (RendererCompo == null) return transform.position;

                foreach (var sr in RendererCompo.GetComponentsInChildren<SpriteRenderer>())
                {
                    if (sr.enabled && sr.sprite != null)
                        return sr.bounds.center;
                }
                return RendererCompo.transform.position;
            }
        }
        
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

            Data = data;
            RendererCompo.Init(data.Visual.Prefab, spriteRenderer, data.Visual.VisualSprite);
            AttackCompo.Initialize(data, this);
            return true;
        }
    }
}
