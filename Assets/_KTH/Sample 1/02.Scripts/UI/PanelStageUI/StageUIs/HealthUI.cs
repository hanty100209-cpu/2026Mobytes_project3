namespace _KTH.Sample_1._02.Scripts.UI.PanelStageUI.StageUIs
{
    public class HealthUI : StageUI
    {
        private PlayerHealthSystem health;

        protected override bool Bind(GameManager game)
        {
            health = game.health;
            if (health == null) return false;
            health.OnHPChanged += UpdateUI;
            return true;
        }

        protected override void Unbind()
        {
            if (health != null) health.OnHPChanged -= UpdateUI;
        }

        protected override void RefreshView()
        {
            if (health != null) UpdateUI(health.Health, health.MaxHealth);
        }

        public void UpdateUI(int currentHealth, int maxHealth)
        {
            ShowAmount(currentHealth, maxHealth);
        }
    }
}

