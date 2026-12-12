using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _01.Scripts.TAE.UI;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.UI
{
    public class DamageUI : MonoSingleton<DamageUI>
    {
        public Transform holderLayer;
        public DamageTMP damagePrefab;

        
        public void ShowDamageTMP(Transform trm, int damage)
        {
            var damageFont = PoolManager.Instance.Pop(damagePrefab.Item.ItemName) as DamageTMP;
            damageFont.Initialize(holderLayer, trm.position, damage.ToString(), Color.yellow);
        }
    }
}