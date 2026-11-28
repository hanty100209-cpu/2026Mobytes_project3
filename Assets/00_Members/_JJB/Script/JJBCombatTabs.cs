using _KTH._02_Scripts.Loading;
using UnityEngine;
using UnityEngine.UI;

namespace _JJB.Script
{
    public sealed class JJBCombatTabs : MonoBehaviour
    {
        [SerializeField] private GameObject[] contents;
        [SerializeField] private Image[] tabImages;
        [SerializeField] private SpawnManager_HTY placement;
        [SerializeField] private StageData standaloneStage;

        private static readonly Color32 Active = new(18, 177, 213, 255);
        private static readonly Color32 Inactive = new(43, 74, 112, 255);

        private void Start()
        {
            Select(1);
            var loader = FindAnyObjectByType<LoadManager>();
            if (loader != null && loader.CurrentStageData != null)
                return;

            placement.Init(standaloneStage.unitDataList.unitList);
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
