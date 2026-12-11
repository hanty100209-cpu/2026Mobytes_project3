using System;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

namespace _KTH._02_Scripts.Loading
{
    public class LoadingUI : MonoBehaviour
    {
        [Serializable]
        private struct IdlePreview
        {
            public Animator animator;
            [Range(0f, 1f)] public float startPhase;
        }

        [Serializable]
        private struct UnitAnimator
        {
            public int unitId;
            public RuntimeAnimatorController controller;
        }

        private static readonly int IdleState = Animator.StringToHash("Base Layer.Idle");

        [SerializeField] private Slider _progressBar;
        [SerializeField] private TipList tips;
        [SerializeField] private TextMeshProUGUI tipText;
        [SerializeField] private TextMeshProUGUI progressText;
        [SerializeField] private IdlePreview[] characterIdles = Array.Empty<IdlePreview>();

        [SerializeField] private UnitDataListSO unitList;
        [SerializeField] private UnitAnimator[] unitAnimators = Array.Empty<UnitAnimator>();

        private LoadManager loadManager;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
        }

        private void Start()
        {
            loadManager = LoadManager.Instance;
            loadManager.OnProgressChanged += UpdateProgress;
            BindRandomUnits(unitList?.unitList);
            loadManager.StartLoadingProcess();

            if (tips != null && tips.list != null && tips.list.Length > 0 && tipText != null)
            {
                TipData tip = tips.list[Random.Range(0, tips.list.Length)];
                if (tip != null)
                    tipText.SetText(L10n.Get("loading_tip", "팁: {0}", tip.LocalizedDescription));
            }
        }

        private void BindRandomUnits(IReadOnlyList<UnitDataSO> units)
        {
            var candidates = new List<RuntimeAnimatorController>();
            var addedIds = new HashSet<int>();

            if (units != null)
            {
                foreach (var unit in units)
                {
                    if (unit == null || !unit.IsUnit || !addedIds.Add(unit.ID)) continue;

                    var entry = Array.Find(unitAnimators, item => item.unitId == unit.ID);
                    if (entry.controller != null)
                        candidates.Add(entry.controller);
                }
            }

            foreach (var slot in characterIdles)
            {
                var animator = slot.animator;
                if (animator == null) continue;

                if (candidates.Count == 0)
                {
                    animator.gameObject.SetActive(false);
                    continue;
                }

                int index = Random.Range(0, candidates.Count);
                animator.runtimeAnimatorController = candidates[index];
                candidates.RemoveAt(index);

                animator.gameObject.SetActive(true);
                animator.Play(IdleState, 0, slot.startPhase);
                animator.Update(0f);
            }
        }

        private void OnDestroy()
        {
            if (loadManager != null)
                loadManager.OnProgressChanged -= UpdateProgress;
        }

        private void UpdateProgress(float value)
        {
            if (_progressBar != null)
            {
                progressText.SetText($"{value * 100:0}%");
                _progressBar.value = value;
            }
        }
    }
}
