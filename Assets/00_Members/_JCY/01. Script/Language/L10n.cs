using System;
using UnityEngine;
using UnityEngine.Localization.Settings;

/// <summary>
/// 코드에서 만드는 글을 String Table("UI")에서 현재 언어로 가져오는 도우미.
///
/// 사용 예)
///   text.SetText(L10n.Get("owned_count", "보유 {0}개", count));
///
/// - key      : 구글 시트 / UI 테이블의 키
/// - fallback : 테이블에 키가 없거나 번역이 비어 있을 때 쓸 한국어 원문 (기존 코드에 있던 문장)
/// - args     : 문장의 {0}, {1} … 자리에 들어갈 값
///
/// 언어가 바뀌어도 이미 화면에 그려진 글은 자동으로 바뀌지 않으므로,
/// 계속 떠 있는 UI는 LocalizationSettings.SelectedLocaleChanged 를 받아 다시 그려야 한다.
/// </summary>


//Ai 써서 만든 도구, 다국어 하나하나 지정해주고 하는건 노가다 영역이라 생각해서 코드에서 처리해야 하는 다국어는 AI로 처리.
public static class L10n
{
    public const string TableName = "UI";

    public static string Get(string key, string fallback, params object[] args)
    {
        bool hasArgs = args != null && args.Length > 0;

        try
        {
            var entry = LocalizationSettings.StringDatabase.GetTableEntry(TableName, key).Entry;
            if (entry != null && !string.IsNullOrEmpty(entry.Value))
            {
                string text = hasArgs ? entry.GetLocalizedString(args) : entry.GetLocalizedString();
                // 시트에는 줄바꿈을 "\n" 두 글자로 적어 두었으므로 실제 줄바꿈으로 바꿔 준다
                return text.Replace("\\n", "\n");
            }
        }
        catch (Exception e)
        {
            // 번역 때문에 게임이 멈추지 않도록, 문제가 생기면 한국어 원문을 사용
            Debug.LogWarning($"[L10n] '{key}' 번역을 가져오지 못해 기본 문장을 사용합니다: {e.Message}");
        }

        return hasArgs ? string.Format(fallback, args) : fallback;
    }
}
