using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Shop;
using UnityEngine;

namespace _KTH._02_Scripts
{
    public class DatabaseManager : MonoSingleton<DatabaseManager>
    {
        [field: SerializeField] public UnitDataListSO UnitList { get; private set; }
        [field: SerializeField] public ShopItemListSO ShopItemList { get; private set; }
    }
}