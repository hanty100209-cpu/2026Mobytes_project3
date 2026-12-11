using System;
using System.Collections.Generic;
using UnityEngine;

namespace JCY.CombatFX.Pixel
{
    /// <summary>
    /// 사이트 createPlan 을 옮긴 것: 캐릭터·평타/스킬·대상 위치로 "언제 무엇이 어디에" 를 정한다.
    /// 좌표는 연출 픽셀, y 아래로 증가, 캐릭터는 항상 오른쪽을 본다고 가정한 지역 좌표.
    /// (왼쪽을 볼 때는 재생기가 화면을 좌우로 뒤집는다.)
    /// </summary>
    public class JCY_CombatPlan
    {
        // ---------------------------------------------------------------- 데이터

        public class Status
        {
            public string Key;
            public float Length;
            public float Interval;
            public string Tone;
            public bool Primary;

            public Status(string key, float length, string tone, float interval = 0f, bool primary = false)
            {
                Key = key;
                Length = length;
                Tone = tone;
                Interval = interval;
                Primary = primary;
            }
        }

        public class Hit
        {
            public int Target;
            public float At;
            public Vector2 End;
            public float Strength;
            public bool Damaging;
            public List<Status> Statuses = new List<Status>();
            public float Push;
        }

        public class Shot
        {
            public float Start;
            public float Travel;
            public Vector2 End;
            public float Strength;
            public float Arc;
        }

        public class TileSpec
        {
            public string Tag; // "slash" | "frost"
            public float X, Y, Scale, At, Length;
            public float First;
            public float Last; // NaN 이면 타일 전체 길이
            public float Light;
            public float Radius;
        }

        private readonly struct UnitInfo
        {
            public readonly string Signature, Tone, Description, SkillName;
            public readonly bool Flight, Clean;
            public readonly int WeaponEdge;

            public UnitInfo(string signature, string tone, string skillName, string description, bool flight, int weaponEdge, bool clean)
            {
                Signature = signature;
                Tone = tone;
                SkillName = skillName;
                Description = description;
                Flight = flight;
                WeaponEdge = weaponEdge;
                Clean = clean;
            }
        }

        private static readonly Dictionary<int, UnitInfo> Units = new Dictionary<int, UnitInfo>
        {
            { 2001, new UnitInfo("guard", "cyan", "방패 밀치기", "가장 가까운 적 1명을 밀쳐냅니다.", false, 0, true) },
            { 2002, new UnitInfo("pierce", "rose", "찌르기", "적 1명을 한 번 찌릅니다.", false, 0, true) },
            { 2003, new UnitInfo("volley", "green", "삼연사", "적 1명에게 화살 3발을 시차를 두고 쏩니다.", true, 45, false) },
            { 2004, new UnitInfo("burst", "brass", "이연사", "적 1명에게 화살 2발을 시차를 두고 쏩니다.", true, 46, false) },
            { 2005, new UnitInfo("bell", "gold", "재촉의 종", "아군 딜러 1명의 다음 스킬까지 남은 평타 횟수를 줄입니다.", true, 45, false) },
            { 2006, new UnitInfo("barrier", "jade", "비취 결계", "가까운 적 최대 3명의 발을 묶습니다.", false, 0, true) },
            { 2007, new UnitInfo("venom", "venom", "독니 찌르기", "적 1명을 찔러 3초간 중독시킵니다.", false, 0, true) },
            { 2008, new UnitInfo("comet", "frost", "서리꽃 결정", "최대 3명을 공격하고 주 대상만 얼립니다.", true, 47, false) },
            { 2009, new UnitInfo("rally", "flame", "진격의 깃발", "주변 아군 딜러의 평타 속도를 높입니다.", true, 47, false) },
            { 2010, new UnitInfo("potion", "jade", "증폭 물약", "주변 아군 딜러의 다음 공격 스킬 피해를 높입니다.", true, 45, false) },
            { 2011, new UnitInfo("dawn", "gold", "여명의 반격", "화면의 모든 적을 밀쳐내고 잠시 발을 묶습니다.", false, 0, true) },
            { 2012, new UnitInfo("brand", "frost", "혹한의 낙인", "화면의 모든 적을 잠시 얼리고 3초간 냉기 피해를 줍니다.", false, 0, true) },
            { 2013, new UnitInfo("cleave", "flame", "용염 가르기", "최대 3명을 베고 2초간 화상을 입힙니다.", false, 0, true) },
            { 2014, new UnitInfo("chain", "storm", "연쇄 낙뢰", "첫 적을 공격한 뒤 번개가 최대 두 번 튀며, 뒤로 갈수록 타격이 약해집니다.", false, 0, true) },
            { 2015, new UnitInfo("eclipse", "eclipse", "월식 집속탄", "최대 3명을 쏩니다. 맞히는 적이 적을수록 주 대상의 타격을 더 강하게 표시합니다.", true, 45, false) },
            { 2016, new UnitInfo("constellation", "eclipse", "별의 계시", "아군 딜러의 평타와 다음 공격 스킬을 강화하고 스킬 발동을 앞당깁니다.", true, 46, false) },
            { 2017, new UnitInfo("lance", "copper", "깊은 찌르기", "적 1명을 깊게 찌릅니다.", false, 0, true) },
        };

        public static IEnumerable<int> UnitIds => Units.Keys;
        public static bool HasUnit(int id) => Units.ContainsKey(id);
        public static string SkillNameOf(int id) => Units.TryGetValue(id, out var u) ? u.SkillName : "";
        public static string DescriptionOf(int id) => Units.TryGetValue(id, out var u) ? u.Description : "";
        public static bool IsRanged(int id) => Units.TryGetValue(id, out var u) && u.Flight;

        // 미리보기 사이트 기준 위치 (캐릭터 발밑 = (106, 150))
        public static readonly Vector2 CasterPoint = new Vector2(106, 150);
        private static readonly Vector2 Near = new Vector2(161, 149);
        private static readonly Vector2 Main = new Vector2(248, 149);
        private static readonly Vector2 Upper = new Vector2(295, 109);
        private static readonly Vector2 Lower = new Vector2(319, 156);
        private static readonly Vector2 Friend = new Vector2(176, 117);
        private static readonly Vector2 ExtraFriend = new Vector2(214, 153);

        public const float AttackRelease = 0.25f;     // unit.attack[3][0]
        public const float CastRelease = 0.16666667f;  // unit.cast[2][0]

        private static readonly HashSet<string> SupportKinds = new HashSet<string> { "bell", "rally", "potion", "constellation" };
        private static readonly HashSet<string> NoDamageKinds = new HashSet<string> { "barrier", "dawn", "brand" };
        private static readonly HashSet<string> RangedKinds = new HashSet<string> { "shot", "volley", "burst", "comet", "eclipse", "potion" };

        private static List<Status> TimedStatus(string kind)
        {
            switch (kind)
            {
                case "barrier": return new List<Status> { new Status("root", 2f, "jade") };
                case "venom": return new List<Status> { new Status("poison", 3f, "venom", 0.5f) };
                case "comet": return new List<Status> { new Status("freeze", 1.5f, "frost", 0f, true) };
                case "dawn": return new List<Status> { new Status("root", 1.18f, "gold") };
                case "brand": return new List<Status> { new Status("freeze", 1f, "frost"), new Status("chill", 3f, "frost", 0.5f) };
                case "cleave": return new List<Status> { new Status("burn", 2f, "flame", 0.5f) };
                case "bell": return new List<Status> { new Status("ready", 1.05f, "gold") };
                case "rally": return new List<Status> { new Status("speed", 1.24f, "flame") };
                case "potion": return new List<Status> { new Status("power", 1.24f, "plum") };
                case "constellation": return new List<Status> { new Status("star", 1.36f, "eclipse"), new Status("advance", 0.7f, "gold") };
                default: return new List<Status>();
            }
        }

        /// <summary>피격 셰이더 빛 띠 방향 (사이트 기준, 화면 y 아래). 없으면 원형.</summary>
        public static Vector2 ContactDirection(string kind)
        {
            switch (kind)
            {
                case "cleave": return new Vector2(0.76f, -0.65f);
                case "pierce": case "lance": case "volley": case "burst": return new Vector2(1, 0);
                case "comet": case "brand": case "chain": return new Vector2(0, 1);
                case "venom": return new Vector2(0, -1);
                default: return Vector2.zero;
            }
        }

        // ---------------------------------------------------------------- 계획 내용

        public int UnitId;
        public string Kind, Signature, Tone;
        public float Release;
        public bool IsSkill, Friendly, Ranged;
        public Vector2 Caster;
        public List<Vector2> Targets = new List<Vector2>();
        public List<Hit> Hits = new List<Hit>();
        public List<Shot> Shots = new List<Shot>();
        public List<TileSpec> Tiles = new List<TileSpec>();
        public Vector2 Muzzle;
        public float Freeze, HoldAt, Boost, Duration;

        /// <summary>사이트처럼 대상이 놓이는 위치 (미리보기용). friendly 면 아군 자리.</summary>
        public static List<Vector2> SiteTargets(int unitId, bool isSkill, int targetCount = 3)
        {
            if (!Units.TryGetValue(unitId, out var unit)) return new List<Vector2> { Near };
            string kind = KindOf(unit, isSkill);
            bool ranged = RangedKinds.Contains(kind);
            bool friendly = isSkill && SupportKinds.Contains(kind);
            var targets = new List<Vector2> { Near };
            if (ranged || kind == "chain") targets = new List<Vector2> { Main };
            if (kind == "comet" || kind == "chain" || kind == "eclipse") targets = new List<Vector2> { Main, Upper, Lower };
            if (kind == "eclipse") targets = targets.GetRange(0, Mathf.Clamp(targetCount, 1, 3));
            if (kind == "cleave") targets = new List<Vector2> { new Vector2(177, 149), new Vector2(206, 119), new Vector2(221, 158) };
            if (kind == "barrier") targets = new List<Vector2> { Near, new Vector2(203, 117), new Vector2(223, 155) };
            if (kind == "dawn") targets = new List<Vector2> { Near, new Vector2(218, 114), new Vector2(268, 153) };
            if (kind == "brand") targets = new List<Vector2> { new Vector2(220, 149), new Vector2(267, 123), new Vector2(302, 155) };
            if (kind == "lance") targets = new List<Vector2> { new Vector2(180, 149) };
            if (friendly) targets = kind == "bell" ? new List<Vector2> { Friend } : new List<Vector2> { Friend, ExtraFriend };
            return targets;
        }

        /// <summary>평타/스킬 종류 이름.</summary>
        public static string KindOf(int unitId, bool isSkill) => Units.TryGetValue(unitId, out var u) ? KindOf(u, isSkill) : "poke";

        private static string KindOf(UnitInfo unit, bool isSkill)
        {
            if (isSkill) return unit.Signature;
            if (unit.Flight) return "shot";
            switch (unit.Signature)
            {
                case "guard": case "barrier": case "dawn": case "brand": return "bash";
                case "cleave": return "ignisSwing";
                case "chain": return "cut";
                default: return "poke";
            }
        }

        public static bool IsFriendlySkill(int unitId) => Units.TryGetValue(unitId, out var u) && SupportKinds.Contains(u.Signature);

        /// <param name="targets">대상 발밑 위치 (지역 좌표). 적이면 적, 아군 스킬이면 아군.</param>
        public static JCY_CombatPlan Create(int unitId, bool isSkill, IList<Vector2> targets)
        {
            if (!Units.TryGetValue(unitId, out var unit)) throw new ArgumentException($"모르는 캐릭터 id: {unitId}");
            if (targets == null || targets.Count == 0) throw new ArgumentException("대상이 없어요.");

            var plan = new JCY_CombatPlan { UnitId = unitId, IsSkill = isSkill, Caster = CasterPoint };
            string signature = unit.Signature;
            string kind = KindOf(unit, isSkill);
            plan.Kind = kind;
            plan.Signature = signature;
            plan.Tone = kind == "bash" ? "whiteBash" : (!isSkill && signature == "venom" ? "plum" : unit.Tone);
            bool ranged = RangedKinds.Contains(kind);
            bool friendly = isSkill && SupportKinds.Contains(kind);
            bool damaging = !friendly && !NoDamageKinds.Contains(kind);
            bool closePose = unit.Clean && (kind == "guard" || kind == "pierce" || kind == "cleave" || kind == "lance");
            float release = isSkill ? CastRelease : AttackRelease;
            if (unitId == 2007 || (isSkill && closePose)) release = 0.23f;
            plan.Release = release;
            plan.Friendly = friendly;
            plan.Ranged = ranged;
            plan.Targets.AddRange(targets);

            var caster = CasterPoint;
            float muzzleX = unit.WeaponEdge > 0 ? (unit.WeaponEdge - 64 * 0.46875f) * 2 - 3 : 17;
            plan.Muzzle = new Vector2(caster.x + muzzleX, caster.y - (signature == "bell" || signature == "constellation" ? 25 : 22));

            int shotCount;
            switch (kind)
            {
                case "shot": shotCount = 1; break;
                case "volley": shotCount = 3; break;
                case "burst": shotCount = 2; break;
                case "comet": case "eclipse": shotCount = targets.Count; break;
                case "potion": shotCount = 1; break;
                default: shotCount = 0; break;
            }
            float shotGap = kind == "volley" ? 0.13f : kind == "burst" ? 0.15f : kind == "comet" ? 0.088f : kind == "eclipse" ? 0.1f : 0f;
            plan.Boost = kind == "eclipse" ? (3 - targets.Count) * 0.28f : 0f;

            float[] volleyHeights = { 21, 29, 17 };
            for (int i = 0; i < shotCount; i++)
            {
                int ti = i % targets.Count;
                var target = targets[ti];
                Vector2 end;
                if (kind == "potion")
                {
                    var b = targets.Count > 1 ? targets[1] : targets[0];
                    end = new Vector2(JCY_Px.Mix(targets[0].x, b.x, 0.5f), JCY_Px.Mix(targets[0].y, b.y, 0.5f) - 15);
                }
                else end = new Vector2(target.x - 6, target.y - (kind == "volley" ? volleyHeights[i % 3] : 21));
                float start = release + i * shotGap;
                float travel = kind == "potion" ? 0.29f : JCY_Px.Clamp(Vector2.Distance(end, plan.Muzzle) * 0.00155f, 0.16f, 0.3f);
                float strength = i == 0 ? 1 + plan.Boost : 1;
                if (kind == "potion")
                {
                    for (int a = 0; a < targets.Count; a++)
                        plan.Hits.Add(new Hit { Target = a, At = start + travel, End = new Vector2(targets[a].x, targets[a].y - 22), Strength = 1 });
                }
                else plan.Hits.Add(new Hit { Target = ti, At = start + travel, End = end, Strength = strength });
                plan.Shots.Add(new Shot { Start = start, Travel = travel, End = end, Strength = strength, Arc = kind == "potion" || (!isSkill && unitId == 2010) ? 30 : 0 });
            }

            if (!ranged)
            {
                float lead;
                switch (kind)
                {
                    case "brand": lead = 0.22f; break;
                    case "constellation": lead = 0.33f; break;
                    case "rally": lead = 0.14f; break;
                    case "bell": lead = 0.16f; break;
                    case "barrier": lead = 0.11f; break;
                    case "chain": lead = 0.085f; break;
                    case "cleave": lead = 0.058f; break;
                    case "dawn": lead = 0.068f; break;
                    default: lead = 0.022f; break;
                }
                float spread = kind == "chain" ? 0.105f : kind == "dawn" ? 0.042f : 0.031f;
                for (int i = 0; i < targets.Count; i++)
                    plan.Hits.Add(new Hit
                    {
                        Target = i, At = release + lead + i * spread, End = new Vector2(targets[i].x - 5, targets[i].y - 22),
                        Strength = kind == "chain" ? JCY_Px.Pow(0.7f, i) : 1
                    });
            }

            for (int i = 0; i < plan.Hits.Count; i++)
            {
                var hit = plan.Hits[i];
                hit.Damaging = damaging;
                if (isSkill)
                    foreach (var s in TimedStatus(kind))
                        if (!s.Primary || i == 0) hit.Statuses.Add(s);
                hit.Push = kind == "dawn" ? 20 : kind == "guard" ? 16 : 0;
            }

            if (kind == "brand")
            {
                // 사이트에서는 (263, 150) 고정. 게임에서는 대상들 가운데로 잡는다.
                float sx = 0, sy = 0;
                foreach (var t in targets)
                {
                    sx += t.x;
                    sy += t.y;
                }
                plan.Tiles.Add(new TileSpec { Tag = "frost", X = sx / targets.Count, Y = sy / targets.Count + 8, Scale = 0.68f, At = release - 0.01f, Length = 0.93f, First = 0, Last = 3.35f, Light = 0.36f });
            }
            if (kind == "cleave" || kind == "cut")
                plan.Tiles.Add(new TileSpec
                {
                    Tag = "slash", X = caster.x + 12, Y = caster.y, Scale = isSkill ? 1.04f : 0.72f, At = release - 0.02f, Length = isSkill ? 0.37f : 0.23f,
                    First = 0, Last = float.NaN, Light = isSkill ? 0.57f : 0.32f, Radius = isSkill ? 54 : 41
                });

            float firstHit = plan.Hits[0].At, finalHit = plan.Hits[plan.Hits.Count - 1].At;
            float statusEnd = 0;
            foreach (var h in plan.Hits)
                foreach (var s in h.Statuses)
                    statusEnd = Mathf.Max(statusEnd, h.At + s.Length);
            plan.Freeze = friendly || kind == "barrier" ? 0 : isSkill ? (kind == "cleave" || kind == "dawn" || kind == "lance" ? 0.075f : 0.043f) : 0.031f;
            plan.HoldAt = firstHit + 0.012f;
            plan.Duration = Mathf.Max(isSkill ? 1.27f : 0.83f, finalHit + (isSkill ? 0.74f : 0.34f), statusEnd + 0.13f) + plan.Freeze;
            return plan;
        }

        /// <summary>멈칫(히트스톱)을 반영한 연출 시간.</summary>
        public float EffectTime(float time) => time - Freeze * JCY_Px.Clamp((time - HoldAt) / (Freeze > 0 ? Freeze : 1));

        // ---------------------------------------------------------------- 캐릭터 프레임 (미리보기용)

        private static readonly float[] AttackTimes = { 0f, 0.083333336f, 0.16666667f, 0.25f, 0.33333334f, 0.41666666f };
        private static readonly Vector2Int[] AttackRects = { new Vector2Int(0, 64), new Vector2Int(64, 64), new Vector2Int(128, 64), new Vector2Int(192, 64), new Vector2Int(256, 64), new Vector2Int(320, 64) };
        private static readonly float[] CastTimes = { 0f, 0.083333336f, 0.16666667f, 0.25f, 0.33333334f, 0.41666666f, 0.5f, 0.5833333f };
        private static readonly Vector2Int[] CastRects = { new Vector2Int(0, 128), new Vector2Int(64, 64), new Vector2Int(128, 64), new Vector2Int(128, 64), new Vector2Int(128, 64), new Vector2Int(64, 64), new Vector2Int(320, 64), new Vector2Int(448, 128) };

        /// <summary>
        /// 이 시점에 캐릭터가 보여야 할 시트 프레임 위치 (시트 왼쪽 위 기준 x, y). 끝나면 null (대기 자세).
        /// 사이트의 drawActor 프레임 고르기를 옮긴 것.
        /// </summary>
        public Vector2Int? ActorFrame(float t)
        {
            if (!Units.TryGetValue(UnitId, out var unit)) return null;
            bool closePose = unit.Clean && (!IsSkill || UnitId == 2001 || UnitId == 2002 || UnitId == 2013 || UnitId == 2017);
            bool useAttack = UnitId == 2007 || closePose || !IsSkill;
            var rects = useAttack ? AttackRects : CastRects;
            float[] timing;
            if (UnitId == 2007) timing = IsSkill ? new[] { 0f, 0.06f, 0.16f, 0.23f, 0.27f, 0.38f } : new[] { 0f, 0.07f, 0.17f, 0.23f, 0.28f, 0.34f };
            else if (closePose) timing = new[] { 0f, 0.08f, 0.16f, Release, Release + 0.055f, Release + (Kind == "ignisSwing" ? 0.096f : 0.12f) };
            else timing = useAttack ? AttackTimes : CastTimes;
            float recover = timing[timing.Length - 1] + 0.11f;
            if (t >= recover || t < 0) return null;
            int index = 0;
            for (int i = 0; i < timing.Length; i++)
                if (t >= timing[i]) index = i;
            return rects[Mathf.Min(index, rects.Length - 1)];
        }
    }
}
