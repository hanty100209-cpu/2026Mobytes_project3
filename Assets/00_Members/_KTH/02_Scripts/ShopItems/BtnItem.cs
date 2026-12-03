using System;
using UnityEngine;
using UnityEngine.UI;

namespace _KTH._02_Scripts.ShopItems
{
    public abstract class BtnItem : BattleItem
    {
        public Button btn;

        private void Awake()
        {
            btn.onClick.AddListener(Apply);
        }
    }
}