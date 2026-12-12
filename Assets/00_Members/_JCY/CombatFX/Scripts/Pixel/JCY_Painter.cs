using System;
using UnityEngine;

namespace JCY.CombatFX.Pixel
{
    /// <summary>도트 한 장: 색 버퍼 + 빛 버퍼. (ox, oy) 는 왼쪽 위 칸의 연출 좌표.</summary>
    public class JCY_PixelFrame
    {
        public int W { get; private set; }
        public int H { get; private set; }
        public int Ox;
        public int Oy;
        public uint[] Color { get; private set; }
        public uint[] Light { get; private set; }

        public JCY_PixelFrame(int w, int h, int ox = 0, int oy = 0)
        {
            Resize(w, h);
            Ox = ox;
            Oy = oy;
        }

        public void Resize(int w, int h)
        {
            w = Mathf.Max(1, w);
            h = Mathf.Max(1, h);
            if (Color != null && W == w && H == h) return;
            W = w;
            H = h;
            Color = new uint[w * h];
            Light = new uint[w * h];
        }

        public void Clear()
        {
            Array.Clear(Color, 0, Color.Length);
            Array.Clear(Light, 0, Light.Length);
        }
    }

    /// <summary>
    /// PixelFX Painter 를 옮긴 것. 좌표는 연출 픽셀, y 는 아래로 증가 (사이트와 같다).
    /// 이 프로젝트에서는 회전·반전을 쓰지 않으므로 그 변환은 뺐다.
    /// </summary>
    public class JCY_Painter
    {
        public struct ShadeOut
        {
            public uint c;
            public float a;
            public uint l;
            public float k;
        }

        public delegate void ShadeFn(float x, float y, ref ShadeOut o);

        private JCY_PixelFrame _frame;
        private int _w, _h, _ox, _oy;
        private uint[] _c, _l;

        public float LightK = 1f;

        public JCY_Painter Reset(JCY_PixelFrame frame)
        {
            _frame = frame;
            _w = frame.W;
            _h = frame.H;
            _ox = frame.Ox;
            _oy = frame.Oy;
            _c = frame.Color;
            _l = frame.Light;
            LightK = 1f;
            return this;
        }

        private static int Cell(float v) => (int)Math.Floor(v);

        // ---- 화면 칸에 직접 쓰기
        public void Put(int sx, int sy, uint c, float a = 1f)
        {
            if (c == 0) return;
            if (a < 1f && a <= JCY_Px.BayerAt(sx, sy)) return;
            int x = sx - _ox, y = sy - _oy;
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            _c[y * _w + x] = c;
        }

        public void Add(int sx, int sy, uint c, float k = 1f)
        {
            k *= LightK;
            if (k <= 4e-3f) return;
            int x = sx - _ox, y = sy - _oy;
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            int i = y * _w + x;
            uint d = _l[i];
            uint r = (uint)Math.Min(255, (int)((d & 255) + (c & 255) * k));
            uint g = (uint)Math.Min(255, (int)(((d >> 8) & 255) + ((c >> 8) & 255) * k));
            uint b = (uint)Math.Min(255, (int)(((d >> 16) & 255) + ((c >> 16) & 255) * k));
            _l[i] = 0xff000000u | (b << 16) | (g << 8) | r;
        }

        public void BlendPx(int sx, int sy, uint c, float a)
        {
            if (c == 0 || a <= 4e-3f) return;
            int x = sx - _ox, y = sy - _oy;
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            int i = y * _w + x;
            uint d = _c[i];
            float da = (d >> 24) / 255f, oa = a + da * (1 - a), k = a / oa;
            uint Ch(int s) => (uint)((int)(((c >> s) & 255) * k + ((d >> s) & 255) * (1 - k)) & 255);
            _c[i] = ((uint)((int)(oa * 255) & 255) << 24) | (Ch(16) << 16) | (Ch(8) << 8) | Ch(0);
        }

        public void Blend(float x, float y, uint c, float a) => BlendPx(Cell(x), Cell(y), c, a);

        /// <summary>반투명 원 (연기, 김).</summary>
        public void Disc(float cx, float cy, float r, uint c, float a)
        {
            if (r < 0.5f)
            {
                Blend(cx, cy, c, a);
                return;
            }
            Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy;
                if (dx * dx + dy * dy > r * r) return;
                BlendPx(sx, sy, c, a);
            });
        }

        // ---- 도트
        public void Px(float x, float y, uint c) => Put(Cell(x), Cell(y), c, 1f);

        public void Dot(float x, float y, uint c, float a = 1f)
        {
            if (a > 0) Put(Cell(x), Cell(y), c, a);
        }

        private delegate void EachFn(float x, float y, int sx, int sy);

        private void Each(float x0, float y0, float x1, float y1, EachFn fn)
        {
            int sx0 = Math.Max(Cell(Math.Min(x0, x1)), _ox), sx1 = Math.Min((int)Math.Ceiling(Math.Max(x0, x1)), _ox + _w - 1);
            int sy0 = Math.Max(Cell(Math.Min(y0, y1)), _oy), sy1 = Math.Min((int)Math.Ceiling(Math.Max(y0, y1)), _oy + _h - 1);
            for (int sy = sy0; sy <= sy1; sy++)
                for (int sx = sx0; sx <= sx1; sx++)
                    fn(sx + 0.5f, sy + 0.5f, sx, sy);
        }

        /// <summary>상자 안 픽셀마다 색을 정하는 함수 (PixelFX shade).</summary>
        public void Shade(float x0, float y0, float x1, float y1, ShadeFn fn)
        {
            Each(x0, y0, x1, y1, (lx, ly, sx, sy) =>
            {
                var o = new ShadeOut { c = 0, a = 1f, l = 0, k = 0 };
                fn(lx, ly, ref o);
                if (o.c != 0) Put(sx, sy, o.c, o.a);
                if (o.k > 0) Add(sx, sy, o.l != 0 ? o.l : o.c, o.k);
            });
        }

        // ---- 도형
        /// <summary>1픽셀 선 (브레젠험).</summary>
        public void Line(float x0, float y0, float x1, float y1, uint c, float a = 1f)
        {
            int sx = Cell(x0), sy = Cell(y0);
            int ex = Cell(x1), ey = Cell(y1);
            int dx = Math.Abs(ex - sx), dy = -Math.Abs(ey - sy);
            int stepx = sx < ex ? 1 : -1, stepy = sy < ey ? 1 : -1;
            int err = dx + dy;
            for (int guard = 0; guard < 4096; guard++)
            {
                Put(sx, sy, c, a);
                if (sx == ex && sy == ey) break;
                int e2 = 2 * err;
                if (e2 >= dy)
                {
                    err += dy;
                    sx += stepx;
                }
                if (e2 <= dx)
                {
                    err += dx;
                    sy += stepy;
                }
            }
        }

        public void Polyline(Vector2[] pts, uint c, float a = 1f)
        {
            for (int i = 1; i < pts.Length; i++) Line(pts[i - 1].x, pts[i - 1].y, pts[i].x, pts[i].y, c, a);
        }

        /// <summary>채운 다각형 (짝홀 규칙).</summary>
        public void Poly(Vector2[] pts, uint c, float a = 1f)
        {
            float x0 = float.PositiveInfinity, y0 = float.PositiveInfinity, x1 = float.NegativeInfinity, y1 = float.NegativeInfinity;
            foreach (var p in pts)
            {
                if (p.x < x0) x0 = p.x;
                if (p.x > x1) x1 = p.x;
                if (p.y < y0) y0 = p.y;
                if (p.y > y1) y1 = p.y;
            }
            int n = pts.Length;
            Shade(x0, y0, x1, y1, (float x, float y, ref ShadeOut o) =>
            {
                bool inside = false;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    float xi = pts[i].x, yi = pts[i].y, xj = pts[j].x, yj = pts[j].y;
                    if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
                }
                if (!inside) return;
                o.c = c;
                o.a = a;
            });
        }

        // ---- 빛
        /// <summary>둥근 빛: 가운데 k, 반지름 r 에서 0.</summary>
        public void Glow(float x, float y, float r, uint c, float k = 0.5f)
        {
            if (r < 1 || k <= 4e-3f) return;
            int x0 = Cell(x - r), x1 = (int)Math.Ceiling(x + r), y0 = Cell(y - r), y1 = (int)Math.Ceiling(y + r);
            for (int sy = y0; sy <= y1; sy++)
            {
                float dy = (sy + 0.5f - y) / r;
                for (int sx = x0; sx <= x1; sx++)
                {
                    float dx = (sx + 0.5f - x) / r, d = dx * dx + dy * dy;
                    if (d >= 1) continue;
                    float f = 1 - JCY_Px.Sqrt(d);
                    Add(sx, sy, c, f * f * k);
                }
            }
        }

        /// <summary>선분을 감싸는 빛.</summary>
        public void GlowLine(float ax, float ay, float bx, float by, float r, uint c, float k = 0.5f)
        {
            if (r < 1 || k <= 4e-3f) return;
            float dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy;
            if (l2 == 0) l2 = 1e-9f;
            int X0 = Cell(Math.Min(ax, bx) - r), X1 = (int)Math.Ceiling(Math.Max(ax, bx) + r);
            int Y0 = Cell(Math.Min(ay, by) - r), Y1 = (int)Math.Ceiling(Math.Max(ay, by) + r);
            for (int sy = Y0; sy <= Y1; sy++)
                for (int sx = X0; sx <= X1; sx++)
                {
                    float px = sx + 0.5f, py = sy + 0.5f, u = JCY_Px.Clamp(((px - ax) * dx + (py - ay) * dy) / l2);
                    float ex = ax + dx * u - px, ey = ay + dy * u - py, d = JCY_Px.Sqrt(ex * ex + ey * ey) / r;
                    if (d >= 1) continue;
                    float f = 1 - d;
                    Add(sx, sy, c, f * f * k);
                }
        }
    }
}
