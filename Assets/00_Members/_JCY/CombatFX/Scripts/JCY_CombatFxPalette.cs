using System.Collections.Generic;
using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>평타 발사체 모양.</summary>
    public enum JCY_ShotShape
    {
        Orb = 0,        // 구슬 (벨, 엠버, 아스트라)
        Arrow = 1,      // 화살 - 삼연사형 (파인, 루나)
        ArrowBurst = 2, // 화살 - 이연사형 (브라스)
        Crystal = 3,    // 결정 (코발트)
        Potion = 4,     // 포물선 물약 (브라이어)
    }

    /// <summary>캐릭터 한 명의 평타 발사 연출 설정. 길이 단위는 모두 연출 픽셀.</summary>
    public readonly struct JCY_BasicShotStyle
    {
        public readonly JCY_ShotShape Shape;
        public readonly string Tone;
        public readonly float HeadLengthPx;
        public readonly float ArcPx;
        public readonly Vector2 MuzzleOffsetPx; // 캐릭터 발밑 기준, 오른쪽을 볼 때

        public JCY_BasicShotStyle(JCY_ShotShape shape, string tone, float headLengthPx, float arcPx, Vector2 muzzleOffsetPx)
        {
            Shape = shape;
            Tone = tone;
            HeadLengthPx = headLengthPx;
            ArcPx = arcPx;
            MuzzleOffsetPx = muzzleOffsetPx;
        }
    }

    /// <summary>
    /// 전투 연출 미리보기 사이트의 색표와 캐릭터별 평타 설정을 옮겨 둔 곳.
    /// 색표는 어두운 색(0) 부터 가장 밝은 색(6) 까지 7단계.
    /// </summary>
    public static class JCY_CombatFxPalette
    {
        public const float FxPixelsPerUnit = 64f; // 캐릭터 스프라이트(32 PPU) 한 픽셀 = 연출 2픽셀
        public const float HitLength = 0.16f;
        public const float PushLength = 0.125f;
        public const float BasicPushPx = 4f;
        public const float KickLength = 0.11f;
        public const float BasicKickPx = 1.1f;

        private static readonly Dictionary<string, string[]> HexRamps = new Dictionary<string, string[]>
        {
            { "steel",     new[] { "#243442", "#42576b", "#677f9b", "#8eacba", "#c0d8da", "#edf4f2", "#ffffff" } },
            { "whiteBash", new[] { "#414141", "#707070", "#9a9a9a", "#bfbfbf", "#dddddd", "#f5f5f5", "#ffffff" } },
            { "cyan",      new[] { "#113745", "#1b6172", "#258d9f", "#59bdc9", "#9ae3eb", "#cbf5fa", "#f3ffff" } },
            { "rose",      new[] { "#40182b", "#772a49", "#aa3c5d", "#e36e82", "#ffa3ac", "#ffcfcd", "#fff3e9" } },
            { "green",     new[] { "#1a3526", "#2b5d36", "#438944", "#79b958", "#aee681", "#d6f5ae", "#f6ffdf" } },
            { "brass",     new[] { "#38251f", "#7c452c", "#ac6834", "#d19b4b", "#f3c66f", "#ffe5a6", "#fff8df" } },
            { "gold",      new[] { "#402c28", "#76512e", "#b67b39", "#edab4b", "#ffd873", "#ffeda0", "#fffbe3" } },
            { "jade",      new[] { "#193b35", "#1c6654", "#2c9774", "#4ccc9a", "#96f2c1", "#ceffe6", "#effff9" } },
            { "plum",      new[] { "#281d3b", "#493162", "#6d4890", "#9a69c1", "#cb9de7", "#eed4f4", "#fff0fa" } },
            { "venom",     new[] { "#273d32", "#446a41", "#78a244", "#a3ce5f", "#d2ef86", "#e6fcc0", "#fbffdf" } },
            { "frost",     new[] { "#253a61", "#3b6294", "#5a9fca", "#7ccee8", "#a3e8fb", "#d9f4ff", "#f4ffff" } },
            { "flame",     new[] { "#381a29", "#7a292c", "#ad412d", "#ed702e", "#ffad4d", "#ffe190", "#fff5ce" } },
            { "storm",     new[] { "#1c234e", "#3a4f9b", "#5478d7", "#70b8ff", "#b6ddff", "#e1efff", "#f7f9ff" } },
            { "eclipse",   new[] { "#201d3a", "#453052", "#71558a", "#ae89c9", "#e2b674", "#ffe3ab", "#fff8e4" } },
            { "copper",    new[] { "#482a22", "#74442d", "#a8633a", "#d58755", "#f7a874", "#ffd2a5", "#fff1d9" } },
        };

        private static readonly Dictionary<string, Color[]> Ramps = new Dictionary<string, Color[]>();

        public static readonly Color CoreWhite = Hex("#fff7de");

        // 무기 끝 위치: 앞으로 (weaponEdge - 30) * 2 - 3 픽셀, 위로 22 (종·별자리 계열은 25) 픽셀.
        private static Vector2 Muzzle(int weaponEdge, float up = 22f) => new Vector2((weaponEdge - 30) * 2 - 3, up);

        private static readonly Dictionary<int, JCY_BasicShotStyle> BasicShots = new Dictionary<int, JCY_BasicShotStyle>
        {
            { 2003, new JCY_BasicShotStyle(JCY_ShotShape.Arrow,      "green",   14f, 0f,  Muzzle(45)) },      // 파인
            { 2004, new JCY_BasicShotStyle(JCY_ShotShape.ArrowBurst, "brass",   12f, 0f,  Muzzle(46)) },      // 브라스
            { 2005, new JCY_BasicShotStyle(JCY_ShotShape.Orb,        "gold",     8f, 0f,  Muzzle(45, 25f)) }, // 벨
            { 2008, new JCY_BasicShotStyle(JCY_ShotShape.Crystal,    "frost",    8f, 0f,  Muzzle(47)) },      // 코발트
            { 2009, new JCY_BasicShotStyle(JCY_ShotShape.Orb,        "flame",    8f, 0f,  Muzzle(47)) },      // 엠버
            { 2010, new JCY_BasicShotStyle(JCY_ShotShape.Potion,     "jade",     0f, 30f, Muzzle(45)) },      // 브라이어
            { 2015, new JCY_BasicShotStyle(JCY_ShotShape.Arrow,      "eclipse", 14f, 0f,  Muzzle(45)) },      // 루나
            { 2016, new JCY_BasicShotStyle(JCY_ShotShape.Orb,        "eclipse",  8f, 0f,  Muzzle(46, 25f)) }, // 아스트라
        };

        /// <summary>평타가 발사체인 캐릭터 id 목록.</summary>
        public static IEnumerable<int> RangedUnitIds => BasicShots.Keys;

        public static bool TryGetBasicShot(int unitId, out JCY_BasicShotStyle style) => BasicShots.TryGetValue(unitId, out style);

        /// <summary>7단계 색표의 16진 문자열. 없는 이름이면 steel.</summary>
        public static string[] HexRamp(string tone)
        {
            if (string.IsNullOrEmpty(tone) || !HexRamps.ContainsKey(tone)) tone = "steel";
            return HexRamps[tone];
        }

        /// <summary>7단계 색표. 없는 이름이면 steel.</summary>
        public static Color[] Ramp(string tone)
        {
            if (string.IsNullOrEmpty(tone) || !HexRamps.ContainsKey(tone)) tone = "steel";
            if (!Ramps.TryGetValue(tone, out var ramp))
            {
                var hexes = HexRamps[tone];
                ramp = new Color[hexes.Length];
                for (int i = 0; i < hexes.Length; i++) ramp[i] = Hex(hexes[i]);
                Ramps[tone] = ramp;
            }
            return ramp;
        }

        public static Color Hex(string hex)
        {
            return ColorUtility.TryParseHtmlString(hex, out var color) ? color : Color.magenta;
        }

        /// <summary>월드 좌표를 연출 픽셀 격자에 맞춘다.</summary>
        public static Vector3 Snap(Vector3 position)
        {
            position.x = Mathf.Round(position.x * FxPixelsPerUnit) / FxPixelsPerUnit;
            position.y = Mathf.Round(position.y * FxPixelsPerUnit) / FxPixelsPerUnit;
            return position;
        }
    }
}
