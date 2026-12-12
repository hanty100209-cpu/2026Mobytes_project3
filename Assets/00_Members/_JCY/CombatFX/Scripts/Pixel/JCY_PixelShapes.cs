using System;
using System.Collections.Generic;

namespace JCY.CombatFX.Pixel
{
    /// <summary>PixelFX 의 sparkle / flare / band / crystal.</summary>
    public static class JCY_PixelShapes
    {
        private static readonly int[,] Cross = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
        private static readonly int[,] Diag = { { 1, 1 }, { 1, -1 }, { -1, 1 }, { -1, -1 } };

        /// <summary>십자 반짝임 + 빛.</summary>
        public static void Sparkle(JCY_Painter p, float x, float y, float arm, uint c, uint tip, float k = 0.6f)
        {
            int n = JCY_Px.Round(arm);
            if (n < 1) return;
            int X = JCY_Px.Floor(x), Y = JCY_Px.Floor(y);
            for (int d = 1; d <= n; d++)
            {
                uint cc = d > n * 0.6f ? tip : c;
                for (int i = 0; i < 4; i++) p.Px(X + Cross[i, 0] * d, Y + Cross[i, 1] * d, cc);
            }
            if (n >= 3) for (int i = 0; i < 4; i++) p.Px(X + Diag[i, 0], Y + Diag[i, 1], c);
            if (n >= 6) for (int i = 0; i < 4; i++) p.Px(X + Diag[i, 0] * 2, Y + Diag[i, 1] * 2, tip);
            p.Px(X, Y, JCY_Px.White);
            p.Glow(x, y, 4 + n * 2, c, k);
        }

        /// <summary>8방향 섬광.</summary>
        public static void Flare(JCY_Painter p, float x, float y, float L, float k, uint[] R)
        {
            if (L < 1) return;
            int n = R.Length;
            for (int i = 0; i < 8; i++)
            {
                float an = i * JCY_Px.PI / 4, len = i % 4 == 0 ? L : i % 2 == 0 ? L * 0.6f : L * 0.3f;
                float ca = JCY_Px.Cos(an), sa = JCY_Px.Sin(an);
                for (float d = 0; d <= len; d += 0.5f)
                {
                    float u = d / len;
                    p.Dot(x + ca * d, y + sa * d, u < 0.35f ? JCY_Px.White : u < 0.7f ? R[n - 2] : R[n - 3],
                        u < 0.6f ? 1f : k * 1.5f * (1 - u) + 0.2f);
                }
            }
        }

        /// <summary>납작한 고리 띠 (충격파). keep 으로 일부 각도만 그린다.</summary>
        public static void Band(JCY_Painter p, float cx, float cy, float r, float sy, float th, float k, uint[] R,
            Func<float, bool> keep = null, bool hot = false)
        {
            if (r <= 0 || k <= 0) return;
            int n = R.Length;
            int m = JCY_Px.Ceil(r * JCY_Px.TAU * 1.2f);
            for (int j = 0; j < m; j++)
            {
                float ang = j / (float)m * JCY_Px.TAU, ca = JCY_Px.Cos(ang), sa = JCY_Px.Sin(ang);
                if (keep != null && !keep(ang)) continue;
                for (float o = th; o >= 0; o -= 0.5f)
                {
                    float u = o / th;
                    uint c = u < 0.15f ? (hot ? JCY_Px.White : R[n - 1]) : u < 0.4f ? R[n - 2] : u < 0.7f ? R[n - 3] : R[n - 4];
                    p.Dot(cx + ca * (r - o), cy + sa * (r - o) * sy, c, k * (u < 0.4f ? 1.2f : 1.15f - u));
                }
            }
        }

        /// <summary>바닥에서 솟는 얼음 결정 하나.</summary>
        public static void Crystal(JCY_Painter p, float x, float baseY, float h, float w, float lean, uint[] R,
            float a = 1f, float glint = -1f, bool white = false)
        {
            if (h < 1.5f) return;
            int n = R.Length;
            uint C(int i) => R[Math.Max(0, n - 1 - i)];
            float top = baseY - h, ridge0 = x - w * 0.14f;

            bool Inside(int px, int py)
            {
                float u = (baseY - (py + 0.5f)) / h;
                return u >= 0 && u <= 1 && JCY_Px.Abs(px + 0.5f - (x + lean * u)) <= w / 2 * (1 - u) + 0.35f;
            }

            int yStart = JCY_Px.Floor(top) - 1, yEnd = JCY_Px.Ceil(baseY);
            int xStart = JCY_Px.Floor(x - w / 2 - JCY_Px.Abs(lean) - 2), xEnd = JCY_Px.Ceil(x + w / 2 + JCY_Px.Abs(lean) + 2);
            for (int py = yStart; py < yEnd; py++)
                for (int px = xStart; px <= xEnd; px++)
                {
                    if (!Inside(px, py))
                    {
                        if (Inside(px - 1, py) || Inside(px + 1, py) || Inside(px, py + 1) || (Inside(px, py - 1) && py < baseY - 1))
                            p.Dot(px, py, R[0], a);
                        continue;
                    }
                    if (white)
                    {
                        p.Dot(px, py, JCY_Px.White, a);
                        continue;
                    }
                    float u = (baseY - (py + 0.5f)) / h, rx = ridge0 + (x + lean - ridge0) * u, c = x + lean * u, hw = w / 2 * (1 - u) + 0.35f, fx = px + 0.5f;
                    uint col;
                    if (u > 0.9f) col = JCY_Px.White;
                    else if (JCY_Px.Abs(fx - rx) < 0.55f) col = C(1);
                    else if (fx < rx)
                        col = fx - (c - hw) < 1 ? C(1) : (fx - (c - hw)) / Math.Max(1f, rx - (c - hw)) > 0.55f ? C(2) : C(3);
                    else
                        col = c + hw - fx < 1.2f ? C(Math.Min(n - 2, 6)) : (fx - rx) / Math.Max(1f, c + hw - rx) > 0.5f ? C(5) : C(4);
                    if (glint >= 0 && fx <= rx + 0.6f)
                    {
                        float g = JCY_Px.Abs(u - glint);
                        if (g < 0.05f) col = JCY_Px.White;
                        else if (g < 0.1f) col = C(1);
                    }
                    p.Dot(px, py, col, a);
                }
        }
    }

    // ---------------------------------------------------------------- 파티클

    public enum JCY_PKind { Spark = 0, Mote = 1, Streak = 2, Flake = 3, Vapour = 4, Dust = 5, Star = 6 }

    /// <summary>PixelFX Particles 중 이 프로젝트 연출이 쓰는 종류만 옮긴 것.</summary>
    public class JCY_Particles
    {
        private const float Gravity = 950f;

        private class P
        {
            public JCY_PKind k;
            public float x, y, vx, vy, life, max, size, seed;
            public uint col;
        }

        private readonly List<P> _list = new List<P>();
        private readonly JCY_Rng _r;
        private readonly uint[] _sparks;
        private readonly uint _haze;
        private float _t;

        public JCY_Particles(JCY_Rng rng, uint[] sparks, uint haze = 0)
        {
            _r = rng;
            _sparks = sparks;
            _haze = haze;
        }

        public void Spawn(JCY_PKind k, float x, float y, float vx, float vy, float life, uint col = 0xffffffffu, float size = 1f)
        {
            _list.Add(new P { k = k, x = x, y = y, vx = vx, vy = vy, life = life, max = life, col = col, size = size, seed = _r.Next() * 100 });
        }

        private static bool Soft(JCY_PKind k) => k == JCY_PKind.Vapour || k == JCY_PKind.Dust;

        public void Update(float dt)
        {
            _t += dt;
            for (int i = _list.Count - 1; i >= 0; i--)
            {
                var p = _list[i];
                if ((p.life -= dt) <= 0)
                {
                    _list.RemoveAt(i);
                    continue;
                }
                switch (p.k)
                {
                    case JCY_PKind.Spark:
                    {
                        p.vy += Gravity * 0.45f * dt;
                        p.vx -= p.vx * 2.2f * dt;
                        p.vy -= p.vy * 2.2f * dt;
                        float g = 0, ny = p.y + p.vy * dt;
                        p.x += p.vx * dt;
                        if (p.vy > 0 && p.y <= g && ny >= g)
                        {
                            p.vy = -p.vy * 0.45f;
                            p.vx *= 0.7f;
                            p.y = g - 0.25f;
                        }
                        else p.y = ny;
                        continue;
                    }
                    case JCY_PKind.Streak:
                        p.vx += p.vx * 3 * dt;
                        p.vy += p.vy * 3 * dt;
                        break;
                    case JCY_PKind.Flake:
                        p.vx -= p.vx * 2.2f * dt;
                        p.vy -= p.vy * 2.2f * dt - 35 * dt;
                        p.x += JCY_Px.Sin(_t * 2.5f + p.seed) * 7 * dt;
                        break;
                    case JCY_PKind.Mote:
                        p.vx -= p.vx * 0.6f * dt;
                        p.vy -= p.vy * 0.6f * dt;
                        break;
                    default:
                    {
                        float drag = Soft(p.k) ? 4f : 1.6f;
                        p.vx -= p.vx * drag * dt;
                        p.vy -= p.vy * drag * dt + 5 * dt;
                        break;
                    }
                }
                p.x += p.vx * dt;
                p.y += p.vy * dt;
            }
        }

        /// <summary>layer: null 이면 전부, "back" 이면 김·먼지, "front" 면 나머지.</summary>
        public void Draw(JCY_Painter p, string layer = null)
        {
            foreach (var q in _list)
            {
                if (layer != null && (Soft(q.k) ? "back" : "front") != layer) continue;
                float k = q.life / q.max, x = q.x, y = q.y, sp = JCY_Px.Hypot(q.vx, q.vy);
                if (sp == 0) sp = 1;
                float ux = q.vx / sp, uy = q.vy / sp;
                switch (q.k)
                {
                    case JCY_PKind.Spark:
                    {
                        var S = _sparks;
                        uint head = k > 0.6f ? S[0] : k > 0.3f ? S[1] : S[2];
                        float len = Math.Min(9f, 1 + sp * 0.022f);
                        p.Line(x - ux * len, y - uy * len, x - ux * len * 0.4f, y - uy * len * 0.4f, k > 0.5f ? head : S[S.Length - 1]);
                        p.Line(x - ux * len * 0.45f, y - uy * len * 0.45f, x, y, head);
                        p.Glow(x, y, 3, head, 0.45f * k);
                        break;
                    }
                    case JCY_PKind.Mote:
                    {
                        float len = Math.Min(16f, 0.5f + sp * 0.026f) * q.size, a = k < 0.35f ? k / 0.35f : 1f;
                        p.Line(x - ux * len, y - uy * len, x - ux * len * 0.35f, y - uy * len * 0.35f, JCY_Px.Scale(q.col, 0.55f), a);
                        p.Line(x - ux * len * 0.4f, y - uy * len * 0.4f, x, y, q.col, a);
                        p.Glow(x, y, 2.5f + q.size, q.col, 0.4f * k);
                        break;
                    }
                    case JCY_PKind.Streak:
                    {
                        float L = JCY_Px.Clamp(sp / 30, 1, 7);
                        for (float d = L; d >= 0; d -= 0.5f)
                            p.Dot(x - ux * d, y - uy * d, d < 1 ? JCY_Px.White : d < L * 0.5f ? q.col : JCY_Px.Scale(q.col, 0.6f),
                                d < L * 0.5f ? 1f : 1.2f - d / L);
                        p.Glow(x, y, 4, q.col, 0.4f);
                        break;
                    }
                    case JCY_PKind.Flake:
                    {
                        float a = Math.Min(1f, k * 3);
                        p.Dot(x, y, q.col, a);
                        if (q.size > 1.3f)
                        {
                            uint c2 = JCY_Px.Scale(q.col, 0.8f);
                            p.Dot(x + 1, y, c2, a * 0.8f);
                            p.Dot(x - 1, y, c2, a * 0.8f);
                            p.Dot(x, y + 1, c2, a * 0.8f);
                            p.Dot(x, y - 1, c2, a * 0.8f);
                        }
                        break;
                    }
                    case JCY_PKind.Vapour:
                    {
                        float r = q.size * (0.6f + (1 - k) * 0.9f);
                        p.Disc(x, y, r, q.col, JCY_Px.Pow(k, 1.3f) * 0.45f);
                        if (_haze != 0) p.Glow(x, y, r * 1.8f, _haze, 0.16f * k);
                        break;
                    }
                    case JCY_PKind.Dust:
                        p.Disc(x, y, q.size * (0.6f + (1 - k) * 0.9f), q.col, JCY_Px.Pow(k, 1.3f) * 0.7f);
                        break;
                    default:
                    {
                        float tw = 0.6f + 0.4f * JCY_Px.Sin(_t * (8 + q.seed % 5) + q.seed);
                        if (q.size < 1)
                        {
                            if (tw * k > 0.25f) p.Px(x, y, tw > 0.8f ? JCY_Px.White : q.col);
                            p.Glow(x, y, 3, q.col, 0.4f * k * tw);
                            break;
                        }
                        JCY_PixelShapes.Sparkle(p, x, y, q.size * tw * Math.Min(1f, k * 3), q.col, JCY_Px.Scale(q.col, 0.75f), 0.5f * k * tw);
                        break;
                    }
                }
            }
        }
    }

    /// <summary>튀는 얼음 조각·물방울 (PixelFX Bits 중 SHARD, DRIP).</summary>
    public class JCY_Bits
    {
        public enum Kind { Shard, Drip }

        private class B
        {
            public Kind kind;
            public float x, y, vx, vy, a, va, s = 1, g = 1, drag, bounce, life, max;
            public uint c;
            public bool rest;
        }

        private readonly List<B> _list = new List<B>();

        public void AddShard(float x, float y, float vx, float vy, float g, float drag, float bounce, float life, float a, float va, float s, uint c)
        {
            _list.Add(new B { kind = Kind.Shard, x = x, y = y, vx = vx, vy = vy, g = g, drag = drag, bounce = bounce, life = life, max = life, a = a, va = va, s = s, c = c });
        }

        public void AddDrip(float x, float y, float vy, float g, float life, uint c)
        {
            _list.Add(new B { kind = Kind.Drip, x = x, y = y, vy = vy, g = g, life = life, max = life, c = c });
        }

        public void Update(float dt)
        {
            for (int i = _list.Count - 1; i >= 0; i--)
            {
                var b = _list[i];
                if ((b.life -= dt) <= 0)
                {
                    _list.RemoveAt(i);
                    continue;
                }
                if (b.rest) continue;
                b.vy += 950f * b.g * dt;
                b.vx -= b.vx * b.drag * dt;
                b.vy -= b.vy * b.drag * dt;
                b.x += b.vx * dt;
                b.y += b.vy * dt;
                b.a += b.va * dt;
                float floor = 0, sp = b.vy;
                if (b.g <= 0 || b.y < floor || sp <= 0) continue;
                b.y = floor - 0.01f;
                if (b.kind == Kind.Drip) b.life = 0;
                else if (b.bounce > 0 && sp > 70)
                {
                    b.vy = -sp * b.bounce;
                    b.vx *= 0.7f;
                    b.va *= 0.6f;
                }
                else
                {
                    b.rest = true;
                    b.vx = b.vy = 0;
                }
            }
        }

        public void Draw(JCY_Painter p)
        {
            foreach (var b in _list)
            {
                float a = Math.Min(1f, b.life / 0.4f), ca = JCY_Px.Cos(b.a), sa = JCY_Px.Sin(b.a);
                if (b.kind == Kind.Shard)
                {
                    for (float d = -b.s / 2; d <= b.s / 2; d += 0.5f)
                        p.Dot(b.x + ca * d, b.y + sa * d, d > b.s / 2 - 0.6f ? JCY_Px.White : b.c, a);
                }
                else
                {
                    p.Dot(b.x, b.y, b.c, a);
                    p.Dot(b.x, b.y - 1, b.c, a * 0.5f);
                }
            }
        }
    }

    /// <summary>잠깐 켜졌다 꺼지는 빛 (PixelFX Lights).</summary>
    public class JCY_Lights
    {
        private class L
        {
            public float x, y, r, k, life, max;
            public uint color;
        }

        private readonly List<L> _list = new List<L>();

        public void Add(float x, float y, float r, uint color, float k, float life)
        {
            _list.Add(new L { x = x, y = y, r = r, color = color, k = k, life = life, max = life });
        }

        public void Update(float dt)
        {
            for (int i = _list.Count - 1; i >= 0; i--)
                if ((_list[i].life -= dt) <= 0) _list.RemoveAt(i);
        }

        public void Draw(JCY_Painter p)
        {
            foreach (var l in _list)
            {
                float k = l.life / l.max;
                p.Glow(l.x, l.y, l.r * (0.55f + 0.45f * k), l.color, l.k * k * k);
            }
        }
    }
}
