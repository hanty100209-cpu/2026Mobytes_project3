using System.Collections.Generic;
using JCY.CombatFX.Pixel;
using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// 캐릭터 평타·스킬 연출 재생기 (사이트의 도트 연출을 그대로 옮긴 것).
    /// 씬에 하나 두고 Play 를 부르면 된다. 아직 전투 로직에는 연결하지 않았다.
    ///
    /// 그리기 방식: 효과마다 CPU 가 도트(색·빛 버퍼) 를 그리고, JCY_PixelLayer 셰이더가 둘을 합쳐 화면에 올린다.
    /// 적 피격은 JCY_HitFlash 셰이더가 적 스프라이트에 직접 적용된다.
    /// </summary>
    public class JCY_CombatFxPlayer : MonoBehaviour
    {
        public static JCY_CombatFxPlayer Instance { get; private set; }

        [Header("머티리얼")]
        [SerializeField] private Material layerMaterial;
        [Tooltip("적에게 JCY_HitFlashFx 가 없을 때 자동으로 붙이며 쓸 피격 머티리얼")]
        [SerializeField] private Material hitMaterial;

        [Header("그리기 순서")]
        [Tooltip("바닥 쪽 연출 (캐릭터보다 뒤)")]
        [SerializeField] private string backSortingLayer = "Default";
        [SerializeField] private int backOrder = -1;
        [Tooltip("앞쪽 연출 (캐릭터보다 앞)")]
        [SerializeField] private string frontSortingLayer = "Default";
        [SerializeField] private int frontOrder = 100;

        [Header("선택")]
        [SerializeField] private JCY_ScreenKick screenKick;
        [Tooltip("밀치기 스킬에서 적 그림을 연출로 밀어 보일지. 게임에서는 실제 넉백이 따로 있으므로 끄고, 미리보기에서만 켠다.")]
        [SerializeField] private bool applyKnockback;

        private readonly List<JCY_CombatFxInstance> _running = new List<JCY_CombatFxInstance>();

        public bool ApplyKnockback
        {
            get => applyKnockback;
            set => applyKnockback = value;
        }

        public JCY_ScreenKick ScreenKick
        {
            get => screenKick;
            set => screenKick = value;
        }

        /// <summary>코드로 만들 때 설정을 넣는다 (게임 연결용).</summary>
        public void Configure(Material layer, Material hit, string backLayer, int back, string frontLayer, int front)
        {
            layerMaterial = layer;
            hitMaterial = hit;
            backSortingLayer = backLayer;
            backOrder = back;
            frontSortingLayer = frontLayer;
            frontOrder = front;
        }

        private void Awake()
        {
            if (Instance == null) Instance = this;
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
            StopAll();
        }

        /// <summary>
        /// 연출 하나를 재생한다. 반환된 인스턴스의 ReleaseTime / FirstHitTime 으로 데미지 타이밍을 맞출 수 있다.
        /// </summary>
        /// <param name="unitId">캐릭터 id (2001 ~ 2017)</param>
        /// <param name="isSkill">true 면 스킬, false 면 평타</param>
        /// <param name="casterFeet">캐릭터 발밑 위치</param>
        /// <param name="facingRight">캐릭터가 오른쪽을 보는지</param>
        /// <param name="targets">적 (아군 지원 스킬이면 아군). 최소 1명.</param>
        /// <param name="pixelScale">연출 크기 배율. 캐릭터 그림이 2배로 커져 있으면 2.</param>
        public JCY_CombatFxInstance Play(int unitId, bool isSkill, Vector3 casterFeet, bool facingRight, IList<JCY_FxTarget> targets, float pixelScale = 1f)
        {
            if (!JCY_CombatPlan.HasUnit(unitId))
            {
                Debug.LogWarning($"[{nameof(JCY_CombatFxPlayer)}] 연출이 없는 캐릭터예요: {unitId}", this);
                return null;
            }
            if (targets == null || targets.Count == 0) return null;
            if (layerMaterial == null)
            {
                Debug.LogWarning($"[{nameof(JCY_CombatFxPlayer)}] layerMaterial 이 비어 있어요.", this);
                return null;
            }

            var list = new List<JCY_FxTarget>(targets);
            var local = new List<Vector2>(list.Count);
            float facing = facingRight ? 1f : -1f;
            float ppu = JCY_CombatFxPalette.FxPixelsPerUnit / Mathf.Max(0.01f, pixelScale);
            foreach (var target in list)
            {
                var w = target.CurrentFeet;
                local.Add(new Vector2(JCY_CombatPlan.CasterPoint.x + (w.x - casterFeet.x) * ppu * facing,
                    JCY_CombatPlan.CasterPoint.y - (w.y - casterFeet.y) * ppu));
            }

            var plan = JCY_CombatPlan.Create(unitId, isSkill, local);
            var instance = new JCY_CombatFxInstance(plan, casterFeet, facingRight, list, transform, layerMaterial,
                backSortingLayer, backOrder, frontSortingLayer, frontOrder, applyKnockback, screenKick, pixelScale);
            _running.Add(instance);
            instance.Evaluate();
            return instance;
        }

        /// <summary>적 오브젝트에서 피격 셰이더 컴포넌트를 찾고, 없으면 붙인다.</summary>
        public JCY_HitFlashFx HitFlashOf(GameObject enemy)
        {
            if (enemy == null) return null;
            var existing = enemy.GetComponentInChildren<JCY_HitFlashFx>();
            if (existing != null) return existing;
            var sr = enemy.GetComponentInChildren<SpriteRenderer>();
            if (sr == null) return null;
            var fx = sr.gameObject.AddComponent<JCY_HitFlashFx>();
            fx.HitMaterial = hitMaterial;
            return fx;
        }

        public void Stop(JCY_CombatFxInstance instance)
        {
            if (instance == null || !_running.Remove(instance)) return;
            instance.Dispose();
        }

        public void StopAll()
        {
            foreach (var instance in _running) instance.Dispose();
            _running.Clear();
        }

        private void LateUpdate()
        {
            for (int i = _running.Count - 1; i >= 0; i--)
            {
                var instance = _running[i];
                if (!instance.Manual) instance.Time += Time.deltaTime;
                if (!instance.Manual && instance.Finished)
                {
                    instance.Evaluate();
                    instance.Dispose();
                    _running.RemoveAt(i);
                    continue;
                }
                instance.Evaluate();
            }
        }
    }
}
