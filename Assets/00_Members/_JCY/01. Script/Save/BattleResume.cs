using System.Collections.Generic;
using System.Linq;
using _00_Members._JJB.Script.Wave;
using _KTH._02_Scripts;
using _KTH._02_Scripts.Loading;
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

        // 이어하기 저장을 지원하는 스테이지인지 (무한 웨이브 스테이지는 제외)
        public static bool Supports(StageData stage)
        {
            if (stage == null) return false;
            return stage.waveList == null || !stage.waveList.Any(wave => wave is JJBInfiniteWave);
        }

        public static BattleResumeData Get(int stageNum)
        {
            var current = Data.Get<BattleResumeData>(Key + "_" + stageNum);
            if (current != null) return current;
            var record = Data.Get<BattleResumeData>(Key);
            return record != null && record.stageNum == stageNum ? record : null;
        }

        public static void Write(BattleResumeData record)
        {
            if (Data.Get<BattleResumeData>(Key)?.stageNum == record.stageNum) Data.Remove(Key);
            Data.Set(Key + "_" + record.stageNum, record);
            SaveManager.Instance.Save();
        }

        public static void Clear(int stageNum)
        {
            if (Data.Get<BattleResumeData>(Key)?.stageNum == stageNum) Data.Remove(Key);
            Data.Remove(Key + "_" + stageNum);
            SaveManager.Instance.Save();
        }

        // 새로하기: 기록에 남은 "쓴 개수"만 보유 아이템에서 빼고 기록 삭제
        public static void Discard(ShopItemListSO owned, int stageNum)
        {
            var record = Get(stageNum);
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

            Clear(stageNum);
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
