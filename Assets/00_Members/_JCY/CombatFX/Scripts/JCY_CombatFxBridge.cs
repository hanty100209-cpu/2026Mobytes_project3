using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Units;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _JHY.Scripts;
using JCY.CombatFX.Pixel;
using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// 게임 전투 코드(UnitAttackBase, SkillDataSO) 와 연출 재생기를 잇는 곳.
    /// 씬에 JCY_CombatFxPlayer 가 없으면 처음 쓸 때 하나 만들어 둔다.
    /// Enabled 를 false 로 두면 예전 이펙트(프리팹)로 돌아간다.
    /// </summary>
    public static class JCY_CombatFxBridge
    {
        /// <summary>새 연출을 쓸지. false 면 예전 이펙트가 그대로 나온다.</summary>
        public static bool Enabled = true;

        private const string ResourceFolder = "JCY_CombatFX/";
        // 게임 그리기 순서: 적 Default 0, 캐릭터 Default 3, 이펙트 프리팹 Agent 레이어.
        private const string BackLayer = "Default";
        private const int BackOrder = -1;
        private const string FrontLayer = "Agent";
        private const int FrontOrder = 30;
        /// <summary>화면 전체 스킬이라도 연출은 가까운 적 이만큼만 그린다 (휴대폰 부담 줄이기).</summary>
        private const int MaxFxTargets = 6;

        private static bool _failed;
        private static bool _quitting;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
        private static void ResetStatics()
        {
            _failed = false;
            _quitting = false;
            Application.quitting -= OnQuit;
            Application.quitting += OnQuit;
        }

        private static void OnQuit() => _quitting = true;

        /// <summary>새 연출이 켜져 있는지 (켜져 있으면 예전 이펙트는 건너뛴다).</summary>
        public static bool IsActive => Player != null;

        /// <summary>이 캐릭터의 연출을 새 방식으로 그리는지.</summary>
        public static bool Handles(Unit caster) => Supports(caster) && IsActive;

        private static JCY_CombatFxPlayer Player
        {
            get
            {
                if (!Enabled || _quitting || !Application.isPlaying) return null;
                var player = JCY_CombatFxPlayer.Instance;
                if (player != null) return player.isActiveAndEnabled ? player : null;
                if (_failed) return null;

                var layer = Resources.Load<Material>(ResourceFolder + "M_JCY_PixelLayer");
                var hit = Resources.Load<Material>(ResourceFolder + "M_JCY_HitFlash");
                if (layer == null || hit == null)
                {
                    _failed = true;
                    Debug.LogWarning("[전투 연출] Resources/JCY_CombatFX 의 머티리얼을 찾지 못해 예전 이펙트를 씁니다.");
                    return null;
                }
                var go = new GameObject("JCY_CombatFxPlayer");
                player = go.AddComponent<JCY_CombatFxPlayer>();
                player.Configure(layer, hit, BackLayer, BackOrder, FrontLayer, FrontOrder);
                return player;
            }
        }

        /// <summary>캐릭터 그림 크기 배율 (게임 캐릭터는 Visual 이 2배라 보통 2).</summary>
        private static float PixelScaleOf(Unit caster)
        {
            if (caster.RendererCompo == null) return 1f;
            foreach (var sr in caster.RendererCompo.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!sr.enabled || sr.sprite == null) continue;
                return Mathf.Abs(sr.transform.lossyScale.y) * 32f / sr.sprite.pixelsPerUnit;
            }
            return 1f;
        }

        private static bool Supports(Unit caster) => caster != null && caster.Data != null && JCY_CombatPlan.HasUnit(caster.Data.ID);

        private static JCY_FxTarget ProjectileTarget(JCY_CombatFxPlayer player, Unit caster,
            JHY_HealthModule enemy, int damage, System.Action<JHY_HealthModule> afterHit = null)
        {
            int version = enemy.SpawnVersion;
            return new JCY_FxTarget(enemy.transform, player.HitFlashOf(enemy.gameObject))
            {
                IsValid = () => enemy != null && enemy.isActiveAndEnabled && !enemy.IsDead && enemy.SpawnVersion == version,
                OnImpact = () =>
                {
                    if (caster == null) return;
                    enemy.GetDamage(caster.gameObject, damage);
                    if (enemy != null && !enemy.IsDead && enemy.SpawnVersion == version)
                        afterHit?.Invoke(enemy);
                }
            };
        }

        /// <summary>평타 연출. 재생했으면 true (예전 이펙트는 건너뛰면 된다).</summary>
        public static bool PlayBasic(Unit caster, JHY_HealthModule target, int damage)
        {
            var player = Player;
            if (player == null || target == null || !Supports(caster)) return false;
            var feet = caster.FootPosition;
            var fxTarget = JCY_CombatPlan.IsRanged(caster.Data.ID)
                ? ProjectileTarget(player, caster, target, damage)
                : new JCY_FxTarget(target.transform, player.HitFlashOf(target.gameObject));
            return player.Play(caster.Data.ID, false, feet, target.transform.position.x >= feet.x, new[] { fxTarget }, PixelScaleOf(caster)) != null;
        }

        /// <summary>적에게 쓰는 스킬 연출. targets 첫 번째가 주 대상.</summary>
        public static bool PlaySkill(Unit caster, IList<JHY_HealthModule> targets,
            System.Func<JHY_HealthModule, int> damage = null, System.Action<JHY_HealthModule> afterHit = null)
        {
            var player = Player;
            if (player == null || targets == null || !Supports(caster)) return false;
            var feet = caster.FootPosition;
            var list = new List<JCY_FxTarget>();
            bool frostBrand = caster.Data.ID == 2012;
            foreach (var t in frostBrand ? targets : Nearest(targets, feet))
            {
                if (t == null || t.IsDead) continue;
                var fxTarget = damage == null
                    ? new JCY_FxTarget(t.transform, player.HitFlashOf(t.gameObject))
                    : ProjectileTarget(player, caster, t, damage(t), afterHit);
                if (frostBrand)
                {
                    int version = t.SpawnVersion;
                    fxTarget.IsValid = () => t != null && t.isActiveAndEnabled && !t.IsDead && t.SpawnVersion == version;
                }
                list.Add(fxTarget);
            }
            if (list.Count == 0) return false;
            bool right = list[0].CurrentFeet.x >= feet.x;
            return player.Play(caster.Data.ID, true, feet, right, list, PixelScaleOf(caster)) != null;
        }

        /// <summary>아군에게 쓰는 지원 스킬 연출 (종, 깃발, 물약, 별).</summary>
        public static bool PlaySupportSkill(Unit caster, IList<UnitAttackBase> allies)
        {
            var player = Player;
            if (player == null || allies == null || !Supports(caster)) return false;
            var feet = caster.FootPosition;
            var list = new List<JCY_FxTarget>();
            foreach (var ally in allies)
            {
                if (ally == null) continue;
                var t = ally.Owner != null && ally.Owner.RendererCompo != null ? ally.Owner.RendererCompo.transform : ally.transform;
                list.Add(new JCY_FxTarget(t));
                if (list.Count >= MaxFxTargets) break;
            }
            if (list.Count == 0) return false;
            bool right = list[0].CurrentFeet.x >= feet.x;
            return player.Play(caster.Data.ID, true, feet, right, list, PixelScaleOf(caster)) != null;
        }

        /// <summary>주 대상은 맨 앞에 두고 MaxFxTargets 명까지.</summary>
        private static List<JHY_HealthModule> Nearest(IList<JHY_HealthModule> targets, Vector3 from)
        {
            var result = new List<JHY_HealthModule>();
            var rest = new List<JHY_HealthModule>();
            for (int i = 0; i < targets.Count; i++)
            {
                var t = targets[i];
                if (t == null || t.IsDead) continue;
                if (result.Count == 0 && i == 0) result.Add(t);
                else if (!rest.Contains(t) && !result.Contains(t)) rest.Add(t);
            }
            // 정해진 순서(연쇄 번개 등)는 지키고, 너무 많을 때만 가까운 순으로 자른다.
            if (result.Count + rest.Count > MaxFxTargets)
                rest.Sort((a, b) => Vector2.Distance(from, a.transform.position).CompareTo(Vector2.Distance(from, b.transform.position)));
            foreach (var t in rest)
            {
                if (result.Count >= MaxFxTargets) break;
                result.Add(t);
            }
            return result;
        }
    }
}
