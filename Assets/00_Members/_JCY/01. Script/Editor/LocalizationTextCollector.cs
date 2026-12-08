using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEditor.Localization;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Localization;
using UnityEngine.Localization.Components;
using UnityEngine.Localization.Settings;
using UnityEngine.Localization.Tables;
using UnityEngine.UI;

/// <summary>
/// 씬과 Prefab에 들어 있는 한국어 텍스트를 찾아 String Table에 넣고,
/// 각 텍스트에 Localize String Event를 붙여 연결해 주는 에디터 도구.
/// 메뉴: Tools > Localization > 한국어 텍스트 수집기
/// </summary>
public class LocalizationTextCollector : EditorWindow
{
    enum SceneScope { BuildScenes, AllScenesInFolder, None }

    class Candidate
    {
        public string AssetPath;
        public bool IsScene;
        public string IndexPath;   // 형제 순서로 만든 경로 (적용할 때 같은 오브젝트를 다시 찾는 용도)
        public string NamePath;    // 화면에 보여 줄 경로
        public string Text;
        public string Note;
        public bool Include;
    }

    const string SourceLocale = "ko";
    static readonly string[] DefaultLocales = { "ko", "en" };
    static readonly Regex HangulRegex = new Regex("[가-힣ㄱ-ㆎ]");
    static readonly Regex DigitRegex = new Regex("[0-9]");

    string tableName = "UI";
    string localizationFolder = "Assets/Localization";
    string searchFolder = "Assets";
    SceneScope sceneScope = SceneScope.BuildScenes;
    bool includePrefabs = true;

    readonly List<Candidate> candidates = new List<Candidate>();
    Vector2 scroll;
    bool scanned;

    int tab;

    [MenuItem("Tools/Localization/한국어 텍스트 수집기")]
    static void Open() => GetWindow<LocalizationTextCollector>("한국어 텍스트 수집기");

    // ───────────────────────────── 화면 ─────────────────────────────

    void OnGUI()
    {
        tab = GUILayout.Toolbar(tab, new[] { "텍스트 수집", "연결 해제" }, GUILayout.Height(24));
        EditorGUILayout.Space();
        if (tab == 0) DrawCollectTab();
        else DrawUnlinkTab();
    }

    void DrawCollectTab()
    {
        EditorGUILayout.LabelField("1. 기본 설정", EditorStyles.boldLabel);
        DrawSetupState();

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("2. 찾을 범위", EditorStyles.boldLabel);
        tableName = EditorGUILayout.TextField("String Table 이름", tableName);
        localizationFolder = FolderField("설정·테이블 저장 폴더", localizationFolder);
        searchFolder = FolderField("찾을 폴더", searchFolder);
        sceneScope = (SceneScope)EditorGUILayout.Popup("씬", (int)sceneScope,
            new[] { "빌드 설정에 들어 있는 씬만", "찾을 폴더 안의 모든 씬", "씬은 건너뛰기" });
        includePrefabs = EditorGUILayout.Toggle("Prefab 포함", includePrefabs);

        if (GUILayout.Button("한국어 텍스트 찾기", GUILayout.Height(28)))
            Scan();

        if (!scanned) return;

        EditorGUILayout.Space();
        EditorGUILayout.LabelField($"3. 결과 ({candidates.Count(c => c.Include)} / {candidates.Count}개 선택)", EditorStyles.boldLabel);
        if (candidates.Count == 0)
        {
            EditorGUILayout.HelpBox("새로 연결할 한국어 텍스트가 없습니다.", MessageType.Info);
            return;
        }

        EditorGUILayout.HelpBox(
            "스크립트가 참조하거나 숫자가 들어간 텍스트는 코드에서 내용을 바꾸는 글일 수 있어서 처음엔 선택 해제되어 있습니다.\n" +
            "코드에서 바꾸는 글에 연결하면 언어가 바뀔 때 원래 글로 덮어써지니, 고정된 글만 체크하세요.",
            MessageType.Info);

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("전체 선택")) candidates.ForEach(c => c.Include = true);
            if (GUILayout.Button("전체 해제")) candidates.ForEach(c => c.Include = false);
            if (GUILayout.Button("안전한 것만 선택")) candidates.ForEach(c => c.Include = string.IsNullOrEmpty(c.Note));
        }

        scroll = EditorGUILayout.BeginScrollView(scroll);
        string currentAsset = null;
        foreach (var c in candidates)
        {
            if (c.AssetPath != currentAsset)
            {
                currentAsset = c.AssetPath;
                EditorGUILayout.Space(4);
                EditorGUILayout.LabelField(currentAsset, EditorStyles.miniBoldLabel);
            }

            using (new EditorGUILayout.HorizontalScope())
            {
                c.Include = EditorGUILayout.Toggle(c.Include, GUILayout.Width(18));
                EditorGUILayout.LabelField(OneLine(c.Text), GUILayout.Width(220));
                EditorGUILayout.LabelField(c.NamePath, EditorStyles.miniLabel, GUILayout.MinWidth(120));
                if (!string.IsNullOrEmpty(c.Note))
                    EditorGUILayout.LabelField(c.Note, EditorStyles.miniLabel, GUILayout.Width(150));
            }
        }
        EditorGUILayout.EndScrollView();

        using (new EditorGUI.DisabledScope(!IsSetupReady() || !candidates.Any(c => c.Include)))
        {
            if (GUILayout.Button("선택한 텍스트를 테이블에 넣고 연결하기", GUILayout.Height(32)))
                Apply();
        }
    }

    void DrawSetupState()
    {
        bool hasSettings = LocalizationEditorSettings.ActiveLocalizationSettings != null;
        var missing = DefaultLocales.Where(code => FindLocale(code) == null).ToList();

        if (hasSettings && missing.Count == 0)
        {
            EditorGUILayout.HelpBox("Localization Settings와 한국어·영어 Locale이 준비되어 있습니다.", MessageType.None);
            return;
        }

        string message = !hasSettings
            ? "Localization Settings가 아직 없습니다."
            : $"Locale이 없습니다: {string.Join(", ", missing)}";
        EditorGUILayout.HelpBox(message + "\n아래 버튼을 누르면 설정 폴더에 자동으로 만듭니다.", MessageType.Warning);

        if (GUILayout.Button("기본 설정 만들기 (한국어·영어)"))
            CreateSetup();
    }

    string FolderField(string label, string value)
    {
        using (new EditorGUILayout.HorizontalScope())
        {
            value = EditorGUILayout.TextField(label, value);
            if (GUILayout.Button("...", GUILayout.Width(28)))
            {
                string picked = EditorUtility.OpenFolderPanel(label, value, "");
                string dataPath = Application.dataPath.Replace('\\', '/');
                picked = picked.Replace('\\', '/');
                if (picked.StartsWith(dataPath))
                    value = "Assets" + picked.Substring(dataPath.Length);
                else if (!string.IsNullOrEmpty(picked))
                    EditorUtility.DisplayDialog("폴더 선택", "Assets 폴더 안에서 골라 주세요.", "확인");
                GUI.FocusControl(null);
            }
        }
        return value.TrimEnd('/');
    }

    static string OneLine(string s) => s.Replace("\r", "").Replace("\n", " ⏎ ");

    // ───────────────────────────── 기본 설정 ─────────────────────────────

    static Locale FindLocale(string code) => LocalizationEditorSettings.GetLocale(new LocaleIdentifier(code));

    static bool IsSetupReady() =>
        LocalizationEditorSettings.ActiveLocalizationSettings != null && FindLocale(SourceLocale) != null;

    void CreateSetup()
    {
        EnsureFolder(localizationFolder);

        if (LocalizationEditorSettings.ActiveLocalizationSettings == null)
        {
            var settings = CreateInstance<LocalizationSettings>();
            settings.name = "Localization Settings";

            // 시작 언어 결정 순서: 명령줄 → 플레이어가 마지막으로 고른 언어(PlayerPrefs) → 기기 언어 → 기본값(영어)
            var selectors = settings.GetStartupLocaleSelectors();
            if (!selectors.OfType<PlayerPrefLocaleSelector>().Any())
                selectors.Insert(Math.Min(1, selectors.Count), new PlayerPrefLocaleSelector());

            AssetDatabase.CreateAsset(settings, $"{localizationFolder}/Localization Settings.asset");
            LocalizationEditorSettings.ActiveLocalizationSettings = settings;
        }

        string localeFolder = localizationFolder + "/Locales";
        EnsureFolder(localeFolder);
        foreach (var code in DefaultLocales)
        {
            if (FindLocale(code) != null) continue;
            var locale = Locale.CreateLocale(code);
            AssetDatabase.CreateAsset(locale, $"{localeFolder}/{locale.name}.asset");
            LocalizationEditorSettings.AddLocale(locale);
        }

        AssetDatabase.SaveAssets();
        Debug.Log($"[LocalizationTextCollector] 기본 설정을 만들었습니다: {localizationFolder}");
    }

    static void EnsureFolder(string path)
    {
        if (AssetDatabase.IsValidFolder(path)) return;
        int slash = path.LastIndexOf('/');
        string parent = path.Substring(0, slash);
        EnsureFolder(parent);
        AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
    }

    StringTableCollection GetOrCreateCollection()
    {
        var collection = LocalizationEditorSettings.GetStringTableCollection(tableName);
        if (collection == null)
        {
            string tableFolder = localizationFolder + "/Tables";
            EnsureFolder(tableFolder);
            collection = LocalizationEditorSettings.CreateStringTableCollection(tableName, tableFolder);
        }

        var koId = new LocaleIdentifier(SourceLocale);
        if (collection.GetTable(koId) == null)
            collection.AddNewTable(koId);

        return collection;
    }

    // ───────────────────────────── 찾기 ─────────────────────────────

    void Scan()
    {
        candidates.Clear();
        scanned = true;

        var prefabPaths = includePrefabs ? FindPrefabPaths() : new List<string>();
        var prefabSet = new HashSet<string>(prefabPaths);
        var scenePaths = FindScenePaths();

        try
        {
            for (int i = 0; i < prefabPaths.Count; i++)
            {
                string path = prefabPaths[i];
                if (EditorUtility.DisplayCancelableProgressBar("한국어 텍스트 찾기 (Prefab)", path, (float)i / prefabPaths.Count))
                    break;

                var root = AssetDatabase.LoadAssetAtPath<GameObject>(path);
                if (root == null) continue;
                Collect(new[] { root }, path, false, prefabSet);
            }

            if (scenePaths.Count > 0)
                ForEachScene(scenePaths, "한국어 텍스트 찾기 (씬)", (scene, path) =>
                {
                    Collect(scene.GetRootGameObjects(), path, true, prefabSet);
                    return false;
                });
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }

        Repaint();
    }

    List<string> FindPrefabPaths() =>
        AssetDatabase.FindAssets("t:Prefab", new[] { searchFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith(".prefab", StringComparison.OrdinalIgnoreCase))
            .Distinct()
            .OrderBy(p => p)
            .ToList();

    List<string> FindScenePaths()
    {
        switch (sceneScope)
        {
            case SceneScope.BuildScenes:
                return EditorBuildSettings.scenes
                    .Where(s => s.enabled && !string.IsNullOrEmpty(s.path))
                    .Select(s => s.path)
                    .ToList();
            case SceneScope.AllScenesInFolder:
                return AssetDatabase.FindAssets("t:Scene", new[] { searchFolder })
                    .Select(AssetDatabase.GUIDToAssetPath)
                    .Where(p => p.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
                    .OrderBy(p => p)
                    .ToList();
            default:
                return new List<string>();
        }
    }

    void Collect(IEnumerable<GameObject> roots, string assetPath, bool isScene, HashSet<string> prefabSet)
    {
        var rootList = roots.ToList();
        var controlled = FindControlledTexts(rootList);
        var referenced = FindScriptReferencedTexts(rootList);

        foreach (var root in rootList)
        foreach (var comp in GetTextComponents(root))
        {
            string text = GetText(comp);
            if (string.IsNullOrWhiteSpace(text) || !HangulRegex.IsMatch(text)) continue;
            if (controlled.Contains(comp)) continue;              // 입력창·드롭다운이 직접 바꾸는 글
            if (IsHandledBySourcePrefab(comp, prefabSet)) continue; // 원본 Prefab에서 처리됨
            if (IsAlreadyLinked(comp, text)) continue;            // 이미 연결됨

            var notes = new List<string>();
            if (referenced.Contains(comp)) notes.Add("스크립트가 참조함");
            if (DigitRegex.IsMatch(text)) notes.Add("숫자 포함");

            candidates.Add(new Candidate
            {
                AssetPath = assetPath,
                IsScene = isScene,
                IndexPath = IndexPathOf(comp.transform, isScene),
                NamePath = NamePathOf(comp.transform),
                Text = text,
                Note = string.Join(", ", notes),
                Include = notes.Count == 0,
            });
        }
    }

    static IEnumerable<Component> GetTextComponents(GameObject root) =>
        root.GetComponentsInChildren<TMP_Text>(true).Cast<Component>()
            .Concat(root.GetComponentsInChildren<Text>(true));

    // 에디터에서는 GetComponent가 못 찾아도 C# null이 아닌 "가짜 null"을 줄 수 있어서 ?? 대신 Unity 방식으로 비교
    static Component GetTextComponent(GameObject go)
    {
        var tmp = go.GetComponent<TMP_Text>();
        if (tmp != null) return tmp;
        var legacy = go.GetComponent<Text>();
        return legacy != null ? legacy : null;
    }

    static string GetText(Component c) =>
        c is TMP_Text tmp ? tmp.text : c is Text legacy ? legacy.text : null;

    /// 입력창의 입력 글자, 드롭다운의 선택 글자처럼 UI 컴포넌트가 직접 바꾸는 텍스트
    static HashSet<Component> FindControlledTexts(List<GameObject> roots)
    {
        var set = new HashSet<Component>();
        foreach (var root in roots)
        {
            foreach (var f in root.GetComponentsInChildren<TMP_InputField>(true)) set.Add(f.textComponent);
            foreach (var f in root.GetComponentsInChildren<InputField>(true)) set.Add(f.textComponent);
            foreach (var d in root.GetComponentsInChildren<TMP_Dropdown>(true)) { set.Add(d.captionText); set.Add(d.itemText); }
            foreach (var d in root.GetComponentsInChildren<Dropdown>(true)) { set.Add(d.captionText); set.Add(d.itemText); }
        }
        set.Remove(null);
        return set;
    }

    /// 프로젝트(Assets) 안의 스크립트가 필드로 들고 있는 텍스트 → 코드에서 내용을 바꿀 가능성이 높음
    static HashSet<Component> FindScriptReferencedTexts(List<GameObject> roots)
    {
        var set = new HashSet<Component>();
        foreach (var root in roots)
        foreach (var mb in root.GetComponentsInChildren<MonoBehaviour>(true))
        {
            if (mb == null) continue; // Missing Script
            var script = MonoScript.FromMonoBehaviour(mb);
            if (script == null || !AssetDatabase.GetAssetPath(script).StartsWith("Assets/")) continue;

            var so = new SerializedObject(mb);
            var it = so.GetIterator();
            while (it.Next(true))
            {
                if (it.propertyType != SerializedPropertyType.ObjectReference) continue;
                var value = it.objectReferenceValue;
                if (value is TMP_Text || value is Text) set.Add((Component)value);
                else if (value is GameObject go)
                {
                    var c = GetTextComponent(go);
                    if (c != null) set.Add(c);
                }
            }
        }
        return set;
    }

    /// Prefab 인스턴스인데 원본 Prefab과 글이 같으면, 원본 Prefab 쪽에서 처리하므로 건너뜀
    static bool IsHandledBySourcePrefab(Component comp, HashSet<string> prefabSet)
    {
        if (!PrefabUtility.IsPartOfPrefabInstance(comp)) return false;
        var source = PrefabUtility.GetCorrespondingObjectFromSource(comp);
        if (source == null) return false;
        return prefabSet.Contains(AssetDatabase.GetAssetPath(source)) && GetText(source) == GetText(comp);
    }

    static bool IsAlreadyLinked(Component comp, string text)
    {
        var lse = comp.GetComponent<LocalizeStringEvent>();
        return lse != null && GetSourceValue(lse) == text;
    }

    /// Localize String Event가 가리키는 항목의 한국어 값
    static string GetSourceValue(LocalizeStringEvent lse)
    {
        var reference = lse.StringReference;
        if (reference == null || reference.IsEmpty) return null;

        var collection = LocalizationEditorSettings.GetStringTableCollection(reference.TableReference);
        var table = collection?.GetTable(new LocaleIdentifier(SourceLocale)) as StringTable;
        return table?.GetEntryFromReference(reference.TableEntryReference)?.Value;
    }

    // ───────────────────────────── 적용 ─────────────────────────────

    StringTableCollection applyCollection;
    StringTable applyTable;
    Dictionary<string, string> textToKey;
    int linkedCount, newKeyCount, skippedCount;

    void Apply()
    {
        var selected = candidates.Where(c => c.Include).ToList();
        if (!EditorUtility.DisplayDialog("한국어 텍스트 연결",
                $"{selected.Count}개 텍스트를 '{tableName}' 테이블에 넣고 Localize String Event를 연결합니다.\n" +
                "Prefab과 씬 파일이 수정·저장됩니다. 되돌릴 수 있도록 먼저 커밋해 두는 것을 권장합니다.\n\n계속할까요?",
                "진행", "취소"))
            return;

        applyCollection = GetOrCreateCollection();
        applyTable = (StringTable)applyCollection.GetTable(new LocaleIdentifier(SourceLocale));
        textToKey = new Dictionary<string, string>();
        foreach (var entry in applyTable.Values)
            if (!string.IsNullOrEmpty(entry.Value) && !textToKey.ContainsKey(entry.Value))
                textToKey[entry.Value] = entry.Key;
        linkedCount = newKeyCount = skippedCount = 0;

        // 다른 Prefab 안에 들어간(중첩) Prefab이 먼저 처리되도록, 의존하는 Prefab 수가 적은 것부터
        var prefabGroups = selected.Where(c => !c.IsScene).GroupBy(c => c.AssetPath)
            .OrderBy(g => AssetDatabase.GetDependencies(g.Key, true).Count(p => p.EndsWith(".prefab")))
            .ToList();
        var sceneGroups = selected.Where(c => c.IsScene).GroupBy(c => c.AssetPath)
            .ToDictionary(g => g.Key, g => g.ToList());

        try
        {
            for (int i = 0; i < prefabGroups.Count; i++)
            {
                string path = prefabGroups[i].Key;
                EditorUtility.DisplayProgressBar("텍스트 연결 (Prefab)", path, (float)i / prefabGroups.Count);

                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if (ApplyGroup(new[] { root }, prefabGroups[i], false))
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            if (sceneGroups.Count > 0)
                ForEachScene(sceneGroups.Keys.ToList(), "텍스트 연결 (씬)", (scene, path) =>
                    ApplyGroup(scene.GetRootGameObjects(), sceneGroups[path], true));
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            EditorUtility.SetDirty(applyTable);
            EditorUtility.SetDirty(applyCollection.SharedData);
            AssetDatabase.SaveAssets();
        }

        EditorUtility.DisplayDialog("완료",
            $"연결한 텍스트: {linkedCount}개\n새로 만든 키: {newKeyCount}개\n건너뜀(찾은 뒤 내용이 바뀜): {skippedCount}개\n\n" +
            "Window > Asset Management > Localization Tables 에서 확인할 수 있습니다.",
            "확인");

        // 처리한 항목은 목록에서 빼고, 선택하지 않았던 것만 남겨 둠
        candidates.RemoveAll(c => c.Include);
        Repaint();
    }

    bool ApplyGroup(IEnumerable<GameObject> roots, IEnumerable<Candidate> group, bool isScene)
    {
        var rootList = roots.ToList();
        bool changed = false;
        foreach (var c in group)
        {
            var t = FindByIndexPath(rootList, c.IndexPath, isScene);
            var comp = t != null ? GetTextComponent(t.gameObject) : null;
            if (comp == null || GetText(comp) != c.Text)
            {
                skippedCount++;
                continue;
            }

            string assetName = System.IO.Path.GetFileNameWithoutExtension(c.AssetPath);
            if (Link(comp, assetName))
            {
                linkedCount++;
                changed = true;
            }
        }
        return changed;
    }

    bool Link(Component textComp, string assetName)
    {
        string text = GetText(textComp);
        var go = textComp.gameObject;
        var lse = go.GetComponent<LocalizeStringEvent>();
        if (lse != null && GetSourceValue(lse) == text) return false;

        string key = GetOrCreateKey(text, assetName, go.name);

        bool added = false;
        if (lse == null)
        {
            lse = go.AddComponent<LocalizeStringEvent>();
            added = true;
        }
        if (added || lse.OnUpdateString.GetPersistentEventCount() == 0)
            AddTextSetter(lse, textComp);

        lse.StringReference.SetReference(
            applyCollection.SharedData.TableCollectionNameGuid,
            applyCollection.SharedData.GetId(key));

        EditorUtility.SetDirty(lse);
        if (PrefabUtility.IsPartOfPrefabInstance(lse))
            PrefabUtility.RecordPrefabInstancePropertyModifications(lse);
        return true;
    }

    /// Localize String Event의 Update String 이벤트에 텍스트 컴포넌트의 text 설정을 연결
    static void AddTextSetter(LocalizeStringEvent lse, Component textComp)
    {
        var declaringType = textComp is TMP_Text ? typeof(TMP_Text) : typeof(Text);
        var setter = declaringType.GetProperty("text").GetSetMethod();
        var action = (UnityAction<string>)Delegate.CreateDelegate(typeof(UnityAction<string>), textComp, setter);

        UnityEventTools.AddPersistentListener(lse.OnUpdateString, action);
        lse.OnUpdateString.SetPersistentListenerState(
            lse.OnUpdateString.GetPersistentEventCount() - 1, UnityEventCallState.EditorAndRuntime);
    }

    /// 같은 한국어가 이미 테이블에 있으면 그 키를 다시 쓰고, 없으면 "에셋이름_오브젝트이름" 키를 새로 만듦
    string GetOrCreateKey(string text, string assetName, string objectName)
    {
        if (textToKey.TryGetValue(text, out var existing)) return existing;

        string baseKey = MakeKeyName($"{assetName}_{objectName}");
        string key = baseKey;
        for (int n = 2; applyCollection.SharedData.Contains(key); n++)
            key = $"{baseKey}_{n}";

        applyTable.AddEntry(key, text);
        textToKey[text] = key;
        newKeyCount++;
        return key;
    }

    static string MakeKeyName(string raw)
    {
        string key = Regex.Replace(raw, "[^A-Za-z0-9_]+", "_");
        key = Regex.Replace(key, "_+", "_").Trim('_');
        return string.IsNullOrEmpty(key) ? "text" : key;
    }

    // ───────────────────────────── 연결 해제 ─────────────────────────────

    class UnlinkEntry
    {
        public long Id;
        public string Key;
        public string Value;
        public string Note;
        public bool Include;
    }

    // 코드가 실행 중에 내용을 바꾸는 것으로 확인됐거나 거의 확실한 키 (2026-12 검사 결과). 불러올 때 미리 체크됨
    static readonly HashSet<string> SuggestedUnlinkKeys = new HashSet<string>
    {
        // 코드에서 직접 바꾸는 것 확인
        "ItemTemplate_Owned_Count", "MapSkillTemplate_Owned_Count",
        "JJBScene_AbsorptionStage", "Unit_Absorption_Stage",
        "Main_1_Stage_text", "GachaHistoryRow_DrawCount",
        "Image_Text_TMP", "Image_1_Text_TMP_1",
        // 캐릭터·스킬 데이터 자리
        "CharacterInfoPopup_Name", "CharacterInfoPopup_Required_Character_Name",
        "CharacterInformUI_Name", "CharacterInformUI_Description", "CharacterInformUI_SkillName",
        "EnhancementResultPopup_Character_Name", "EnhancementResultPopup_Before_After",
        "EnhancementRowTemplate_Effect", "EffectRowTemplate_EffectLabel",
        "JJBScene_UnitName", "JJBScene_EffectLabel", "JJBScene_EffectLabel_2", "JJBScene_EffectLabel_3",
        "Image_Text_TMP_1",
        // 아이템·상점·맵 스킬 데이터 자리
        "ItemTemplate_Item_Name", "ItemTemplate_Rarity_Text",
        "ShopTemplate_Item_Name", "ShopTemplate_Effect_Text", "ShopTemplate_Stage_Text",
        "MapSkillTemplate_HTYRemake_Skill_Name", "MapSkillTemplate_HTYRemake_Effect_Text",
        "MapSkillTemplate_Cooldown_Text", "JJBScene_Skill_Name", "JJBScene_Effect_Text",
        // 퀘스트·메시지
        "ListTemplate_QuestName", "Main_1_Nickname", "Main_1_Message", "Main_1_Question",
        "JCY_Title_Text_TMP_1",
    };

    // 직접 보고 판단해야 하는 키 (체크하지 않고 표시만 함)
    static readonly HashSet<string> ReviewUnlinkKeys = new HashSet<string>
    {
        "Popup_Text_TMP", "Main_1_NoticeMessage", "Main_1_NoticeMessage_2",
        "EnhancementResultPopup_Stat_Name", "EnhancementResultPopup_Stat_Name_2", "EnhancementResultPopup_Stat_Name_3",
        "ItemTemplate_NameText", "CharacterInformUI_Text_TMP",
    };

    readonly List<UnlinkEntry> unlinkEntries = new List<UnlinkEntry>();
    string unlinkFilter = "";
    Vector2 unlinkScroll;
    int removedCount, revertedCount;

    void DrawUnlinkTab()
    {
        EditorGUILayout.HelpBox(
            "코드가 내용을 바꾸는 텍스트처럼 연결하면 안 되는 키를 골라서,\n" +
            "모든 씬·Prefab에서 Localize String Event를 제거하고 테이블에서도 키를 지웁니다.\n" +
            "텍스트에 적힌 글 내용은 바뀌지 않습니다.",
            MessageType.Info);

        tableName = EditorGUILayout.TextField("String Table 이름", tableName);
        searchFolder = FolderField("찾을 폴더", searchFolder);

        if (GUILayout.Button("테이블에서 키 불러오기", GUILayout.Height(28)))
            LoadUnlinkEntries();

        if (unlinkEntries.Count == 0) return;

        EditorGUILayout.Space();
        unlinkFilter = EditorGUILayout.TextField("검색 (키 또는 한국어)", unlinkFilter);
        var visible = unlinkEntries.Where(e =>
            string.IsNullOrEmpty(unlinkFilter) ||
            e.Key.IndexOf(unlinkFilter, StringComparison.OrdinalIgnoreCase) >= 0 ||
            e.Value.Contains(unlinkFilter)).ToList();

        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("보이는 것 전체 선택")) visible.ForEach(e => e.Include = true);
            if (GUILayout.Button("보이는 것 전체 해제")) visible.ForEach(e => e.Include = false);
            if (GUILayout.Button("추천 항목만 선택")) unlinkEntries.ForEach(e => e.Include = SuggestedUnlinkKeys.Contains(e.Key));
        }

        EditorGUILayout.LabelField($"선택 {unlinkEntries.Count(e => e.Include)}개 / 전체 {unlinkEntries.Count}개", EditorStyles.miniBoldLabel);

        unlinkScroll = EditorGUILayout.BeginScrollView(unlinkScroll);
        foreach (var e in visible)
        {
            using (new EditorGUILayout.HorizontalScope())
            {
                e.Include = EditorGUILayout.Toggle(e.Include, GUILayout.Width(18));
                EditorGUILayout.LabelField(e.Key, GUILayout.Width(300));
                EditorGUILayout.LabelField(OneLine(e.Value), GUILayout.MinWidth(120));
                if (!string.IsNullOrEmpty(e.Note))
                    EditorGUILayout.LabelField(e.Note, EditorStyles.miniLabel, GUILayout.Width(70));
            }
        }
        EditorGUILayout.EndScrollView();

        using (new EditorGUI.DisabledScope(!unlinkEntries.Any(e => e.Include)))
        {
            if (GUILayout.Button($"선택한 키 연결 해제 ({unlinkEntries.Count(e => e.Include)}개)", GUILayout.Height(32)))
                ApplyUnlink();
        }
    }

    void LoadUnlinkEntries()
    {
        unlinkEntries.Clear();
        var collection = LocalizationEditorSettings.GetStringTableCollection(tableName);
        if (collection == null)
        {
            ShowNotification(new GUIContent($"'{tableName}' 테이블이 없습니다."));
            return;
        }

        var ko = collection.GetTable(new LocaleIdentifier(SourceLocale)) as StringTable;
        foreach (var shared in collection.SharedData.Entries)
        {
            string value = "";
            if (ko != null && ko.TryGetValue(shared.Id, out var entry) && entry != null)
                value = entry.Value ?? "";

            bool suggested = SuggestedUnlinkKeys.Contains(shared.Key);
            unlinkEntries.Add(new UnlinkEntry
            {
                Id = shared.Id,
                Key = shared.Key,
                Value = value,
                Include = suggested,
                Note = suggested ? "추천" : ReviewUnlinkKeys.Contains(shared.Key) ? "확인 필요" : "",
            });
        }
        unlinkEntries.Sort((a, b) => string.CompareOrdinal(a.Key, b.Key));
    }

    void ApplyUnlink()
    {
        var selected = unlinkEntries.Where(e => e.Include).ToList();
        if (!EditorUtility.DisplayDialog("연결 해제",
                $"{selected.Count}개 키의 Localize String Event를 '{searchFolder}' 안의 모든 씬·Prefab에서 제거하고,\n" +
                $"'{tableName}' 테이블에서 키를 지웁니다. 씬·Prefab 파일이 수정·저장됩니다.\n\n계속할까요?",
                "진행", "취소"))
            return;

        var collection = LocalizationEditorSettings.GetStringTableCollection(tableName);
        if (collection == null) return;

        var ids = new HashSet<long>(selected.Select(e => e.Id));
        var idTexts = selected.Select(e => e.Id.ToString()).ToArray();
        bool Mentions(string path)
        {
            string text = System.IO.File.ReadAllText(path);
            return idTexts.Any(id => text.Contains(id));
        }

        removedCount = revertedCount = 0;

        // 원본(중첩·베이스) Prefab부터 처리해야 이를 물려받은 Prefab·씬에서 중복 작업이 없음
        var prefabPaths = FindPrefabPaths().Where(Mentions)
            .OrderBy(p => AssetDatabase.GetDependencies(p, true).Count(d => d.EndsWith(".prefab")))
            .ToList();
        var scenePaths = AssetDatabase.FindAssets("t:Scene", new[] { searchFolder })
            .Select(AssetDatabase.GUIDToAssetPath)
            .Where(p => p.EndsWith(".unity", StringComparison.OrdinalIgnoreCase))
            .Where(Mentions)
            .ToList();

        try
        {
            for (int i = 0; i < prefabPaths.Count; i++)
            {
                string path = prefabPaths[i];
                EditorUtility.DisplayProgressBar("연결 해제 (Prefab)", path, (float)i / prefabPaths.Count);

                var root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    if (UnlinkIn(new[] { root }, collection, ids))
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            if (scenePaths.Count > 0)
                ForEachScene(scenePaths, "연결 해제 (씬)", (scene, path) =>
                    UnlinkIn(scene.GetRootGameObjects(), collection, ids));

            // 모든 파일에서 연결을 뗀 다음에 테이블에서 키 삭제
            foreach (var id in ids)
                collection.RemoveEntry(id);
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            foreach (var table in collection.StringTables)
                EditorUtility.SetDirty(table);
            EditorUtility.SetDirty(collection.SharedData);
            AssetDatabase.SaveAssets();
        }

        EditorUtility.DisplayDialog("완료",
            $"제거한 Localize String Event: {removedCount}개\n" +
            $"씬·Prefab 인스턴스에서 되돌린 키 변경: {revertedCount}개\n" +
            $"테이블에서 지운 키: {ids.Count}개",
            "확인");

        LoadUnlinkEntries();
    }

    bool UnlinkIn(IEnumerable<GameObject> roots, StringTableCollection collection, HashSet<long> ids)
    {
        bool changed = false;
        foreach (var root in roots.ToList())
        foreach (var lse in root.GetComponentsInChildren<LocalizeStringEvent>(true).ToList())
        {
            if (!PointsTo(lse, collection, ids)) continue;

            if (!PrefabUtility.IsPartOfPrefabInstance(lse) || PrefabUtility.IsAddedComponentOverride(lse))
            {
                // 이 파일에서 붙인 컴포넌트 → 제거
                DestroyImmediate(lse);
                removedCount++;
            }
            else
            {
                // 원본 Prefab에서 물려받은 컴포넌트 → 이 인스턴스에서 바꾼 키만 원래대로 되돌림
                // (원본 쪽 컴포넌트는 그 Prefab을 처리할 때 제거됨)
                PrefabUtility.RevertObjectOverride(lse, InteractionMode.AutomatedAction);
                revertedCount++;
            }
            changed = true;
        }
        return changed;
    }

    static bool PointsTo(LocalizeStringEvent lse, StringTableCollection collection, HashSet<long> ids)
    {
        var reference = lse.StringReference;
        if (reference == null || reference.IsEmpty) return false;
        if (LocalizationEditorSettings.GetStringTableCollection(reference.TableReference) != collection) return false;
        var entry = collection.SharedData.GetEntryFromReference(reference.TableEntryReference);
        return entry != null && ids.Contains(entry.Id);
    }

    // ───────────────────────────── 경로·씬 도우미 ─────────────────────────────

    /// 형제 순서 경로. 씬이면 맨 앞에 루트 순서가 들어가고, Prefab이면 루트 아래부터 시작
    static string IndexPathOf(Transform t, bool isScene)
    {
        var parts = new List<string>();
        while (t.parent != null)
        {
            parts.Add(t.GetSiblingIndex().ToString());
            t = t.parent;
        }
        if (isScene) parts.Add(t.GetSiblingIndex().ToString());
        parts.Reverse();
        return string.Join("/", parts);
    }

    static Transform FindByIndexPath(List<GameObject> roots, string indexPath, bool isScene)
    {
        var parts = indexPath.Length == 0 ? new int[0] : indexPath.Split('/').Select(int.Parse).ToArray();
        int start = 0;
        Transform t;
        if (isScene)
        {
            if (parts.Length == 0) return null;
            t = roots.Select(r => r.transform).FirstOrDefault(r => r.GetSiblingIndex() == parts[0]);
            start = 1;
        }
        else
        {
            t = roots[0].transform;
        }

        for (int i = start; i < parts.Length && t != null; i++)
            t = parts[i] < t.childCount ? t.GetChild(parts[i]) : null;
        return t;
    }

    static string NamePathOf(Transform t)
    {
        var names = new List<string>();
        for (; t != null; t = t.parent) names.Add(t.name);
        names.Reverse();
        return string.Join("/", names);
    }

    /// 씬을 하나씩 열어서 작업하고, 끝나면 원래 열려 있던 씬 구성으로 되돌림.
    /// work가 true를 돌려주면 그 씬을 저장함.
    static void ForEachScene(List<string> scenePaths, string title,
        Func<UnityEngine.SceneManagement.Scene, string, bool> work)
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        var setup = EditorSceneManager.GetSceneManagerSetup();
        try
        {
            for (int i = 0; i < scenePaths.Count; i++)
            {
                string path = scenePaths[i];
                if (EditorUtility.DisplayCancelableProgressBar(title, path, (float)i / scenePaths.Count))
                    break;

                var scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                if (work(scene, path))
                    EditorSceneManager.SaveScene(scene);
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            if (setup.Length > 0)
                EditorSceneManager.RestoreSceneManagerSetup(setup);
            else
                EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects);
        }
    }
}
