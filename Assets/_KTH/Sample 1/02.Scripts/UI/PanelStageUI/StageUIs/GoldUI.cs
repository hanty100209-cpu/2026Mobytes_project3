using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.UI.PanelStageUI.StageUIs
{
    public class GoldUI : StageUI
    {
        [SerializeField] private ResourceTypeSO goldType;
        private ResourceManager resources;
        public ResourceManager resourceMng => resources;

        protected override bool Bind(GameManager game)
        {
            resources = game.resource;
            if (resources == null) return false;
            resources.OnResourceAmountChanged += RefreshView;
            return true;
        }

        protected override void Unbind()
        {
            if (resources != null) resources.OnResourceAmountChanged -= RefreshView;
        }

        protected override void RefreshView()
        {
            if (resources != null && goldType != null)
                ShowAmount(resources.GetResourceAmount(goldType));
        }
    }
}

