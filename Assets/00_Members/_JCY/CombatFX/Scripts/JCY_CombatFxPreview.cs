using System;
using System.Collections.Generic;
using UnityEngine;

namespace JCY.CombatFX
{
    /// <summary>
    /// 테스트 씬에서 평타 연출을 버튼으로 재생해 보는 용도. 실제 게임에는 넣지 않는다.
    /// 메뉴 JCY > 전투 연출 > 평타 미리보기 씬 만들기 로 자동 구성할 수 있다.
    /// </summary>
    public class JCY_CombatFxPreview : MonoBehaviour
    {
        [Serializable]
        public class UnitEntry
        {
            public int id;
            public string displayName;
            public Sprite sprite;
        }

        [SerializeField] private JCY_BasicAttackFx fx;
        [Tooltip("캐릭터 발밑 위치")]
        [SerializeField] private Transform caster;
        [SerializeField] private SpriteRenderer casterRenderer;
        [SerializeField] private bool casterFacesRight = true;
        [SerializeField] private JCY_HitFlashFx[] targets;
        [SerializeField] private List<UnitEntry> units = new List<UnitEntry>();
        [SerializeField] private int selected;
        [SerializeField] private bool repeat;
        [Tooltip("반복 재생 간격(초). 사이트의 평타 한 번 길이는 약 0.83초")]
        [SerializeField] private float repeatInterval = 0.83f;

        private float _timer;
        private int _targetIndex;
        private float _speed = 1f;

        private void Start() => ApplyUnit();

        private void Update()
        {
            if (!repeat) return;
            _timer += Time.deltaTime;
            if (_timer >= repeatInterval)
            {
                _timer = 0f;
                FireOnce();
            }
        }

        [ContextMenu("평타 한 발")]
        public void FireOnce()
        {
            if (fx == null || caster == null || units.Count == 0 || targets == null || targets.Length == 0) return;
            var unit = units[Mathf.Clamp(selected, 0, units.Count - 1)];
            var target = targets[_targetIndex % targets.Length];
            _targetIndex++;
            var muzzle = JCY_BasicAttackFx.MuzzleOf(unit.id, caster.position, casterFacesRight);
            fx.Fire(unit.id, muzzle, target);
        }

        private void Select(int delta)
        {
            if (units.Count == 0) return;
            selected = (selected + delta + units.Count) % units.Count;
            ApplyUnit();
        }

        private void ApplyUnit()
        {
            if (units.Count == 0) return;
            selected = Mathf.Clamp(selected, 0, units.Count - 1);
            if (casterRenderer != null && units[selected].sprite != null)
                casterRenderer.sprite = units[selected].sprite;
        }

        private void OnGUI()
        {
            float scale = Mathf.Max(1f, Screen.height / 720f);
            GUI.matrix = Matrix4x4.Scale(new Vector3(scale, scale, 1f));

            GUILayout.BeginArea(new Rect(12, 12, 340, 200), GUI.skin.box);
            string label = units.Count > 0 ? $"{units[selected].id}  {units[selected].displayName}" : "(캐릭터 없음)";
            GUILayout.Label($"평타 연출 미리보기 - {label}");

            GUILayout.BeginHorizontal();
            if (GUILayout.Button("◀ 이전")) Select(-1);
            if (GUILayout.Button("다음 ▶")) Select(1);
            GUILayout.EndHorizontal();

            if (GUILayout.Button("평타 발사", GUILayout.Height(32))) FireOnce();
            repeat = GUILayout.Toggle(repeat, " 반복 재생");

            GUILayout.BeginHorizontal();
            GUILayout.Label($"속도 {_speed:0.##}x", GUILayout.Width(80));
            float next = GUILayout.HorizontalSlider(_speed, 0.25f, 1.5f);
            next = Mathf.Round(next * 4f) / 4f;
            if (!Mathf.Approximately(next, _speed))
            {
                _speed = next;
                Time.timeScale = _speed;
            }
            GUILayout.EndHorizontal();
            GUILayout.EndArea();
        }

        private void OnDisable() => Time.timeScale = 1f;
    }
}
