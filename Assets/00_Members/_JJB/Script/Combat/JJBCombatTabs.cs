using System;
using _00_Members._JJB.Script;
using _KTH._02_Scripts.Loading;
using _KTH._02_Scripts.ShopItems;
using UnityEngine;
using UnityEngine.UI;

namespace _JJB.Script
{
    public sealed class JJBCombatTabs : MonoBehaviour
    {
        [SerializeField] private GameObject[] contents;
        [SerializeField] private Image[] tabImages;
        [SerializeField] private StageData standaloneStage;

        private static readonly Color32 Active = new(18, 177, 213, 255);
        private static readonly Color32 Inactive = new(0, 0, 0, 255);

        private void Start()
        {
            JJBWaveManager.Instance.OnWaveStarted += (JJBWaveData data, Action act) => gameObject.SetActive(false);
            JJBWaveManager.Instance.OnWaveCleared += (int a, int b) => gameObject.SetActive(true);
            Select(1);
            var loader = FindAnyObjectByType<LoadManager>();
            if (loader != null && loader.CurrentStageData != null)
                return;
        }

        public void Select(int index)
        {
            if (index < 0 || index >= contents.Length)
                return;

            for (int i = 0; i < contents.Length; i++)
            {
                contents[i].SetActive(i == index);
                tabImages[i].color = i == index ? Active : Inactive;
            }
        }
    }
}
