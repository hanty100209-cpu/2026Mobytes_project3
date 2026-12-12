using System;

namespace JCY.CombatFX.Pixel
{
    /// <summary>
    /// 전투 연출 미리보기 사이트(PixelFX)의 수학·색 도우미를 그대로 옮긴 것.
    /// 색은 uint 한 칸에 r | g&lt;&lt;8 | b&lt;&lt;16 | a&lt;&lt;24 (Color32 메모리 배치와 같다).
    /// </summary>
    public static class JCY_Px
    {
        public const float TAU = (float)(Math.PI * 2);
        public const float PI = (float)Math.PI;

        public static readonly uint White = Hex("#ffffff");

        private static readonly float[] Bayer = BuildBayer();

        private static float[] BuildBayer()
        {
            int[] order = { 0, 8, 2, 10, 12, 4, 14, 6, 3, 11, 1, 9, 15, 7, 13, 5 };
            var result = new float[16];
            for (int i = 0; i < 16; i++) result[i] = (order[i] + 0.5f) / 16f;
            return result;
        }

        public static float BayerAt(int sx, int sy) => Bayer[((sy & 3) << 2) | (sx & 3)];

        // ---- 수학
        public static float Clamp(float x, float a = 0f, float b = 1f) => x < a ? a : x > b ? b : x;
        public static float Seg(float t, float t0, float t1) => Clamp((t - t0) / (t1 - t0));

        public static float Smooth(float e0, float e1, float x)
        {
            float t = Seg(x, e0, e1);
            return t * t * (3 - 2 * t);
        }

        public static float Mix(float a, float b, float t) => a + (b - a) * t;
        public static float Progress(float age, float length) => Clamp(age / length);
        public static float Fade(float age, float length) => 1f - Progress(age, length);

        /// <summary>JS 의 Math.round (0.5 는 위로).</summary>
        public static int Round(float x) => (int)Math.Floor(x + 0.5);
        public static int Floor(float x) => (int)Math.Floor(x);
        public static int Ceil(float x) => (int)Math.Ceiling(x);

        public static float Sin(float x) => (float)Math.Sin(x);
        public static float Cos(float x) => (float)Math.Cos(x);
        public static float Sqrt(float x) => (float)Math.Sqrt(x);
        public static float Pow(float x, float y) => (float)Math.Pow(x, y);
        public static float Atan2(float y, float x) => (float)Math.Atan2(y, x);
        public static float Hypot(float x, float y) => (float)Math.Sqrt(x * x + y * y);
        public static float Abs(float x) => x < 0 ? -x : x;
        public static float Sign(float x) => x > 0 ? 1f : x < 0 ? -1f : 0f;

        public static float OutExpo(float t) => t >= 1f ? 1f : 1f - (float)Math.Pow(2, -10 * t);

        public static float OutBack(float t, float s = 1.70158f)
        {
            if (t <= 0) return 0;
            if (t >= 1) return 1;
            return 1 + (s + 1) * Pow(t - 1, 3) + s * Pow(t - 1, 2);
        }

        /// <summary>미리보기 화면 쪽에서 쓰는 사인 기반 난수 (rnd).</summary>
        public static float Rnd(double n)
        {
            double value = Math.Sin(n * 78.233 + 2.918) * 43758.5453;
            return (float)(value - Math.Floor(value));
        }

        // ---- 해시 난수 (PixelFX hash / rand)
        public static uint Hash(int a, int b)
        {
            uint h = 2654435769u;
            h = Mix32(h, a);
            h = Mix32(h, b);
            return h;
        }

        private static uint Mix32(uint h, int n)
        {
            unchecked
            {
                h = (h ^ (uint)n) * 2246822507u;
                h ^= h >> 13;
                h *= 3266489909u;
                h ^= h >> 16;
            }
            return h;
        }

        public static float Rand(int a, int b) => Hash(a, b) / 4294967296f;

        // ---- 색
        public static uint Rgb(float r, float g, float b)
        {
            uint R = (uint)((int)r & 255), G = (uint)((int)g & 255), B = (uint)((int)b & 255);
            return 0xff000000u | (B << 16) | (G << 8) | R;
        }

        public static int Red(uint c) => (int)(c & 255);
        public static int Green(uint c) => (int)((c >> 8) & 255);
        public static int Blue(uint c) => (int)((c >> 16) & 255);

        public static uint Hex(string h)
        {
            string s = h.Replace("#", "");
            if (s.Length == 3) s = new string(new[] { s[0], s[0], s[1], s[1], s[2], s[2] });
            int v = Convert.ToInt32(s.Substring(0, 6), 16);
            return Rgb((v >> 16) & 255, (v >> 8) & 255, v & 255);
        }

        public static uint MixColor(uint a, uint b, float t)
        {
            t = Clamp(t);
            return Rgb(Red(a) + (Red(b) - Red(a)) * t, Green(a) + (Green(b) - Green(a)) * t, Blue(a) + (Blue(b) - Blue(a)) * t);
        }

        public static uint Scale(uint c, float k) =>
            Rgb(Math.Min(255f, Red(c) * k), Math.Min(255f, Green(c) * k), Math.Min(255f, Blue(c) * k));

        public static uint[] Ramp(params string[] hexes)
        {
            var r = new uint[hexes.Length];
            for (int i = 0; i < hexes.Length; i++) r[i] = Hex(hexes[i]);
            return r;
        }

        /// <summary>색표를 n 단계로 늘이거나 줄인다.</summary>
        public static uint[] Fit(uint[] r, int n)
        {
            if (r.Length == n) return r;
            var result = new uint[n];
            for (int i = 0; i < n; i++) result[i] = r[Round(i * (r.Length - 1) / (float)Math.Max(1, n - 1))];
            return result;
        }
    }

    /// <summary>PixelFX 의 Rng (같은 씨앗이면 같은 결과).</summary>
    public class JCY_Rng
    {
        private uint _s;

        public JCY_Rng(int seed = 1)
        {
            _s = (uint)seed;
            if (_s == 0) _s = 1;
        }

        public float Next()
        {
            unchecked
            {
                uint t = _s = _s + 1831565813u;
                t = (t ^ (t >> 15)) * (t | 1u);
                t ^= t + (t ^ (t >> 7)) * (t | 61u);
                return (t ^ (t >> 14)) / 4294967296f;
            }
        }

        public float Range(float a, float b) => a + (b - a) * Next();
        public int Int(int a, int b) => (int)Math.Floor(Range(a, b + 1));
        public bool Chance(float p) => Next() < p;
        public float Sign() => Next() < 0.5f ? -1f : 1f;
        public T Pick<T>(T[] list) => list[(int)Math.Floor(Next() * list.Length)];
        public T Pick<T>(System.Collections.Generic.List<T> list) => list[(int)Math.Floor(Next() * list.Count)];
    }
}
