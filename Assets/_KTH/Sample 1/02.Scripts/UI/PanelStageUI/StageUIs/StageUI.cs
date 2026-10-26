using TMPro;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.UI.PanelStageUI.StageUIs
{
    public abstract class StageUI : MonoBehaviour
    {
        [SerializeField] protected TextMeshProUGUI countText;
        private bool started;
        private bool bound;

        private void Start()
        {
            started = true;
            Connect();
        }

        private void OnEnable()
        {
            if (started) Connect();
        }

        private void Connect()
        {
            if (bound) return;
            var game = GameManager.Instance;
            if (game == null || !Bind(game)) return;
            bound = true;
            RefreshView();
        }

        private void OnDisable()
        {
            if (!bound) return;
            Unbind();
            bound = false;
        }

        protected abstract bool Bind(GameManager game);
        protected abstract void Unbind();
        protected abstract void RefreshView();

        protected void ShowAmount(int amount)
        {
            if (countText != null) countText.text = amount.ToString();
        }

        protected void ShowAmount(int current, int max)
        {
            if (countText != null) countText.text = $"{current}/{max}";
        }
    }
}

