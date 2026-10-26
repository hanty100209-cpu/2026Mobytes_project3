using _KTH.Sample_1._02.Scripts.Game;

namespace _KTH.Sample_1._02.Scripts.UI.PanelStageUI.StageUIs
{
    public class EnemyUI : StageUI
    {
        private WaveManager wave;

        protected override bool Bind(GameManager game)
        {
            wave = game.wave;
            if (wave == null) return false;
            wave.OnRemainingCountChanged += Refresh;
            return true;
        }

        protected override void Unbind()
        {
            if (wave != null) wave.OnRemainingCountChanged -= Refresh;
        }

        protected override void RefreshView()
        {
            if (wave != null) Refresh(wave.RemainingCount);
        }

        private void Refresh(int count) => ShowAmount(count);
    }
}


