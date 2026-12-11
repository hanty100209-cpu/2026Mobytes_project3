using System;
using System.Collections.Generic;
using JCY.CombatFX.Pixel;
using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// Effect_JCY 씬에서 17명의 평타·스킬 연출을 사이트처럼 돌려 보는 조작판. 실제 게임에는 넣지 않는다.
    /// 메뉴 JCY > 전투 연출 > 현재 씬에 스킬 미리보기 추가 로 구성된다.
    /// </summary>
    public class JCY_SkillFxPreview : MonoBehaviour
    {
        [Serializable]
        public class UnitSheet
        {
            public int id;
            public string displayName;
            public Sprite[] sprites;
        }

        [SerializeField] private JCY_CombatFxPlayer player;
        [Tooltip("캐릭터 발밑")]
        [SerializeField] private Transform caster;
        [SerializeField] private SpriteRenderer casterRenderer;
        [Tooltip("적 자리 (최대 3명)")]
        [SerializeField] private JCY_HitFlashFx[] enemies;
        [Tooltip("아군 자리 (지원 스킬용, 최대 2명)")]
        [SerializeField] private Transform[] allies;
        [SerializeField] private List<UnitSheet> units = new List<UnitSheet>();
        [SerializeField] private int selected = 6;
        [SerializeField] private bool skillMode = true;

        private JCY_CombatFxInstance _instance;
        private bool _playing = true;
        private bool _repeat;
        private float _speed = 1f;
        private int _targetCount = 3;
        private readonly float[] _speeds = { 0.25f, 0.5f, 1f, 1.5f };

        private void Start()
        {
            if (player != null) player.ApplyKnockback = true;
            Choose();
        }

        private UnitSheet Current => units.Count == 0 ? null : units[Mathf.Clamp(selected, 0, units.Count - 1)];

        private void Choose()
        {
            if (player == null || Current == null) return;
            if (_instance != null) player.Stop(_instance);
            _instance = null;

            int id = Current.id;
            var siteTargets = JCY_CombatPlan.SiteTargets(id, skillMode, _targetCount);
            bool friendly = skillMode && JCY_CombatPlan.IsFriendlySkill(id);

            // 사이트와 같은 자리에 대상 배치
            var targets = new List<JCY_FxTarget>();
            for (int i = 0; i < enemies.Length; i++)
            {
                bool use = !friendly && i < siteTargets.Count;
                enemies[i].gameObject.SetActive(use);
                if (!use) continue;
                enemies[i].transform.position = SiteToWorld(siteTargets[i]);
                targets.Add(new JCY_FxTarget(enemies[i].transform, enemies[i]));
            }
            for (int i = 0; i < allies.Length; i++)
            {
                bool use = friendly && i < siteTargets.Count;
                allies[i].gameObject.SetActive(use);
                if (!use) continue;
                allies[i].position = SiteToWorld(siteTargets[i]);
                targets.Add(new JCY_FxTarget(allies[i]));
            }

            _instance = player.Play(id, skillMode, caster.position, true, targets);
            if (_instance != null) _instance.Manual = true;
            _playing = true;
        }

        private Vector3 SiteToWorld(Vector2 site)
        {
            var c = JCY_CombatPlan.CasterPoint;
            float ppu = JCY_CombatFxPalette.FxPixelsPerUnit;
            var feet = caster.position;
            return new Vector3(feet.x + (site.x - c.x) / ppu, feet.y - (site.y - c.y) / ppu, feet.z);
        }

        private void Update()
        {
            if (_instance == null) return;
            if (_playing)
            {
                _instance.Time += Time.deltaTime * _speed;
                if (_instance.Time >= _instance.Plan.Duration)
                {
                    if (_repeat) _instance.Time = 0f;
                    else
                    {
                        _instance.Time = _instance.Plan.Duration;
                        _playing = false;
                    }
                }
            }
            UpdateCasterSprite();
        }

        private void UpdateCasterSprite()
        {
            var sheet = Current;
            if (casterRenderer == null || sheet == null || sheet.sprites == null || sheet.sprites.Length == 0) return;
            float t = _instance.Plan.EffectTime(_instance.Time);
            var frame = _instance.Plan.ActorFrame(t);
            Sprite sprite = null;
            if (frame.HasValue) sprite = FindByRect(sheet.sprites, frame.Value);
            if (sprite == null) sprite = FindByName(sheet.sprites, "_Idle_00") ?? sheet.sprites[0];
            casterRenderer.sprite = sprite;
        }

        private static Sprite FindByRect(Sprite[] sprites, Vector2Int sheetTopLeft)
        {
            foreach (var s in sprites)
            {
                if (s == null) continue;
                int texH = s.texture.height;
                if (Mathf.RoundToInt(s.rect.x) == sheetTopLeft.x && Mathf.RoundToInt(s.rect.y) == texH - sheetTopLeft.y - 64) return s;
            }
            return null;
        }

        private static Sprite FindByName(Sprite[] sprites, string suffix)
        {
            foreach (var s in sprites)
                if (s != null && s.name.EndsWith(suffix)) return s;
            return null;
        }

        private void OnGUI()
        {
            float scale = Mathf.Max(1f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));
            var unit = Current;
            if (unit == null) return;

            GUILayout.BeginArea(new Rect(12, 12, 430, 236), GUI.skin.box);
            string mode = skillMode ? JCY_CombatPlan.SkillNameOf(unit.id) : "일반 공격";
            GUILayout.Label($"<b>{unit.id} {unit.displayName}</b> · {mode}", new GUIStyle(GUI.skin.label) { richText = true });
            if (skillMode) GUILayout.Label(JCY_CombatPlan.DescriptionOf(unit.id), new GUIStyle(GUI.skin.label) { wordWrap = true });

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("◀ 이전")) { selected = (selected - 1 + units.Count) % units.Count; Choose(); }
            if (GUILayout.Button("다음 ▶")) { selected = (selected + 1) % units.Count; Choose(); }
            bool attack = GUILayout.Toggle(!skillMode, "일반 공격", GUI.skin.button);
            bool skill = GUILayout.Toggle(skillMode, "스킬", GUI.skin.button);
            if (attack && skillMode) { skillMode = false; Choose(); }
            else if (skill && !skillMode) { skillMode = true; Choose(); }
            GUILayout.EndHorizontal();

            GUILayout.BeginHorizontal();
            if (GUILayout.Button(_playing ? "일시정지" : "재생"))
            {
                if (!_playing && _instance != null && _instance.Time >= _instance.Plan.Duration) _instance.Time = 0;
                _playing = !_playing;
            }
            if (GUILayout.Button("처음부터")) Choose();
            _repeat = GUILayout.Toggle(_repeat, "반복", GUI.skin.button);
            foreach (float s in _speeds)
                if (GUILayout.Toggle(Mathf.Approximately(_speed, s), $"{s}x", GUI.skin.button) && !Mathf.Approximately(_speed, s)) _speed = s;
            GUILayout.EndHorizontal();

            if (unit.id == 2015 && skillMode)
            {
                GUILayout.BeginHorizontal();
                GUILayout.Label("대상 수", GUILayout.Width(50));
                for (int n = 1; n <= 3; n++)
                    if (GUILayout.Toggle(_targetCount == n, $"적 {n}명", GUI.skin.button) && _targetCount != n) { _targetCount = n; Choose(); }
                GUILayout.EndHorizontal();
            }

            if (_instance != null)
            {
                float duration = _instance.Plan.Duration;
                GUILayout.BeginHorizontal();
                float next = GUILayout.HorizontalSlider(_instance.Time, 0f, duration);
                if (!Mathf.Approximately(next, _instance.Time))
                {
                    _instance.Time = next;
                    _playing = false;
                }
                GUILayout.Label($"{_instance.Time:0.00} / {duration:0.00}s", GUILayout.Width(90));
                GUILayout.EndHorizontal();
            }
            GUILayout.EndArea();
        }
    }
}
