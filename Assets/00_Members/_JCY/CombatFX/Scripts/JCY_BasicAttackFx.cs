using System;
using System.Collections.Generic;
using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// 원거리 캐릭터 평타 연출을 재생하는 곳 (총구 섬광 -> 발사체 -> 적 피격).
    /// 아직 전투 로직에는 연결하지 않았다. 연결할 때는 공격 애니메이션의 발사 시점에 Fire 를 부르면 된다.
    /// </summary>
    public class JCY_BasicAttackFx : MonoBehaviour
    {
        [Header("머티리얼")]
        [SerializeField] private Material projectileMaterial;
        [SerializeField] private Material muzzleFlashMaterial;

        [Header("그리기 순서")]
        [SerializeField] private string sortingLayerName = "Default";
        [SerializeField] private int sortingOrder = 100;

        [Header("선택")]
        [Tooltip("맞는 순간 화면을 살짝 떨게 할 대상 (비워도 됨)")]
        [SerializeField] private JCY_ScreenKick screenKick;

        private readonly List<JCY_ProjectileFx> _projectiles = new List<JCY_ProjectileFx>();
        private readonly List<JCY_MuzzleFlashFx> _flashes = new List<JCY_MuzzleFlashFx>();

        /// <summary>발사체가 적에게 닿을 때. (unitId, 맞은 적)</summary>
        public event Action<int, JCY_HitFlashFx> OnHit;

        /// <summary>캐릭터 발밑 위치에서 무기 끝 위치를 구한다.</summary>
        public static Vector3 MuzzleOf(int unitId, Vector3 casterFeet, bool facingRight = true)
        {
            if (!JCY_CombatFxPalette.TryGetBasicShot(unitId, out var style)) return casterFeet;
            var offset = style.MuzzleOffsetPx / JCY_CombatFxPalette.FxPixelsPerUnit;
            if (!facingRight) offset.x = -offset.x;
            return casterFeet + (Vector3)offset;
        }

        /// <summary>비행 시간: 거리에 비례, 0.16 ~ 0.3초.</summary>
        public static float TravelTime(Vector3 from, Vector3 to)
        {
            float distancePx = Vector2.Distance(from, to) * JCY_CombatFxPalette.FxPixelsPerUnit;
            return Mathf.Clamp(distancePx * 0.00155f, 0.16f, 0.3f);
        }

        /// <summary>
        /// 평타 한 발을 쏜다. 반환값은 맞을 때까지 걸리는 시간(초). 평타가 발사체가 아닌 캐릭터면 -1.
        /// </summary>
        /// <param name="target">맞을 적. 없으면 hitPoint 까지만 날아간다.</param>
        /// <param name="hitPoint">발사체가 닿을 위치. 비우면 target.HitPoint 를 쓴다.</param>
        public float Fire(int unitId, Vector3 muzzle, JCY_HitFlashFx target, Vector3? hitPoint = null)
        {
            if (!JCY_CombatFxPalette.TryGetBasicShot(unitId, out var style))
            {
                Debug.LogWarning($"[{nameof(JCY_BasicAttackFx)}] 평타가 발사체가 아닌 캐릭터예요: {unitId}", this);
                return -1f;
            }
            if (target == null && hitPoint == null) return -1f;

            var end = hitPoint ?? target.HitPoint(muzzle);
            end.z = muzzle.z;
            float travel = TravelTime(muzzle, end);

            GetFlash().Play(muzzle, style.Tone);
            GetProjectile().Launch(muzzle, end, style, travel, () =>
            {
                if (target != null)
                {
                    float side = Mathf.Sign(target.transform.position.x - muzzle.x);
                    // 평타 피격: 흰색, 원형으로 퍼지는 빛 띠, 세기 1
                    target.Play(Color.white, Vector2.zero, 1f, new Vector2(side, 0f));
                }
                if (screenKick != null) screenKick.Kick();
                OnHit?.Invoke(unitId, target);
            });
            return travel;
        }

        /// <summary>날고 있는 연출을 모두 끈다.</summary>
        public void StopAll()
        {
            foreach (var p in _projectiles) if (p != null) p.Cancel();
            foreach (var f in _flashes) if (f != null) f.gameObject.SetActive(false);
        }

        private JCY_ProjectileFx GetProjectile()
        {
            foreach (var p in _projectiles)
                if (p != null && !p.IsFlying) return p;

            var meshRenderer = JCY_FxQuad.Create("Projectile", transform, projectileMaterial, sortingLayerName, sortingOrder);
            var fx = meshRenderer.gameObject.AddComponent<JCY_ProjectileFx>();
            fx.Init(meshRenderer);
            _projectiles.Add(fx);
            return fx;
        }

        private JCY_MuzzleFlashFx GetFlash()
        {
            foreach (var f in _flashes)
                if (f != null && !f.IsPlaying) return f;

            var meshRenderer = JCY_FxQuad.Create("MuzzleFlash", transform, muzzleFlashMaterial, sortingLayerName, sortingOrder + 1);
            var fx = meshRenderer.gameObject.AddComponent<JCY_MuzzleFlashFx>();
            fx.Init(meshRenderer);
            _flashes.Add(fx);
            return fx;
        }
    }
}
