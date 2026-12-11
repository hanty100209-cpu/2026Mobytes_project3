using System;
using System.Collections.Generic;
using UnityEngine;
using static JCY.CombatFX.Pixel.JCY_Px;

namespace JCY.CombatFX.Pixel
{
    /// <summary>대상 한 명의 이 시점 상태 (밀림, 흔들림, 피격 셰이더 값, 상태 이상).</summary>
    public struct JCY_TargetState
    {
        public Vector2 P;          // 밀린 뒤 발밑 위치 (지역 좌표)
        public float Flash;        // 맞는 순간 흔들림 0~1
        public bool HasHit;        // 피격 셰이더를 켤지
        public float HitPhase;
        public float HitStrength;
        public string HitTone;     // 지속 피해 박자일 때 색 이름 (없으면 null)
        public List<StatusState> Statuses;
    }

    public struct StatusState
    {
        public string Key, Tone;
        public float Age, Left, Interval;
    }

    /// <summary>사이트의 그리기 함수들 (drawFieldEffects, drawBolts, drawFrontEffects, drawStatuses …) 을 옮긴 것.</summary>
    public static class JCY_CombatDraw
    {
        public const float HitLength = 0.16f;
        public static readonly uint CoreWhite = Hex("#fff7de");

        private static readonly Dictionary<string, uint[]> ColorCache = new Dictionary<string, uint[]>();

        public static uint[] Colors(string tone)
        {
            if (!ColorCache.TryGetValue(tone, out var ramp))
            {
                ramp = JCY_Px.Ramp(JCY_CombatFxPalette.HexRamp(tone));
                ColorCache[tone] = ramp;
            }
            return ramp;
        }

        private static Vector2 Pt(float x, float y) => new Vector2(x, y);

        // ---------------------------------------------------------------- 대상 상태

        public static JCY_TargetState TargetState(JCY_CombatPlan plan, int targetIndex, float t)
        {
            var target = plan.Targets[targetIndex];
            var state = new JCY_TargetState { Statuses = new List<StatusState>() };
            float flash = 0, push = 0;
            foreach (var ev in plan.Hits)
            {
                if (ev.Target != targetIndex || t < ev.At) continue;
                float age = t - ev.At;
                if (ev.Damaging) flash = Mathf.Max(flash, Fade(age, 0.125f) * ev.Strength);
                if (!plan.Friendly && age < HitLength)
                {
                    state.HasHit = true;
                    state.HitPhase = age / HitLength;
                    state.HitStrength = ev.Strength;
                    state.HitTone = null;
                }
                if (ev.Push > 0) push = ev.Push * (1 - Pow(Fade(age, 0.19f), 3));
                foreach (var status in ev.Statuses)
                {
                    if (age >= status.Length) continue;
                    state.Statuses.Add(new StatusState { Key = status.Key, Tone = status.Tone, Age = age, Left = status.Length - age, Interval = status.Interval });
                    if (status.Interval > 0 && age >= status.Interval)
                    {
                        float beat = age % status.Interval;
                        flash = Mathf.Max(flash, Fade(beat, 0.11f) * 0.60f);
                        if (!state.HasHit && beat < HitLength)
                        {
                            state.HasHit = true;
                            state.HitPhase = beat / HitLength;
                            state.HitStrength = 0.57f;
                            state.HitTone = status.Tone;
                        }
                    }
                }
            }
            float dx = target.x - plan.Caster.x, dy = target.y - plan.Caster.y;
            float distance = Hypot(dx, dy);
            if (distance == 0) distance = 1;
            state.P = new Vector2(Round(target.x + dx / distance * push), Round(target.y + dy / distance * push * 0.55f));
            state.Flash = Clamp(flash);
            return state;
        }

        /// <summary>맞는 순간 앞으로 밀리는 칸 수 (사이트 drawDummy).</summary>
        public static int FlashOffset(JCY_CombatPlan plan, float flash)
        {
            bool heavy = plan.IsSkill && (plan.Kind == "cleave" || plan.Kind == "guard" || plan.Kind == "lance");
            return Round(flash * (heavy ? 7 : 4));
        }

        // ---------------------------------------------------------------- 작은 그리기 도구

        private static void Burst(JCY_Painter p, float x, float y, float age, uint[] ramp, int amount, int seed, float lifespan = 0.32f, float length = 23)
        {
            if (age < 0 || age >= lifespan) return;
            float q = age / lifespan, a = 1 - q;
            for (int i = 0; i < amount; i++)
            {
                float angle = Rnd(seed + i * 13) * TAU, radius = Mix(0.28f, 1.05f, Rnd(seed + i * 13 + 5)) * length;
                float dx = Cos(angle), dy = Sin(angle) * 0.61f;
                float d = radius * (1 - (1 - q) * (1 - q));
                float sx = x + dx * d, sy = y + dy * d + q * q * 6;
                p.Line(sx - dx * (2 + 4 * a), sy - dy * (2 + 4 * a), sx, sy, ramp[i % 3 + 3], a);
                if (q < 0.53f && i % 3 == 0) p.Px(sx, sy, ramp[6]);
            }
        }

        private static void Lens(JCY_Painter p, float x, float y, float age, uint[] ramp, float size = 10)
        {
            if (age < 0 || age > 0.31f) return;
            float q = Progress(age, 0.31f), alpha = (1 - q) * 0.8f;
            p.Glow(x, y, size * 2, ramp[4], alpha * 0.43f);
            JCY_PixelShapes.Sparkle(p, x, y, size * (1 - q), ramp[5], ramp[6], alpha);
        }

        private static void Ribbon(JCY_Painter p, float x0, float y0, float x1, float y1, float age, uint[] ramp, bool heavy = false)
        {
            float length = heavy ? 0.29f : 0.17f;
            if (age < 0 || age >= length) return;
            float q = Progress(age, length), tail = Clamp((q - 0.16f) / 0.82f);
            float head = Clamp(age / 0.037f), alpha = (1 - q) * (1 - q);
            float dx = x1 - x0, dy = y1 - y0, norm = Hypot(dx, dy);
            if (norm == 0) norm = 1;
            float sx = -dy / norm, sy = dx / norm, thick = (heavy ? 7 : 4) * alpha + 1;
            var a = Pt(x0 + dx * tail, y0 + dy * tail);
            var b = Pt(x0 + dx * head, y0 + dy * head);
            p.Poly(new[]
            {
                a,
                Pt(Mix(a.x, b.x, 0.62f) + sx * thick, Mix(a.y, b.y, 0.62f) + sy * thick),
                b,
                Pt(Mix(a.x, b.x, 0.58f) - sx * thick * 0.62f, Mix(a.y, b.y, 0.58f) - sy * thick * 0.62f)
            }, ramp[2], alpha);
            p.Line(a.x, a.y, b.x, b.y, ramp[5], Mathf.Min(1, alpha * 1.4f));
            if (q < 0.44f) p.Line(Mix(a.x, b.x, 0.68f), Mix(a.y, b.y, 0.68f), b.x, b.y, ramp[6], alpha);
            p.GlowLine(b.x - dx * 0.24f, b.y - dy * 0.24f, b.x, b.y, 5, ramp[4], alpha * 0.25f);
        }

        private static void Wave(JCY_Painter p, float x, float y, float age, uint[] ramp, float range = 34, float alpha = 1)
        {
            if (age < 0 || age >= 0.46f) return;
            float q = Progress(age, 0.46f);
            JCY_PixelShapes.Band(p, x, y, 3 + range * (1 - (1 - q) * (1 - q)), 0.30f, 1.7f * (1 - q) + 0.4f, (1 - q) * alpha, ramp);
        }

        private static void Lightning(JCY_Painter p, Vector2 a, Vector2 b, float age, uint[] ramp, int seed, float strength)
        {
            if (age < -0.04f || age >= 0.27f) return;
            float q = Progress(Mathf.Max(0, age), 0.27f);
            bool peak = age >= -0.005f && age < 0.072f;
            int flicker = Floor(Mathf.Max(0, age) * 39);
            var points = new Vector2[10];
            for (int i = 0; i < 10; i++)
            {
                float f = i / 9f, j = (i == 0 || i == 9) ? 0 : (Rnd(seed + flicker * 21 + i * 5) - 0.5f) * 9;
                points[i] = Pt(Mix(a.x, b.x, f), Mix(a.y, b.y, f) + j);
            }
            for (int i = 1; i < points.Length; i++)
            {
                float x0 = points[i - 1].x, y0 = points[i - 1].y, x1 = points[i].x, y1 = points[i].y;
                p.Line(x0, y0 + 1, x1, y1 + 1, ramp[3], (1 - q) * strength);
                if (peak && strength > 0.55f) p.Line(x0, y0 - 1, x1, y1 - 1, ramp[4], 0.92f * strength);
                p.Line(x0, y0, x1, y1, q < 0.48f && strength > 0.55f ? ramp[6] : ramp[4], (1 - q * 0.92f) * Sqrt(strength));
                p.GlowLine(x0, y0, x1, y1, peak ? 6 : 3, ramp[4], (peak ? 0.48f : 0.22f) * (1 - q) * strength);
                if (i == 3 || i == 7) p.Line(x1, y1, x1 + 5, y1 + (i == 3 ? -8 : 7), ramp[4], (1 - q) * 0.8f);
            }
        }

        // ---------------------------------------------------------------- 이그니스 평타 칼 궤적

        private static readonly Vector2 IgnisGrip = new Vector2(39, 35);
        private static readonly Vector2 IgnisTip = new Vector2(51, 27.5f);
        private const float IgnisSwingTime = 0.096f;

        private static void IgnisSwingPose(float age, out Vector2 grip, out float angle)
        {
            float q = Progress(age, IgnisSwingTime);
            angle = 1.13f * (1 - (1 - q) * (1 - q));
            grip = Pt(IgnisGrip.x + 1.7f * Sin(q * PI) - 2 * q, IgnisGrip.y + q);
        }

        private static void DrawIgnisTrail(JCY_Painter p, JCY_CombatPlan plan, float age, uint[] ramp)
        {
            if (age <= 0 || age >= IgnisSwingTime + 0.06f) return;
            float w = 64, h = 64, px = 0.46875f, py = 0.703125f;
            float left = Round(plan.Caster.x - w * px * 2), top = Round(plan.Caster.y - h * py * 2);
            float dx = IgnisTip.x - IgnisGrip.x, dy = IgnisTip.y - IgnisGrip.y;
            float newest = Mathf.Min(age, IgnisSwingTime);
            float oldest = Mathf.Max(0, age - 0.06f);

            Vector2 Sample(float at, float scale)
            {
                IgnisSwingPose(at, out var grip, out var angle);
                return Pt(left + 2 * (grip.x + scale * (dx * Cos(angle) - dy * Sin(angle))),
                    top + 2 * (grip.y + scale * (dx * Sin(angle) + dy * Cos(angle))));
            }

            for (int i = 0; i < 8; i++)
            {
                float a = Mix(oldest, newest, i / 8f), b = Mix(oldest, newest, (i + 1) / 8f);
                float strength = Fade(age - (a + b) / 2, 0.06f);
                var outerA = Sample(a, 1.02f);
                var outerB = Sample(b, 1.02f);
                p.Poly(new[] { outerA, outerB, Sample(b, 1.02f - 0.18f * strength), Sample(a, 1.02f - 0.15f * strength) }, ramp[3], strength * 0.82f);
                p.Line(outerA.x, outerA.y, outerB.x, outerB.y, ramp[5], strength * 0.73f);
                p.GlowLine(outerA.x, outerA.y, outerB.x, outerB.y, 4, ramp[4], strength * 0.29f);
            }
        }

        // ---------------------------------------------------------------- 바닥 쪽 (캐릭터 뒤)

        public static void DrawFieldEffects(JCY_Painter p, JCY_CombatPlan plan, float t)
        {
            var c = Colors(plan.Tone);
            float age = t - plan.Release;
            var caster = plan.Caster;
            if (plan.Kind == "ignisSwing") DrawIgnisTrail(p, plan, age, c);
            if (plan.Friendly && plan.Kind != "potion" && plan.Kind != "constellation") Wave(p, caster.x, caster.y - 2, age, c, 29, 0.78f);
            if (plan.Kind == "barrier") Wave(p, caster.x, caster.y - 1, age, c, 42, 0.69f);
            foreach (var hit in plan.Hits)
            {
                var target = plan.Targets[hit.Target];
                float d = t - hit.At;
                if (plan.Kind == "constellation" && d >= 0 && d < 0.91f)
                {
                    float r = 13 + 4 * Progress(d, 0.16f);
                    float a = (1 - Progress(d, 0.91f)) * 0.9f;
                    JCY_PixelShapes.Band(p, target.x, target.y - 1, r, 0.38f, 1.4f, a, Colors("gold"));
                    JCY_PixelShapes.Band(p, target.x, target.y - 1, r * 0.67f, 0.37f, 0.8f, a * 0.75f, Colors("plum"));
                }
                else if (plan.Friendly)
                {
                    Wave(p, target.x, target.y - 1, d, c, plan.Kind == "potion" ? 31 : 24, 0.82f);
                }
                if (plan.Kind == "dawn" || plan.Kind == "barrier") Wave(p, target.x, target.y, d, c, 31, 0.57f);
            }
            if (plan.Kind == "guard" || plan.Kind == "dawn")
            {
                float q = Progress(age, 0.27f);
                if (age >= 0 && age < 0.27f)
                {
                    float reach = plan.Kind == "dawn" ? 140 : 19;
                    JCY_PixelShapes.Band(p, caster.x + 12 + 20 * q, caster.y - 2, 10 + reach * q, 0.38f, 2, Fade(age, 0.27f) * 0.83f, c, a => Cos(a) > 0.17f, true);
                }
            }
        }

        // ---------------------------------------------------------------- 발사체

        private static void DrawBolts(JCY_Painter p, JCY_CombatPlan plan, float t, uint[] c)
        {
            foreach (var shot in plan.Shots)
            {
                float age = t - shot.Start;
                if (age >= 0 && age <= shot.Travel)
                {
                    float q = age / shot.Travel;
                    Vector2 Location(float u) => Pt(Mix(plan.Muzzle.x, shot.End.x, u), Mix(plan.Muzzle.y, shot.End.y, u) - Sin(u * PI) * shot.Arc);
                    var tip = Location(q);
                    var back = Location(Mathf.Max(0, q - 0.085f));
                    float angle = Atan2(tip.y - back.y, tip.x - back.x);
                    float dx = Cos(angle), dy = Sin(angle);
                    var ribbonTail = Location(Mathf.Max(0, q - (plan.IsSkill ? 0.35f : 0.13f)));
                    p.Line(ribbonTail.x, ribbonTail.y, tip.x, tip.y, c[2], plan.IsSkill ? 0.73f : 0.47f);
                    if (shot.Arc > 0)
                    {
                        p.Glow(tip.x, tip.y, 8, c[4], 0.3f);
                        p.Poly(new[] { Pt(tip.x - 4, tip.y - 2), Pt(tip.x - 2, tip.y - 5), Pt(tip.x + 2, tip.y - 4), Pt(tip.x + 4, tip.y + 1), Pt(tip.x + 2, tip.y + 4), Pt(tip.x - 3, tip.y + 4) }, c[3]);
                        p.Line(tip.x - 2, tip.y + 1, tip.x + 1, tip.y + 1, Colors("plum")[4]);
                        p.Line(tip.x - 3, tip.y - 5, tip.x - 1, tip.y - 6, c[6]);
                    }
                    else
                    {
                        Vector2 Along(float offset, float side = 0) => Pt(tip.x + dx * offset - dy * side, tip.y + dy * offset + dx * side);
                        void Vec(Vector2 a, Vector2 b, uint col, float alpha = 1) => p.Line(a.x, a.y, b.x, b.y, col, alpha);
                        string sig = plan.Signature;
                        float baseLength = sig == "volley" || sig == "eclipse" ? (plan.IsSkill ? 19 : 14)
                            : sig == "burst" ? (plan.IsSkill ? 15 : 12) : plan.IsSkill ? 12 : 8;
                        float length = Clamp(age / 0.045f) * baseLength * Sqrt(shot.Strength);
                        if (sig == "volley" || sig == "eclipse")
                        {
                            Vec(Along(-length), Along(0), c[4]);
                            p.Poly(new[] { Along(1), Along(-4, 2), Along(-4, -2) }, c[6]);
                            p.Poly(new[] { Along(-length), Along(-length + 3, -3), Along(-length + 7), Along(-length + 3, 3) }, c[3]);
                            if (plan.IsSkill) Vec(Along(-length * 0.85f, 2), Along(-2, 1), c[5], 0.86f);
                        }
                        else if (sig == "burst")
                        {
                            Vec(Along(-length), Along(0), c[4]);
                            p.Poly(new[] { Along(2), Along(-4, 2), Along(-5, 0), Along(-4, -2) }, c[6]);
                            p.Poly(new[] { Along(-length - 2), Along(-length + 2, -2), Along(-length + 5), Along(-length + 2, 2) }, c[3]);
                            if (plan.IsSkill) Vec(Along(-length - 8, -2), Along(-length - 2, -1), c[3], 0.85f);
                        }
                        else if (sig == "comet")
                        {
                            p.Poly(new[] { Along(3), Along(-2, 4), Along(-length), Along(-3, -4) }, c[4]);
                            p.Poly(new[] { Along(2), Along(-2, 1), Along(-length * 0.8f, 0), Along(-2, -4) }, c[6]);
                        }
                        else
                        {
                            p.Disc(tip.x, tip.y, plan.IsSkill ? 4 : 3, c[4], 1);
                            p.Disc(tip.x + dx, tip.y + dy, plan.IsSkill ? 2.3f : 1.6f, c[6], 1);
                            Vec(Along(-length), Along(-1), c[3], 0.78f);
                        }
                        if (plan.IsSkill) p.Glow(tip.x, tip.y, 8 * Sqrt(shot.Strength), c[4], 0.43f);
                    }
                }
                float flash = t - shot.Start;
                if (flash < 0.10f) Lens(p, plan.Muzzle.x, plan.Muzzle.y, flash * 2.8f, c, plan.IsSkill ? 7 : 4);
            }
        }

        // ---------------------------------------------------------------- 별의 계시

        private static void DrawConstellation(JCY_Painter p, JCY_CombatPlan plan, float t)
        {
            var c = Colors("eclipse");
            var gold = Colors("gold");
            var violet = Colors("plum");
            var source = plan.Muzzle;
            float charge = t - (plan.Release - 0.115f);
            if (charge >= 0 && charge < 0.255f)
            {
                float q = Progress(charge, 0.255f), f = Sin(PI * q);
                p.Glow(source.x, source.y, 13, c[4], f * 0.55f);
                JCY_PixelShapes.Sparkle(p, source.x, source.y, 4 + 5 * f, gold[5], CoreWhite, 0.57f + f * 0.41f);
                for (int i = 0; i < 4; i++)
                {
                    float angle = i * TAU / 4 + charge * 11;
                    float r = 11 - 5 * q;
                    p.Dot(source.x + Cos(angle) * r, source.y + Sin(angle) * r * 0.63f, violet[5], f);
                }
            }

            for (int i = 0; i < plan.Hits.Count; i++)
            {
                var hit = plan.Hits[i];
                var target = plan.Targets[hit.Target];
                float start = plan.Release + i * 0.037f;
                var receive = Pt(target.x, target.y - 30);
                float travel = hit.At - start;
                float from = t - start, arrival = t - hit.At;
                if (from >= 0 && from < travel + 0.19f)
                {
                    float head = Clamp(from / travel);
                    float tail = Clamp((from - 0.17f) / travel);
                    float arc = 21 + i * 12;
                    Vector2 Curve(float q) => Pt(Mix(source.x, receive.x, q), Mix(source.y, receive.y, q) - Sin(PI * q) * arc);
                    var previous = Curve(tail);
                    for (int step = 1; step <= 12; step++)
                    {
                        float v = step / 12f, f = Mix(tail, head, v);
                        var current = Curve(f);
                        float a = (0.27f + 0.66f * v) * Fade(Mathf.Max(0, arrival), 0.19f);
                        p.Line(previous.x, previous.y, current.x, current.y, v > 0.68f ? c[5] : violet[4], a);
                        if (v > 0.66f)
                        {
                            p.Line(previous.x, previous.y + 1, current.x, current.y + 1, c[4], a * 0.75f);
                            p.GlowLine(previous.x, previous.y, current.x, current.y, 5, gold[4], a * 0.24f);
                        }
                        previous = current;
                    }
                    if (head < 1)
                    {
                        var star = Curve(head);
                        p.Glow(star.x, star.y, 10, c[4], 0.49f);
                        JCY_PixelShapes.Sparkle(p, star.x, star.y, 5.5f, gold[5], CoreWhite, 0.95f);
                    }
                }

                if (arrival >= 0 && arrival < 0.93f)
                {
                    float q = Progress(arrival, 0.93f), f = (1 - q) * 0.91f;
                    float x = target.x, y = target.y;
                    p.Glow(x, y - 22, 16, gold[4], f * 0.30f);
                    foreach (float side in new[] { -1f, 1f })
                    {
                        float dx = side * (15 + q * 4);
                        float top = y - 13 - 32 * q;
                        p.Line(x + dx, top + 10 * (1 - q), x + dx, top, gold[4], f * 0.8f);
                        JCY_PixelShapes.Sparkle(p, x + dx, top, 2.2f + 2 * f, c[5], CoreWhite, f);
                    }
                    float lift = Clamp(arrival / 0.32f);
                    float yArrow = y - 13 - lift * 24;
                    p.Polyline(new[] { Pt(x - 21, yArrow + 4), Pt(x - 17, yArrow), Pt(x - 13, yArrow + 4) }, gold[5], f);
                    p.Polyline(new[] { Pt(x - 21, yArrow + 9), Pt(x - 17, yArrow + 5), Pt(x - 13, yArrow + 9) }, c[4], f * 0.78f);
                    float crownY = y - 42 - Sin(q * PI) * 4;
                    JCY_PixelShapes.Sparkle(p, x, crownY, 3 + 4 * f, gold[5], CoreWhite, f);
                }
            }
        }

        // ---------------------------------------------------------------- 앞쪽 (캐릭터 앞)

        public static void DrawFrontEffects(JCY_Painter p, JCY_CombatPlan plan, float t)
        {
            var c = Colors(plan.Tone);
            float age = t - plan.Release;
            var caster = plan.Caster;
            var first = plan.Hits[0];
            if (plan.Kind == "constellation")
            {
                DrawConstellation(p, plan, t);
                return;
            }
            if (plan.Shots.Count > 0) DrawBolts(p, plan, t, c);
            if (plan.Kind == "poke" || plan.Kind == "pierce" || plan.Kind == "venom" || plan.Kind == "lance")
            {
                float behind = plan.Kind == "lance" ? -3 : 0;
                Ribbon(p, caster.x + 20, caster.y - 20 + behind, first.End.x + 3, first.End.y + behind, age, c, plan.IsSkill);
            }
            if (plan.Kind == "chain")
            {
                var from = plan.Muzzle;
                for (int i = 0; i < plan.Hits.Count; i++)
                {
                    var h = plan.Hits[i];
                    Lightning(p, from, h.End, t - h.At, c, plan.UnitId + i * 23, h.Strength);
                    from = h.End;
                }
                Lens(p, plan.Muzzle.x, plan.Muzzle.y, age, c, 8);
            }
            if (plan.Kind == "cleave" || plan.Kind == "lance") Lens(p, caster.x + 17, caster.y - 27, age + 0.08f, c, 7);

            var plum = Colors("plum");
            for (int i = 0; i < plan.Hits.Count; i++)
            {
                var hit = plan.Hits[i];
                var end = hit.End;
                var target = plan.Targets[hit.Target];
                float d = t - hit.At;
                if (plan.Kind == "potion")
                {
                    Burst(p, end.x, end.y, d, plum, 8, plan.UnitId + i * 31, 0.45f, 18);
                    if (d >= 0 && d < 0.35f)
                    {
                        float f = Fade(d, 0.35f), q = Progress(d, 0.19f);
                        for (int n = 0; n < 7; n++)
                        {
                            float x = end.x + (n - 3) * Mix(1, 5, q), y = end.y - 1 - Sin(q * PI * 0.93f) * (7 + n % 3 * 6);
                            p.Disc(x, y, Mathf.Max(0.5f, f * (n % 3 + 2)), n % 2 == 1 ? c[4] : plum[4], f);
                        }
                        p.Glow(end.x, end.y, 17, plum[3], f * 0.36f);
                    }
                    if (d >= 0 && d < 0.54f)
                        for (int j = 0; j < 8; j++)
                        {
                            float x = target.x + Sin(j * 4 + d * 6) * (8 + j * 3), y = target.y - 8 - d * (33 + j * 12);
                            p.Disc(x, y, 1.5f + j % 3 * 0.65f, j % 2 == 1 ? c[4] : plum[4], Fade(d, 0.53f));
                        }
                }
                if (plan.Kind == "rally" || plan.Kind == "bell")
                {
                    Lens(p, target.x, target.y - 39, d, c, 7);
                    if (d >= 0 && d < 0.63f)
                        for (int j = 0; j < 6; j++)
                        {
                            float angle = j * TAU / 6 + d * 5, xx = target.x + Cos(angle) * (10 + j % 2 * 6), yy = target.y - d * (28 + j * 5) - 8;
                            p.Dot(xx, yy, c[4 + j % 2], Fade(d, 0.63f) * 0.85f);
                        }
                }
            }
            if (plan.Kind == "potion")
            {
                var splash = plan.Shots[0].End;
                Burst(p, splash.x, splash.y, t - first.At, plum, 19, plan.UnitId + 37, 0.45f, 32);
            }
            if (plan.Kind == "rally" || plan.Kind == "bell")
                foreach (var target in plan.Targets)
                    Ribbon(p, plan.Muzzle.x, plan.Muzzle.y, target.x, target.y - 17, age, c, false);
        }

        // ---------------------------------------------------------------- 상태 이상 표시

        public static void DrawStatuses(JCY_Painter painter, Vector2 p, List<StatusState> statuses)
        {
            foreach (var status in statuses)
            {
                var c = Colors(status.Tone);
                string key = status.Key;
                float age = status.Age, left = status.Left;
                float end = Clamp(left / 0.16f);
                float rise = Clamp(age / 0.14f), light = (0.66f + Sin(age * 7) * 0.22f) * end;
                if (key == "root")
                {
                    float r = 11 + rise * 2;
                    painter.Polyline(new[] { Pt(p.x - r, p.y), Pt(p.x - r + 3, p.y - 5), Pt(p.x + 8, p.y - 6), Pt(p.x + r, p.y - 1), Pt(p.x + 7, p.y + 4), Pt(p.x - 7, p.y + 4), Pt(p.x - r, p.y) }, c[4], light);
                    painter.Line(p.x - r + 2, p.y - 2, p.x + r - 3, p.y - 2, c[5], light);
                    foreach (float side in new[] { -1f, 1f })
                        JCY_PixelShapes.Crystal(painter, p.x + side * 10, p.y + 1, 5 + rise * 7, 3, side * 2, c, end, age < 0.18f ? 1f : 0f);
                    continue;
                }
                if (key == "freeze")
                {
                    var shape = new[] { Pt(p.x - 12, p.y + 2), Pt(p.x - 16, p.y - 21), Pt(p.x - 9, p.y - 37), Pt(p.x + 6, p.y - 40), Pt(p.x + 15, p.y - 28), Pt(p.x + 15, p.y - 4), Pt(p.x + 9, p.y + 2), Pt(p.x - 12, p.y + 2) };
                    painter.Glow(p.x, p.y - 20, 15, c[4], 0.22f * rise * end);
                    painter.Poly(new[] { Pt(p.x - 12, p.y + 2), Pt(p.x - 16, p.y - 21), Pt(p.x - 9, p.y - 37), Pt(p.x - 11, p.y - 21), Pt(p.x - 8, p.y + 2) }, c[3], 0.72f * rise * end);
                    painter.Polyline(shape, c[5], rise * end * 0.87f);
                    painter.Polyline(new[] { Pt(p.x - 7, p.y + 1), Pt(p.x - 9, p.y - 22), Pt(p.x + 6, p.y - 40) }, c[3], 0.67f * rise * end);
                    painter.Line(p.x - 9, p.y - 22, p.x + 15, p.y - 28, c[4], 0.53f * rise * end);
                    continue;
                }
                if (status.Interval > 0)
                {
                    float beat = age % status.Interval;
                    float x = p.x - 7 + Floor(age / status.Interval) % 3 * 6;
                    if (key == "burn")
                        foreach (float side in new[] { -1f, 1f })
                        {
                            float baseX = p.x + side * 12, baseY = p.y - 3;
                            float lift = 6 + 3 * Sin(age * 24 + side * 2.5f);
                            painter.Poly(new[] { Pt(baseX - 3, baseY), Pt(baseX - 3, baseY - lift * 0.55f), Pt(baseX + 1, baseY - lift), Pt(baseX + 3, baseY - lift * 0.42f), Pt(baseX + 2, baseY) }, c[3], light * 0.9f);
                            painter.Line(baseX, baseY - 1, baseX + 1, baseY - lift * 0.51f, c[5], light);
                        }
                    painter.Glow(p.x, p.y - 19, 12, c[3], light * 0.32f);
                    for (int j = 0; j < 4; j++)
                    {
                        float phase = (beat / status.Interval + j * 0.25f) % 1;
                        float y = p.y - 12 - phase * (key == "poison" ? 18 : 25);
                        painter.Disc(x + (j - 1) * 5, y, 1.4f * (1 - phase) + 0.65f, c[3 + j % 2], (1 - phase) * end);
                    }
                    continue;
                }
                if (key == "ready")
                {
                    float skip = Clamp(age / 0.32f);
                    float markY = p.y - 38 - Round(skip * 9);
                    JCY_PixelShapes.Sparkle(painter, p.x, markY, 4.8f, c[5], CoreWhite, end);
                    painter.Line(p.x - 12, markY + 3, p.x - 6, markY + 3, c[3], end);
                    painter.Line(p.x + 6, markY + 3, p.x + 12, markY + 3, c[3], end);
                }
                if (key == "speed")
                    for (int j = 0; j < 3; j++)
                    {
                        float phase = (age * 2.4f + j * 0.34f) % 1;
                        float y = p.y - 6 - phase * 24;
                        painter.Polyline(new[] { Pt(p.x - 13 - j * 2, y + 2), Pt(p.x - 10 - j * 2, y - 1), Pt(p.x - 7 - j * 2, y + 2) }, c[4], (1 - phase) * end);
                    }
                if (key == "power")
                {
                    float x = p.x + 11, y = p.y - 31;
                    float lift = Sin(age * 8) * 2;
                    painter.Poly(new[] { Pt(x, y - 5 + lift), Pt(x + 4, y + lift), Pt(x, y + 4 + lift), Pt(x - 4, y + lift) }, c[4], end);
                    painter.Px(x, y - 2 + lift, c[6]);
                    painter.Glow(x, y, 8, c[3], end * 0.35f);
                }
            }
        }
    }
}
