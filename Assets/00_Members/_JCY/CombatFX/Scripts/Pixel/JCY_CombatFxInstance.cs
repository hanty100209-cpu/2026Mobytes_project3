using System;
using System.Collections.Generic;
using UnityEngine;

namespace JCY.CombatFX.Pixel
{
    /// <summary>연출 대상 하나 (적 또는 아군).</summary>
    public struct JCY_FxTarget
    {
        /// <summary>따라갈 트랜스폼 (발밑). 없으면 Feet 고정.</summary>
        public Transform Transform;
        public Vector3 Feet;
        /// <summary>피격 셰이더를 켤 대상. 아군이거나 필요 없으면 null.</summary>
        public JCY_HitFlashFx Flash;
        public Func<bool> IsValid;
        public Action OnImpact;

        public Vector3 CurrentFeet => Transform != null ? Transform.position : Feet;

        public JCY_FxTarget(Transform transform, JCY_HitFlashFx flash = null)
        {
            IsValid = null;
            OnImpact = null;
            Transform = transform;
            Feet = transform != null ? transform.position : Vector3.zero;
            Flash = flash;
        }

        public JCY_FxTarget(Vector3 feet, JCY_HitFlashFx flash = null)
        {
            IsValid = null;
            OnImpact = null;
            Transform = null;
            Feet = feet;
            Flash = flash;
        }
    }

    /// <summary>
    /// 평타 또는 스킬 연출 한 번. 시간(Time) 을 넣으면 그 순간을 그대로 그린다 (되감기·멈춤 가능).
    /// 모든 그리기는 "캐릭터가 오른쪽을 보는" 지역 좌표에서 하고, 왼쪽을 보면 화면만 뒤집는다.
    /// </summary>
    public class JCY_CombatFxInstance
    {
        private class TileRun
        {
            public JCY_CombatPlan.TileSpec Spec;
            public JCY_TileDef Def;
            public JCY_ITileFx Fx;
            public int Step = -1;
            public TileRun Source;
            public int TargetIndex = -1;
            public JCY_PixelLayerView Back, Front;
        }

        public readonly JCY_CombatPlan Plan;
        public float Time;
        public bool Manual;      // true 면 재생기가 시간을 올리지 않는다 (미리보기 되감기용)
        public bool Finished => Time >= Plan.Duration;

        /// <summary>발사/발동 시점 (공격 시작 기준 초).</summary>
        public float ReleaseTime => Plan.Release;
        /// <summary>첫 적중 시점 (공격 시작 기준 초, 멈칫 전).</summary>
        public float FirstHitTime => Plan.Hits[0].At;

        private readonly Vector3 _casterWorld;
        private readonly float _facing;
        private readonly List<JCY_FxTarget> _targets;
        private readonly Vector2[] _startTargets;
        private readonly bool _applyKnockback;
        private readonly JCY_ScreenKick _kick;
        private readonly JCY_PixelLayerView _back, _front;
        private readonly List<TileRun> _tiles = new List<TileRun>();
        private readonly JCY_Painter _painter = new JCY_Painter();
        private bool _kicked;
        private float _lastTime = -1f;

        private readonly float Ppu; // 연출 픽셀 / 월드 1칸 (기본 64, 캐릭터가 2배면 32)

        internal JCY_CombatFxInstance(JCY_CombatPlan plan, Vector3 casterWorld, bool facingRight, List<JCY_FxTarget> targets,
            Transform parent, Material layerMaterial, string backLayer, int backOrder, string frontLayer, int frontOrder, bool applyKnockback, JCY_ScreenKick kick, float pixelScale = 1f)
        {
            Plan = plan;
            Ppu = JCY_CombatFxPalette.FxPixelsPerUnit / Mathf.Max(0.01f, pixelScale);
            _casterWorld = casterWorld;
            _facing = facingRight ? 1f : -1f;
            _targets = targets;
            _applyKnockback = applyKnockback;
            _kick = kick;
            _startTargets = plan.Targets.ToArray();

            _back = new JCY_PixelLayerView("FxBack", parent, layerMaterial, backLayer, backOrder);
            _front = new JCY_PixelLayerView("FxFront", parent, layerMaterial, frontLayer, frontOrder + 1);
            foreach (var spec in plan.Tiles)
            {
                var run = new TileRun { Spec = spec, Def = spec.Tag == "frost" ? JCY_TileDef.Frost : JCY_TileDef.Slash };
                run.Front = new JCY_PixelLayerView("FxTileFront_" + spec.Tag, parent, layerMaterial, frontLayer, frontOrder);
                if (spec.Tag == "frost") run.Back = new JCY_PixelLayerView("FxTileBack_" + spec.Tag, parent, layerMaterial, backLayer, backOrder + 1);
                _tiles.Add(run);
                if (spec.Tag != "frost") continue;
                run.TargetIndex = 0;
                for (int i = 1; i < targets.Count; i++)
                    _tiles.Add(new TileRun
                    {
                        Spec = spec, Source = run, TargetIndex = i,
                        Front = new JCY_PixelLayerView("FxTileFront_frost", parent, layerMaterial, frontLayer, frontOrder),
                        Back = new JCY_PixelLayerView("FxTileBack_frost", parent, layerMaterial, backLayer, backOrder + 1)
                    });
            }
        }

        // ---------------------------------------------------------------- 좌표 변환

        /// <summary>월드 -> 지역 연출 좌표 (캐릭터 발밑 = (106, 150), y 아래).</summary>
        public Vector2 ToLocal(Vector3 world)
        {
            var c = JCY_CombatPlan.CasterPoint;
            return new Vector2(c.x + (world.x - _casterWorld.x) * Ppu * _facing, c.y - (world.y - _casterWorld.y) * Ppu);
        }

        public Vector3 ToWorld(Vector2 local)
        {
            var c = JCY_CombatPlan.CasterPoint;
            return new Vector3(_casterWorld.x + (local.x - c.x) / Ppu * _facing, _casterWorld.y - (local.y - c.y) / Ppu, _casterWorld.z);
        }

        private Vector2 OffsetToWorld(Vector2 localOffset) => new Vector2(localOffset.x * _facing / Ppu, -localOffset.y / Ppu);

        // ---------------------------------------------------------------- 그리기

        /// <summary>Time 시점을 그린다.</summary>
        public void Evaluate()
        {
            float time = Mathf.Clamp(Time, 0f, Plan.Duration);
            float t = Plan.EffectTime(time);

            for (int i = 0; i < _targets.Count && i < Plan.Targets.Count; i++)
            {
                var target = _targets[i];
                if (target.IsValid?.Invoke() == false) continue;
                Plan.Targets[i] = target.Transform != null ? ToLocal(target.CurrentFeet) : _startTargets[i];
            }

            // 적에게 날아가는 투사체는 적중 전까지만 몸통을 추적한다.
            if (!Plan.Friendly && !Manual)
            {
                for (int i = 0; i < Plan.Shots.Count; i++)
                {
                    if (Plan.Shots[i].Arrived) continue;
                    var hit = Plan.Hits[i];
                    var target = _targets[hit.Target];
                    if (target.Transform == null || target.IsValid?.Invoke() == false) continue;
                    hit.End = Plan.Shots[i].End = target.Flash != null
                        ? ToLocal(target.Flash.Renderer.bounds.center)
                        : Plan.Targets[hit.Target];
                }
            }

            // 화면 흔들림 (첫 적중 순간)
            if (!_kicked && _kick != null && !Plan.Friendly && time >= Plan.Hits[0].At && _lastTime < Plan.Hits[0].At)
            {
                _kicked = true;
                _kick.Kick(Plan.IsSkill ? 2.4f : 1.1f, 0.11f);
            }
            if (time < _lastTime) _kicked = false;
            _lastTime = time;

            var states = new JCY_TargetState[Plan.Targets.Count];
            for (int i = 0; i < states.Length; i++) states[i] = JCY_CombatDraw.TargetState(Plan, i, t);

            ComputeBounds(states, out int ox, out int oy, out int w, out int h);
            bool flip = _facing < 0;

            // 바닥 쪽
            _back.Setup(ox, oy, w, h);
            _back.Frame.Clear();
            JCY_CombatDraw.DrawFieldEffects(_painter.Reset(_back.Frame), Plan, t);
            Present(_back, ox, oy, w, h, flip, 1f);

            // 타일 (뒤 / 앞)
            foreach (var run in _tiles) DrawTile(run, t, flip);

            // 앞쪽 + 상태 이상
            _front.Setup(ox, oy, w, h);
            _front.Frame.Clear();
            var p = _painter.Reset(_front.Frame);
            JCY_CombatDraw.DrawFrontEffects(p, Plan, t);
            for (int i = 0; i < states.Length; i++)
            {
                var pos = _applyKnockback ? states[i].P : Plan.Targets[i];
                JCY_CombatDraw.DrawStatuses(p, pos, states[i].Statuses);
            }
            Present(_front, ox, oy, w, h, flip, 1f);

            ApplyTargets(states);
            if (Manual || Plan.Friendly) return;

            for (int i = 0; i < Plan.Shots.Count; i++)
            {
                if (Plan.Shots[i].Arrived || t < Plan.Hits[i].At) continue;
                Plan.Shots[i].Arrived = true;
                var target = _targets[Plan.Hits[i].Target];
                if (target.IsValid?.Invoke() != false) target.OnImpact?.Invoke();
            }
        }

        private void Present(JCY_PixelLayerView view, float left, float top, float w, float h, bool flip, float alpha)
        {
            // 왼쪽을 볼 때는 지역 좌표의 왼쪽 끝이 월드의 오른쪽 끝이 된다. ToWorld 가 그 뒤집기를 해 주고,
            // 텍스처도 같이 뒤집어 읽는다.
            view.Present(ToWorld, left, top, w, h, flip, alpha);
        }

        private void ComputeBounds(JCY_TargetState[] states, out int ox, out int oy, out int w, out int h)
        {
            var c = Plan.Caster;
            float minX = c.x, maxX = c.x, minY = c.y, maxY = c.y;
            void Include(Vector2 v)
            {
                if (v.x < minX) minX = v.x;
                if (v.x > maxX) maxX = v.x;
                if (v.y < minY) minY = v.y;
                if (v.y > maxY) maxY = v.y;
            }
            Include(Plan.Muzzle);
            foreach (var target in Plan.Targets) Include(target);
            foreach (var s in states) Include(s.P);
            foreach (var hit in Plan.Hits) Include(hit.End);
            if (Plan.Kind == "dawn") Include(new Vector2(c.x + 190, c.y));
            ox = Mathf.FloorToInt(minX - 64);
            oy = Mathf.FloorToInt(minY - 96);
            w = Mathf.CeilToInt(maxX + 72) - ox;
            h = Mathf.CeilToInt(maxY + 40) - oy;
            // 자주 크기가 바뀌지 않도록 32칸 단위로 올림
            w = (w + 31) / 32 * 32;
            h = (h + 31) / 32 * 32;
        }

        private Vector3 FrostFeet(int index)
        {
            var target = _targets[index];
            var feet = ToWorld(Plan.Targets[index]);
            if (target.Flash != null && target.IsValid?.Invoke() != false)
            {
                var bounds = target.Flash.Renderer.bounds;
                feet.x = bounds.center.x;
                feet.y = bounds.min.y;
            }
            return feet;
        }

        private void DrawTile(TileRun run, float t, bool flip)
        {
            var spec = run.Spec;
            float age = (t - spec.At) / spec.Length;
            if (age < 0 || age >= 1)
            {
                run.Front.Hide();
                run.Back?.Hide();
                return;
            }
            if (run.Source != null)
            {
                var offset = FrostFeet(run.TargetIndex) - FrostFeet(0);
                run.Front.ShowCopy(run.Source.Front, offset);
                run.Back.ShowCopy(run.Source.Back, offset);
                return;
            }
            float last = float.IsNaN(spec.Last) ? run.Def.Duration : spec.Last;
            const float stepDuration = 1f / 120f;
            int targetStep = Mathf.FloorToInt(JCY_Px.Mix(spec.First, last, age) / stepDuration + 1e-6f);
            if (run.Fx == null || run.Step > targetStep)
            {
                var palette = JCY_CombatDraw.Colors(Plan.Tone);
                run.Fx = spec.Tag == "frost"
                    ? new JCY_FrostTile(palette, Plan.UnitId)
                    : (JCY_ITileFx)new JCY_SlashTile(palette, Plan.UnitId, spec.Radius);
                run.Step = 0;
            }
            while (run.Step < targetStep)
            {
                run.Fx.Update(stepDuration);
                run.Step++;
            }

            var def = run.Def;
            float alpha = JCY_Px.Clamp((1 - age) * 6);
            var origin = run.TargetIndex < 0 ? new Vector2(spec.X, spec.Y) : ToLocal(FrostFeet(0));
            float left = JCY_Px.Round(origin.x - def.OriginX * spec.Scale), top = JCY_Px.Round(origin.y - def.OriginY * spec.Scale);
            float drawW = JCY_Px.Round(def.W * spec.Scale), drawH = JCY_Px.Round(def.H * spec.Scale);

            if (run.Back != null && run.Fx.HasBack)
            {
                run.Back.Setup(-def.OriginX, -def.OriginY, def.W, def.H);
                run.Back.Frame.Clear();
                var pb = _painter.Reset(run.Back.Frame);
                pb.LightK = spec.Light;
                run.Fx.DrawBack(pb);
                Present(run.Back, left, top, drawW, drawH, flip, alpha);
            }
            run.Front.Setup(-def.OriginX, -def.OriginY, def.W, def.H);
            run.Front.Frame.Clear();
            var pf = _painter.Reset(run.Front.Frame);
            pf.LightK = spec.Light;
            run.Fx.Draw(pf);
            Present(run.Front, left, top, drawW, drawH, flip, alpha);
        }

        private void ApplyTargets(JCY_TargetState[] states)
        {
            var dirSite = JCY_CombatPlan.ContactDirection(Plan.Kind);
            var dirWorld = new Vector2(dirSite.x * _facing, -dirSite.y);
            for (int i = 0; i < states.Length && i < _targets.Count; i++)
            {
                var flash = _targets[i].Flash;
                if (flash == null) continue;
                if (_targets[i].IsValid?.Invoke() == false)
                {
                    flash.ClearExternal(this);
                    continue;
                }
                var s = states[i];
                var target = Plan.Targets[i];
                var offset = new Vector2(JCY_CombatDraw.FlashOffset(Plan, s.Flash), 0);
                if (_applyKnockback) offset += s.P - target;
                bool active = s.HasHit || offset.sqrMagnitude > 0;
                if (!active)
                {
                    flash.SetExternal(this, false, Color.white, Vector2.zero, 0, 0, Vector2.zero);
                    continue;
                }
                Color tint = s.HitTone != null ? ToColor(JCY_CombatDraw.Colors(s.HitTone)[4])
                    : Plan.IsSkill ? ToColor(JCY_CombatDraw.Colors(Plan.Tone)[4]) : Color.white;
                flash.SetExternal(this, true, tint, dirWorld, s.HasHit ? s.HitPhase : 1f, s.HasHit ? Mathf.Min(1f, s.HitStrength) : 0f, OffsetToWorld(offset));
            }
        }

        private static Color ToColor(uint c) => new Color32((byte)(c & 255), (byte)((c >> 8) & 255), (byte)((c >> 16) & 255), 255);

        /// <summary>연출을 끝내고 쿼드를 지운다. 피격 셰이더도 원래대로 돌린다.</summary>
        public void Dispose()
        {
            foreach (var target in _targets)
                if (target.Flash != null) target.Flash.ClearExternal(this);
            _back.Destroy();
            _front.Destroy();
            foreach (var run in _tiles)
            {
                run.Front.Destroy();
                run.Back?.Destroy();
            }
        }
    }
}
