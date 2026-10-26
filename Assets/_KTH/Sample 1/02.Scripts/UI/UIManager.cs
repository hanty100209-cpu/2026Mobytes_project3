using System;
using _KTH.Sample_1._02.Scripts.Game.Combat.Towers;
using _KTH.Sample_1._02.Scripts.UI.PanelStageUI;
using CSILib.SoundManager.RunTime;

namespace _KTH.Sample_1._02.Scripts.UI
{
    public class UIManager : MonoSingleton<UIManager>
    {
        public PanelUI panelUI;
        public PanelTowerUI towerUI;

        private void Awake()
        {
            towerUI.Hide();
        }

        public void ShowTowerUI() => towerUI.Show();
        public void HideTowerUI() => towerUI.Hide();
        public void ShowPanelUI() => panelUI.Show();
        public void HidePanelUI() => panelUI.Hide();
        
        public void UpdateUI(Tower tower)
        {
            towerUI.SetTower(tower);
        }
    }
}