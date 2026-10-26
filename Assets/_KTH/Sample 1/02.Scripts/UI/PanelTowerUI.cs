using _KTH.Sample_1._02.Scripts.Data;
using _KTH.Sample_1._02.Scripts.Game.Combat.Towers;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH.Sample_1._02.Scripts.UI
{
    public class PanelTowerUI : MonoBehaviour
    {
        [SerializeField] private Image towerIcon;
        [SerializeField] private TextMeshProUGUI dmgText;
        [SerializeField] private TextMeshProUGUI rateText;
        [SerializeField] private TextMeshProUGUI rangeText;
        [SerializeField] private TextMeshProUGUI levelText;
        [SerializeField] private Button upgradeBtn;
        [SerializeField] private Button sellBtn;

        public void Show()
        {
            gameObject.SetActive(true);
        }
        public void Hide()
        {
            gameObject.SetActive(false);
        }
        private void SetUp(TowerLevelData data)
        {
            towerIcon.sprite = data.towerIcon;
            dmgText.SetText($"Damage: {data.damage}");
            rateText.SetText($"Rate: {data.rate}");
            rangeText.SetText($"Range: {data.detectRange}");
            levelText.SetText($"level: {data.level}");
        }

        public void SetTower(Tower tower)
        {
            upgradeBtn.onClick.RemoveAllListeners();
            upgradeBtn.onClick.AddListener(() =>
            {
                tower.LevelUp();
                SetUp(tower.towerData.levelDataList[tower.level-1]);
            });
            sellBtn.onClick.RemoveAllListeners();
            sellBtn.onClick.AddListener(() =>
            {
            });
        }
    }
}