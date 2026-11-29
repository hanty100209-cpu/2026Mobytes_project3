using _KTH._02_Scripts.Loading;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public class StageUI : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI stageNameText;
        [SerializeField] private Image stagePreview;

        private int selectedStage = 1;

        private void Start()
        {
            SelectStage(1);
        }

        public void SelectStage(int stageNumber)
        {
            var stages = LoadManager.Instance.StageList.stageList;
            if (stageNumber < 1 || stageNumber > stages.Count)
                return;

            var stage = stages[stageNumber - 1];
            selectedStage = stageNumber;
            stageNameText.SetText(stage.stageName);
            stagePreview.sprite = stage.previewSprite;
        }

        public void PreviousStage() => SelectStage(selectedStage - 1);
        public void NextStage() => SelectStage(selectedStage + 1);

        public void StartBattle()
        {
            LoadManager.Instance.LoadStage(selectedStage);
        }
    }
}