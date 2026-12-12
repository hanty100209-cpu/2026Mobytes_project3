using System.Collections.Generic;
using System.Linq;
using _KTH._02_Scripts;
using _KTH._02_Scripts.Data;
using _KTH._02_Scripts.Shop;
using UnityEngine;

namespace _00_Members._JCY.Save
{
    // 이어하기 기록 읽기/쓰기/삭제와 전투 아이템 개수 계산
    public static class BattleResume
    {
        private const string Key = "BattleResume";
        private static SaveData Data => SaveManager.Instance.CurrentData;

        public static BattleResumeData Get(int stageNum)
        {
            var record = Data.Get<BattleResumeData>(Key);
            return record != null && record.stageNum == stageNum ? record : null;
        }

        public static void Write(BattleResumeData record)
        {
            Data.Set(Key, record);
            SaveManager.Instance.Save();
        }

        public static void Clear()
        {
            if (!Data.Has(Key)) return;
            Data.Remove(Key);
            SaveManager.Instance.Save();
        }

        // 새로하기: 기록에 남은 "쓴 개수"만 보유 아이템에서 빼고 기록 삭제
        public static void Discard(ShopItemListSO owned)
        {
            var record = Data.Get<BattleResumeData>(Key);
            if (record == null) return;

            if (owned != null && record.usedItems != null)
            {
                foreach (var entry in record.usedItems)
                {
                    var item = owned.FindByName(entry.Key);
                    if (item != null)
                        owned.SetCount(item, owned.GetCount(item) - entry.Value);
                }
            }

            Clear();
        }

        // 전투용 복사본: 보유 개수 - 이미 쓴 개수
        public static ShopItemListSO CreateBattleInventory(ShopItemListSO owned, Dictionary<string, int> used)
        {
            var battle = ScriptableObject.CreateInstance<ShopItemListSO>();
            if (owned == null) return battle;

            foreach (var item in owned.itemList.Distinct())
            {
                if (item == null) continue;
                int spent = used != null && used.TryGetValue(item.name, out int u) ? u : 0;
                battle.SetCount(item, owned.GetCount(item) - spent);
            }

            return battle;
        }

        public static Dictionary<string, int> GetUsed(ShopItemListSO owned, ShopItemListSO battle)
        {
            var used = new Dictionary<string, int>();
            if (owned == null || battle == null) return used;

            foreach (var item in owned.itemList.Distinct())
            {
                if (item == null) continue;
                int diff = owned.GetCount(item) - battle.GetCount(item);
                if (diff > 0)
                    used[item.name] = diff;
            }

            return used;
        }

        // 승리·패배: 전투에서 남은 개수를 실제 보유 개수로 확정
        public static void ApplyResult(ShopItemListSO owned, ShopItemListSO battle)
        {
            if (owned == null || battle == null) return;

            foreach (var item in owned.itemList.Distinct().ToList())
            {
                if (item != null)
                    owned.SetCount(item, battle.GetCount(item));
            }
        }
    }
}
