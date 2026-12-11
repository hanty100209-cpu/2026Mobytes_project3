using System;
using _00_Members._KTH._02_Scripts.Data;
using TMPro;
using UnityEngine;

public class GachaHistoryRow : MonoBehaviour
{
    [SerializeField] private TMP_Text drawCount;
    [SerializeField] private TMP_Text timestamp;
    [SerializeField] private Transform rewards;

    public void Bind(long drawnAt, int[] unitIds, UnitDataListSO unitList, SetGachaStack_JCY rewardTemplate)
    {
        drawCount.SetText(L10n.Get("gacha_draw_count", "{0}회 뽑기", unitIds.Length));
        timestamp.SetText(DateTimeOffset.FromUnixTimeSeconds(drawnAt).ToLocalTime().ToString("MM.dd HH:mm"));

        foreach (int id in unitIds)
        {
            var unit = unitList.unitList.Find(data => data != null && data.ID == id);
            var reward = Instantiate(rewardTemplate, rewards);
            reward.SetCompact(unit, id, unitList);
        }
    }
}
