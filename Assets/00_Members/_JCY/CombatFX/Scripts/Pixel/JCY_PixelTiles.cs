using System;
using System.Collections.Generic;

namespace JCY.CombatFX.Pixel
{
    /// <summary>타일 연출 (자기 좌표계를 가진 작은 도트 연출). 사이트의 effects.slash / effects.frost.</summary>
    public interface JCY_ITileFx
    {
        void Update(float dt);
        void DrawBack(JCY_Painter p);
        void Draw(JCY_Painter p);
        bool HasBack { get; }
    }

    public readonly struct JCY_TileDef
    {
        public readonly int W, H, OriginX, OriginY;
        public readonly float Duration;

        public JCY_TileDef(int w, int h, int ox, int oy, float duration)
        {
            W = w;
            H = h;
            OriginX = ox;
            OriginY = oy;
            Duration = duration;
        }

        public static readonly JCY_TileDef Slash = new JCY_TileDef(136, 104, 44, 92, 0.75f);
        public static readonly JCY_TileDef Frost = new JCY_TileDef(288, 192, 144, 150, 3.4f);
    }

    // ------------------------------------------------------------ 검 베기 (Sword slash)

    public class JCY_SlashTile : JCY_ITileFx
    {
        private class Arc
        {
            public float cx, cy, R, sy, rot, a0, a1, W, t0, sweep, hold, trail;
            public uint[] ramp;
            public Arc Clone() => (Arc)MemberwiseClone();
        }

        private static readonly uint[] Hot = JCY_Px.Ramp("#fff3a6", "#ffe26b", "#ff8a2a", "#f2561d");

        private readonly uint[] _c;
        private readonly JCY_Rng _rg;
        private readonly JCY_Particles _ps;
        private readonly Arc _a, _e;
        private readonly float _tipX, _tipY, _tipDx, _tipDy;
        private float _t;
        private bool _landed;

        public bool HasBack => false;

        public JCY_SlashTile(uint[] palette, int seed, float radius)
        {
            _c = JCY_Px.Fit(palette, 7);
            _rg = new JCY_Rng(seed);
            _ps = new JCY_Particles(_rg, Hot);
            float a0 = -2.55f, a1 = 0.95f;
            _a = new Arc { cx = 6, cy = -26, R = radius, sy = 0.6f, rot = -0.38f, a0 = a0, a1 = a1, W = 12, t0 = 0, sweep = 0.06f, hold = 0.06f, trail = 0.24f, ramp = _c };
            _e = _a.Clone();
            _e.R = radius * (33f / 42f);
            _e.W = radius * (4.5f / 42f);
            _e.a0 = a0 + (a1 - a0) * 0.1f;
            _e.a1 = a1 - (a1 - a0) * (0.15f / 3.5f);
            _e.t0 = 0.017f;
            _e.hold = 0.03f;
            _e.trail = 0.2f;
            _e.ramp = new uint[6];
            Array.Copy(_c, _e.ramp, 6);

            OnArc(_a, _a.R - _a.W * 0.3f, _a.a1, out float x, out float y);
            OnArc(_a, _a.R - _a.W * 0.3f, _a.a1 + JCY_Px.Sign(_a.a1 - _a.a0) * 0.05f, out float x2, out float y2);
            float l = JCY_Px.Hypot(x2 - x, y2 - y);
            if (l == 0) l = 1;
            _tipX = x;
            _tipY = y;
            _tipDx = (x2 - x) / l;
            _tipDy = (y2 - y) / l;
        }

        private static void OnArc(Arc s, float r, float a, out float x, out float y)
        {
            float lx = JCY_Px.Cos(a) * r, ly = JCY_Px.Sin(a) * r * s.sy, c = JCY_Px.Cos(s.rot), n = JCY_Px.Sin(s.rot);
            x = s.cx + lx * c - ly * n;
            y = s.cy + lx * n + ly * c;
        }

        private static void Crescent(JCY_Painter p, Arc s, float ta, float L, float W, float age)
        {
            if (JCY_Px.Abs(L) < 0.02f || W < 0.3f) return;
            var R = s.ramp;
            int n = R.Length;
            float dir = JCY_Px.Sign(L), span = JCY_Px.Abs(L), c = JCY_Px.Cos(s.rot), sn = JCY_Px.Sin(s.rot), b2 = s.R + 2;
            p.Shade(s.cx - b2, s.cy - b2, s.cx + b2, s.cy + b2, (float x, float y, ref JCY_Painter.ShadeOut o) =>
            {
                float dx = x - s.cx, dy = y - s.cy, lx = dx * c + dy * sn, ly = (-dx * sn + dy * c) / s.sy, r = JCY_Px.Hypot(lx, ly);
                if (r > s.R + 0.5f || r < s.R - W - 1) return;
                // JS 의 % 는 부호를 유지한다 (C# 도 같다).
                float u = (dir * (JCY_Px.Atan2(ly, lx) - ta)) % JCY_Px.TAU;
                if (u < 0) u += JCY_Px.TAU;
                if (u > span) return;
                float v = u / span, w = W * JCY_Px.Pow(JCY_Px.Sin(JCY_Px.PI * JCY_Px.Pow(v, 2.2f)), 0.6f);
                if (w < 0.35f) return;
                float q = (s.R - r) / w;
                if (q < 0 || q > 1) return;
                int ci = q < 0.22f && age < 0.5f ? 0 : JCY_Px.Round(q * (n - 1) * 0.75f + age * 2.4f - v * 0.8f + 0.4f);
                o.c = R[n - 1 - (int)JCY_Px.Clamp(ci, 0, n - 1)];
                o.a = Math.Min(1f, v / 0.4f);
            });
            for (float u = 0; u <= span; u += 0.3f)
            {
                OnArc(s, s.R - W * 0.4f, ta + dir * u, out float x, out float y);
                p.Glow(x, y, 5 + W, R[n - 3], 0.22f * (1 - age) * (u / span));
            }
        }

        private static void DrawSlash(JCY_Painter p, Arc s, float t)
        {
            float u = t - s.t0;
            if (u < 0) return;
            float span = s.a1 - s.a0, head = JCY_Px.OutExpo(JCY_Px.Clamp(u / s.sweep)), tail = JCY_Px.Smooth(s.sweep + s.hold, s.sweep + s.hold + s.trail, u);
            float age = JCY_Px.Clamp(u / (s.sweep + s.hold + s.trail));
            if (tail < 1) Crescent(p, s, s.a0 + span * tail, span * (head - tail), s.W * (1 - tail * 0.55f), age);
            float th = 0.7f * (1 - JCY_Px.Clamp((u - s.sweep - s.hold) / (s.trail + 0.2f)));
            if (tail > 0.02f && th > 0)
                for (float k = 0; k <= tail; k += 0.6f / (JCY_Px.Abs(span) * s.R))
                {
                    OnArc(s, s.R - 0.5f, s.a0 + span * k, out float x, out float y);
                    p.Dot(x, y, s.ramp[1], th * (0.4f + 0.6f * k));
                }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_landed && _t >= _a.sweep)
            {
                _landed = true;
                for (int i = 0; i < 10; i++)
                {
                    float a = JCY_Px.Atan2(_tipDy, _tipDx) + _rg.Range(-0.5f, 0.5f), sp = _rg.Range(150, 400);
                    _ps.Spawn(JCY_PKind.Spark, _tipX, _tipY, JCY_Px.Cos(a) * sp, JCY_Px.Sin(a) * sp, _rg.Range(0.12f, 0.35f));
                }
                for (int i = 0; i < 16; i++)
                {
                    float a = _a.a0 + (_a.a1 - _a.a0) * _rg.Range(0.3f, 1);
                    OnArc(_a, _a.R, a, out float x, out float y);
                    float ox = x - _a.cx, oy = y - _a.cy, l = JCY_Px.Hypot(ox, oy), sp = _rg.Range(30, 100);
                    if (l == 0) l = 1;
                    _ps.Spawn(JCY_PKind.Mote, x, y, ox / l * sp, oy / l * sp - 10, _rg.Range(0.25f, 0.55f), _c[4 + _rg.Int(0, 1)], 0.6f);
                }
            }
            _ps.Update(dt);
        }

        public void DrawBack(JCY_Painter p) { }

        public void Draw(JCY_Painter p)
        {
            DrawSlash(p, _e, _t);
            DrawSlash(p, _a, _t);
            float g = _t - _a.sweep * 0.6f;
            if (g > 0 && g < 0.22f)
                JCY_PixelShapes.Sparkle(p, _tipX, _tipY, 9 * JCY_Px.OutBack(Math.Min(1f, g / 0.05f)) * (1 - g / 0.22f), _c[5], _c[3], 0.6f);
            if (_t < 0.3f)
            {
                OnArc(_a, _a.R - 4, _a.a0 + (_a.a1 - _a.a0) * JCY_Px.OutExpo(JCY_Px.Clamp(_t / _a.sweep)), out float x, out float y);
                p.Glow(x, y, 40, _c[3], 0.5f * (1 - _t / 0.3f));
            }
            _ps.Draw(p);
        }
    }

    // ------------------------------------------------------------ 서리 폭발 (Frost nova)

    public class JCY_FrostTile : JCY_ITileFx
    {
        private const float Charge = 0.42f, Spread = 0.62f, Hold = 1.95f, Melt = 0.7f, CoreY = -24f;

        private struct Ring
        {
            public float q0, q1, h0, h1, w0, w1;
            public int n, kids;
        }

        private static readonly Ring[] Rings =
        {
            new Ring { q0 = 0.15f, q1 = 0.24f, h0 = 24, h1 = 32, w0 = 10, w1 = 13, n = 2, kids = 2 },
            new Ring { q0 = 0.36f, q1 = 0.52f, h0 = 13, h1 = 19, w0 = 7, w1 = 9, n = 3, kids = 1 },
            new Ring { q0 = 0.62f, q1 = 0.9f, h0 = 5, h1 = 10, w0 = 4, w1 = 6, n = 4, kids = 0 },
        };

        private class Part
        {
            public float dx, h, w, lean;
        }

        private class Site
        {
            public float x, d, h, t0, phase;
            public bool back, up;
            public List<Part> parts;
        }

        private readonly uint[] _c, _dim;
        private readonly float _reach;
        private readonly JCY_Rng _r;
        private readonly JCY_Particles _ps;
        private readonly JCY_Bits _bits = new JCY_Bits();
        private readonly JCY_Lights _lights = new JCY_Lights();
        private readonly List<Site> _sites = new List<Site>();
        private float _t;
        private bool _released;

        public bool HasBack => true;

        public JCY_FrostTile(uint[] palette, int seed, float reach = 104f)
        {
            _c = JCY_Px.Fit(palette, 8);
            _dim = new[] { _c[0], _c[0], _c[1], _c[2], _c[3], _c[4], _c[5], _c[6] };
            _reach = reach;
            _r = new JCY_Rng(seed);
            _ps = new JCY_Particles(_r, new[] { _c[7], _c[6], _c[5], _c[4] }, _c[5]);

            foreach (float side in new[] { -1f, 1f })
                for (int ri = 0; ri < Rings.Length; ri++)
                {
                    var ring = Rings[ri];
                    for (int i = 0; i < ring.n; i++)
                    {
                        float q = ring.q0 + (ring.q1 - ring.q0) * (i + _r.Range(0.2f, 0.8f)) / ring.n;
                        float h = _r.Range(ring.h0, ring.h1), w = _r.Range(ring.w0, ring.w1);
                        var parts = new List<Part> { new Part { dx = 0, h = h, w = w, lean = side * h * _r.Range(0.1f, 0.28f) } };
                        for (int k = 0; k < ring.kids; k++)
                        {
                            float s = k % 2 == 1 ? -side : side, kh = h * _r.Range(0.4f, 0.62f);
                            parts.Insert(0, new Part { dx = s * _r.Range(0.3f, 0.5f) * w, h = kh, w = w * 0.62f, lean = s * kh * _r.Range(0.35f, 0.6f) });
                        }
                        _sites.Add(new Site
                        {
                            x = side * q * _reach, d = q * _reach, h = h,
                            back = (i + ri + (side > 0 ? 1 : 0)) % 2 == 1,
                            t0 = ReachedAt(q * _reach) + _r.Range(0, 0.03f), up = false, parts = parts, phase = _r.Next()
                        });
                    }
                }
        }

        private float Front(float t) => t < Charge ? 0 : _reach * (1 - JCY_Px.Pow(1 - JCY_Px.Clamp((t - Charge) / Spread), 3));
        private float ReachedAt(float d) => Charge + Spread * (1 - (float)Math.Pow(1 - Math.Min(1f, d / _reach), 1.0 / 3.0));
        private float Sink(float t) => JCY_Px.Smooth(Hold, Hold + Melt, t);

        private void FrostFloor(JCY_Painter p, float x0, float x1, float a, float edge)
        {
            var C = _c;
            for (int x = JCY_Px.Floor(x0); x <= JCY_Px.Ceil(x1); x++)
            {
                float d = JCY_Px.Abs(x + 0.5f), q = d / _reach, k = JCY_Px.Clamp((a * 1.15f - q) / 0.15f);
                if (k <= 0) continue;
                float h = JCY_Px.Rand(x, 17);
                bool fresh = edge > 0 && d > edge - 3;
                int tuft = h < 0.45f ? JCY_Px.Round((1 + JCY_Px.Rand(x, 5) * 3) * (1 - q * 0.6f)) : 0;
                float D = (4 + JCY_Px.Rand(x, 11) * 4) * (1 - q * 0.5f);
                p.Dot(x, 0, fresh || h < 0.25f ? JCY_Px.White : C[6], k);
                for (int j = 1; j <= tuft; j++) p.Dot(x, -j, j == tuft ? JCY_Px.White : C[5], k);
                if (tuft > 1 && JCY_Px.Rand(x, 9) < 0.5f) p.Dot(x + (JCY_Px.Rand(x, 3) < 0.5f ? -1 : 1), -tuft + 1, C[6], k);
                for (int j = 1; j <= D; j++)
                {
                    float v = j / D;
                    p.Dot(x, j, JCY_Px.Rand(x * 31 + j, 7) < 0.06f ? JCY_Px.White : v < 0.25f ? C[6] : v < 0.55f ? C[5] : C[4], k * (1.1f - v) * (fresh ? 1.3f : 1f));
                }
            }
        }

        private void Snowflake(JCY_Painter p, float x, float y, float L, float spin, float k)
        {
            var C = _c;
            if (L < 0.8f) return;
            for (int i = 0; i < 6; i++)
            {
                float a = spin + i * JCY_Px.TAU / 6, ca = JCY_Px.Cos(a), sa = JCY_Px.Sin(a);
                for (float d = 0; d <= L; d += 0.5f) p.Dot(x + ca * d, y + sa * d, d < L * 0.4f ? JCY_Px.White : C[6], k + 0.2f);
                if (L > 3)
                    foreach (float s in new[] { -1f, 1f })
                    {
                        float bx = x + ca * L * 0.6f, by = y + sa * L * 0.6f, ba = a + s * 0.9f;
                        for (float d = 0; d <= L * 0.35f; d += 0.5f) p.Dot(bx + JCY_Px.Cos(ba) * d, by + JCY_Px.Sin(ba) * d, C[5], k);
                    }
            }
            p.Px(x, y, JCY_Px.White);
            p.Glow(x, y, 10 + L * 3, C[5], 0.35f + 0.5f * k);
        }

        private void DrawCrystals(JCY_Painter p, bool back)
        {
            float m = Sink(_t);
            foreach (var s in _sites)
            {
                if (!s.up || s.back != back || m >= 1) continue;
                float g = JCY_Px.OutBack(JCY_Px.Clamp((_t - s.t0) / 0.1f), 2.6f);
                bool white = _t < s.t0 + 0.03f;
                float sw = ((_t - s.t0) * 0.7f + s.phase * 3) % 1.6f / 0.5f;
                foreach (var q in s.parts)
                    JCY_PixelShapes.Crystal(p, s.x + q.dx, back ? -1 : 0, q.h * g * (1 - m), q.w * (1 - m * 0.3f), q.lean * g * (1 - m),
                        back ? _dim : _c, 1f, sw <= 1 ? sw : -1, white);
            }
        }

        private void RingBand(JCY_Painter p, bool back)
        {
            if (_t < Charge) return;
            float u = JCY_Px.Clamp((_t - Charge) / (Spread + 0.15f));
            if (u >= 1) return;
            JCY_PixelShapes.Band(p, 0, 0, Front(_t) + 2, 0.16f, Math.Max(2f, 10 * JCY_Px.Pow(1 - u, 0.7f)), u < 0.75f ? 1 : (1 - u) / 0.25f, _c,
                g => (JCY_Px.Sin(g) < 0) == back, _t - Charge < 0.1f);
            if (!back)
                foreach (float s in new[] { -1f, 1f })
                    p.Glow(s * (Front(_t) + 2), -2, 22, _c[5], 0.55f * (1 - u));
        }

        public void Update(float dt)
        {
            var C = _c;
            var R = _r;
            _t += dt;
            float t = _t;
            if (t < Charge - 0.06f)
            {
                if (R.Chance(0.9f))
                {
                    float a = R.Range(0, JCY_Px.TAU), D = R.Range(26, 58), T = R.Range(0.2f, 0.3f), v = D * 3 / ((float)Math.Exp(3 * T) - 1);
                    float x = JCY_Px.Cos(a) * D, y = Math.Min(CoreY + JCY_Px.Sin(a) * D * 0.8f, -2), l = JCY_Px.Hypot(x, y - CoreY);
                    if (l == 0) l = 1;
                    _ps.Spawn(JCY_PKind.Streak, x, y, -x / l * v, (CoreY - y) / l * v, T, R.Chance(0.5f) ? C[6] : C[5]);
                }
                if (R.Chance(0.14f))
                {
                    float s = R.Sign();
                    _ps.Spawn(JCY_PKind.Vapour, s * R.Range(28, 60), -R.Range(0, 2), -s * R.Range(35, 70), -R.Range(0, 3), R.Range(0.35f, 0.5f), C[6], R.Range(2, 3));
                }
            }
            if (t >= Charge && !_released)
            {
                _released = true;
                _lights.Add(0, CoreY, 84, C[4], 0.8f, 0.55f);
                _lights.Add(0, CoreY, 45, JCY_Px.White, 0.7f, 0.12f);
                var shardColors = new[] { C[7], C[6], C[5] };
                for (int i = 0; i < 22; i++)
                {
                    float a = R.Range(-JCY_Px.PI, 0.25f), sp = R.Range(110, 280);
                    _bits.AddShard(R.Range(-3, 3), CoreY, JCY_Px.Cos(a) * sp, JCY_Px.Sin(a) * sp, 0.7f, 0.6f, 0.3f, R.Range(0.9f, 1.5f), R.Range(0, JCY_Px.TAU), R.Range(-20, 20), R.Range(1.5f, 3.5f), R.Pick(shardColors));
                }
                for (int i = 0; i < 14; i++)
                {
                    float a = R.Range(-JCY_Px.PI, 0), sp = R.Range(40, 160);
                    _ps.Spawn(JCY_PKind.Flake, 0, CoreY, JCY_Px.Cos(a) * sp, JCY_Px.Sin(a) * sp, R.Range(1.2f, 1.8f), R.Chance(0.6f) ? JCY_Px.White : C[6], R.Range(0.5f, 1.6f));
                }
            }
            float fr = Front(t);
            if (t > Charge && t < Charge + Spread)
                foreach (float s in new[] { -1f, 1f })
                {
                    _ps.Spawn(JCY_PKind.Vapour, s * fr + R.Range(-2, 2), -R.Range(0, 5), s * R.Range(15, 75), -R.Range(2, 15), R.Range(0.6f, 1), R.Chance(0.7f) ? C[6] : C[5], R.Range(3, 5.5f) * (1 - 0.4f * (fr / _reach)));
                    if (R.Chance(0.45f)) _ps.Spawn(JCY_PKind.Flake, s * fr, -2, s * R.Range(10, 45), -R.Range(30, 85), R.Range(1.1f, 1.9f), R.Chance(0.5f) ? JCY_Px.White : C[6], R.Range(0.5f, 1.2f));
                }
            foreach (var s in _sites)
            {
                if (s.up || t < s.t0) continue;
                s.up = true;
                var shardColors = new[] { C[7], C[6], C[5] };
                for (int i = 0; i < 2 + JCY_Px.Round(s.h / 8); i++)
                {
                    float a = -JCY_Px.PI / 2 + R.Range(-1.3f, 1.3f), sp = R.Range(60, 200) * (0.5f + s.h / 40);
                    _bits.AddShard(s.x + R.Range(-3, 3), 0, JCY_Px.Cos(a) * sp, JCY_Px.Sin(a) * sp, 0.8f, 0.6f, 0.3f, R.Range(0.9f, 1.6f), R.Range(0, JCY_Px.TAU), R.Range(-18, 18), R.Range(1.5f, 3), R.Pick(shardColors));
                }
                _ps.Spawn(JCY_PKind.Vapour, s.x, -1, R.Range(-30, 30), -R.Range(2, 8), R.Range(0.5f, 0.9f), C[6], R.Range(2.5f, 4));
                if (s.h > 10) _ps.Spawn(JCY_PKind.Star, s.x + R.Range(-3, 3), -R.Range(4, s.h * 0.8f), 0, -3, R.Range(0.3f, 0.6f), C[6], R.Range(1, 2.4f));
            }
            if (t > Charge + 0.2f && t < Hold + 0.2f)
            {
                if (R.Chance(0.5f))
                {
                    var s = R.Pick(_sites);
                    if (s.up) _ps.Spawn(JCY_PKind.Star, s.x + R.Range(-3, 3), -R.Range(2, s.h * 0.9f), 0, -3, R.Range(0.3f, 0.6f), R.Chance(0.6f) ? C[6] : JCY_Px.White, R.Range(0.6f, 2.2f));
                }
                if (t < Hold - 0.3f && R.Chance(0.16f))
                    _ps.Spawn(JCY_PKind.Flake, R.Range(-1, 1) * fr, -R.Range(40, 90), R.Range(-5, 5), R.Range(3, 10), R.Range(1.1f, 1.5f), R.Chance(0.5f) ? JCY_Px.White : C[6], R.Range(0.5f, 1.4f));
            }
            if (t > Hold && t < Hold + Melt)
            {
                if (R.Chance(0.5f))
                {
                    var s = R.Pick(_sites);
                    _bits.AddDrip(s.x + R.Range(-3, 3), -R.Range(3, s.h * 0.6f * (1 - Sink(t))), 10, 0.6f, 1, C[5]);
                }
                if (R.Chance(0.25f))
                    _ps.Spawn(JCY_PKind.Vapour, R.Range(-1, 1) * _reach * 0.8f, -R.Range(0, 3), R.Range(-10, 10), -R.Range(6, 16), R.Range(0.6f, 1), C[5], R.Range(3, 5));
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(JCY_Painter p)
        {
            float t = _t;
            float outK = 1 - JCY_Px.Smooth(Hold + 0.2f, Hold + Melt + 0.6f, t), fr = Front(t);
            if (outK > 0 && t > Charge) FrostFloor(p, -Math.Max(12, fr + 1), Math.Max(12, fr + 1), outK, fr);
            RingBand(p, true);
            DrawCrystals(p, true);
            _ps.Draw(p, "back");
        }

        public void Draw(JCY_Painter p)
        {
            float t = _t;
            RingBand(p, false);
            DrawCrystals(p, false);
            if (t < Charge)
            {
                float k = t / Charge;
                float beat = 1 + 0.25f * (float)Math.Exp(-Math.Pow(t - Charge * 0.55f, 2) / 2e-3) + 0.3f * (float)Math.Exp(-Math.Pow(t - Charge * 0.85f, 2) / 2e-3);
                Snowflake(p, 0, CoreY, (2 + 5.5f * k * k) * beat, t * 4, k);
            }
            else if (t < Charge + 0.22f)
            {
                float a = (t - Charge) / 0.22f;
                JCY_PixelShapes.Flare(p, 0, CoreY, 36 * JCY_Px.Pow(1 - a, 1.5f), 1 - a, _c);
                p.Glow(0, CoreY, 46, JCY_Px.White, 0.6f * (1 - a));
            }
            if (t > Charge)
            {
                float k = (1 - JCY_Px.Smooth(Hold, Hold + Melt + 0.3f, t)) * (0.85f + 0.15f * JCY_Px.Sin(t * 2.4f)), fr = Front(t);
                for (int i = -3; i <= 3; i++) p.Glow(i / 3.5f * fr, -4, 26, _c[4], 0.16f * k);
            }
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
