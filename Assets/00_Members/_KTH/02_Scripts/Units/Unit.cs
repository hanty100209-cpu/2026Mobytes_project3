using System.Collections.Generic;
using System.Linq;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _KTH._02_Scripts.UnitBuff;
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
        public int AbsorbedByproduct { get; private set; }
        public UnitBuffInfo BuffInfo { get; private set; }
        public bool CanAbsorbByproduct => BuffInfo.Required > 0;
        
        private readonly List<ByproductBuff> acquiredBuffs = new();
        private readonly List<ByproductBuff> remainingBuffs = new()
        {
            ByproductBuff.AttackDamage,
            ByproductBuff.AttackRange,
            ByproductBuff.SkillDamage,
            ByproductBuff.AttackSpeed
        };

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
            RendererCompo.SetByproductAura(0);
            AttackCompo.Initialize(data, this);
            BuffInfo = new UnitBuffInfo(Data.LocalizedName, 0, 0, StageCosts[0], acquiredBuffs);
            return true;
        }
        
        private static readonly int[] StageCosts = { 5, 15, 33, 50 };
        private static readonly int MaxByproduct = StageCosts.Sum();

        public int[] GetBuffIds() => acquiredBuffs.Select(buff => (int)buff).ToArray();

        public int AbsorbByproduct(int amount) => AbsorbByproduct(amount, null);

        public int AbsorbByproduct(int amount, int[] savedBuffs)
        {
            if (!CanAbsorbByproduct || amount <= 0) return 0;

            int absorbed = Mathf.Min(amount, MaxByproduct - AbsorbedByproduct);
            AbsorbedByproduct += absorbed;

            int stage = BuffInfo.Stage;
            int progress = BuffInfo.Progress + absorbed;

            while (stage < StageCosts.Length && progress >= StageCosts[stage])
            {
                progress -= StageCosts[stage];
                stage++;

                int index = savedBuffs != null && stage <= savedBuffs.Length
                    ? remainingBuffs.IndexOf((ByproductBuff)savedBuffs[stage - 1]) : -1;
                if (index < 0) index = Random.Range(0, remainingBuffs.Count);
                acquiredBuffs.Add(remainingBuffs[index]);
                remainingBuffs.RemoveAt(index);
            }

            int required = stage < StageCosts.Length ? StageCosts[stage] : 0;
            if (stage != BuffInfo.Stage) RendererCompo.SetByproductAura(stage);
            BuffInfo = new UnitBuffInfo(Data.LocalizedName, stage, progress, required, acquiredBuffs);
            return absorbed;
        }
        
        public float GetByproductBonus(ByproductBuff buff)
        {
            if (!acquiredBuffs.Contains(buff)) return 0f;

            return BuffInfo.Stage switch
            {
                1 => 0.25f,
                2 => 1f / 3f,
                3 => 0.5f,
                4 => 1f,
                _ => 0f
            };
        }
    }
}
