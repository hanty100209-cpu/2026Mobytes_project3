using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Localization.Components;
using UnityEngine.UI;

// 메뉴 한 번으로: UI 테이블에 go_to_title 키 추가 + 열린 신의 "타이틀로 가기" 버튼에 이동 기능·다국어 연결
public static class GoToTitleSetup_JCY
{
    private const string TableName = "UI";
    private const string Key = "go_to_title";

    private static readonly Dictionary<string, string> Texts = new Dictionary<string, string>
    {
        { "ko", "타이틀로 가기" },
        { "en", "Back to Title" },
        { "ja", "タイトルへ戻る" },
        { "zh", "返回标题" },
        { "es", "Volver al título" },
        { "fr", "Retour au titre" },
        { "ru", "На титульный экран" },
    };

    [MenuItem("Tools/JCY/타이틀로 가기 버튼 설정")]
    private static void Setup()
    {
        var collection = LocalizationEditorSettings.GetStringTableCollection(TableName);
        if (collection == null) { Debug.LogError("UI 테이블을 찾지 못했습니다."); return; }

        // 1) 키와 번역 추가
        if (!collection.SharedData.Contains(Key)) collection.SharedData.AddKey(Key);
        foreach (var table in collection.StringTables)
        {
            if (Texts.TryGetValue(table.LocaleIdentifier.Code, out string text))
            {
                table.AddEntry(Key, text);
                EditorUtility.SetDirty(table);
            }
        }
        EditorUtility.SetDirty(collection.SharedData);
        AssetDatabase.SaveAssets();

        // 2) 열린 신에서 "타이틀로 가기" 글자가 있는 버튼 찾아서 연결
        int count = 0;
        foreach (var tmp in Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            if (tmp.text.Trim() != "타이틀로 가기") continue;
            var button = tmp.GetComponentInParent<Button>(true);
            if (button == null) continue;

            if (button.GetComponent<GoToTitleButton_JCY>() == null)
                Undo.AddComponent<GoToTitleButton_JCY>(button.gameObject);

            var lse = tmp.GetComponent<LocalizeStringEvent>();
            if (lse == null) lse = Undo.AddComponent<LocalizeStringEvent>(tmp.gameObject);
            if (lse.OnUpdateString.GetPersistentEventCount() == 0)
            {
                var setter = typeof(TMP_Text).GetProperty("text").GetSetMethod();
                var action = (UnityEngine.Events.UnityAction<string>)System.Delegate.CreateDelegate(
                    typeof(UnityEngine.Events.UnityAction<string>), tmp, setter);
                UnityEventTools.AddPersistentListener(lse.OnUpdateString, action);
                lse.OnUpdateString.SetPersistentListenerState(
                    lse.OnUpdateString.GetPersistentEventCount() - 1, UnityEngine.Events.UnityEventCallState.EditorAndRuntime);
            }
            lse.StringReference.SetReference(collection.SharedData.TableCollectionNameGuid,
                collection.SharedData.GetId(Key));

            EditorUtility.SetDirty(lse);
            EditorUtility.SetDirty(button.gameObject);
            EditorSceneManager.MarkSceneDirty(tmp.gameObject.scene);
            count++;
        }

        Debug.Log($"[타이틀로 가기] 키 추가 완료, 버튼 {count}개 연결. 신을 저장(Ctrl+S)하세요.");
    }
}
