using System.Collections.Generic;
using UnityEditor;
using UnityEditor.Build.Profile;
using UnityEditor.SceneManagement;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.SceneManagement;

internal sealed class SceneSwitcherWindow : EditorWindow
{
    private ReorderableList sceneList;
    private Vector2 scrollPosition;

    [MenuItem("Tools/Scene Switcher")]
    private static void ShowWindow()
    {
        var window = GetWindow<SceneSwitcherWindow>("Scene Switcher");
        window.minSize = new Vector2(320, 180);
    }

    private void OnEnable()
    {
        var settings = SceneSwitcherSettings.instance;
        sceneList = new ReorderableList(settings.SceneGuids, typeof(string), true, true, true, true)
        {
            elementHeight = EditorGUIUtility.singleLineHeight * 2 + 8,
            drawHeaderCallback = rect => EditorGUI.LabelField(rect, "씬 목록"),
            drawElementCallback = DrawScene,
            onAddCallback = list =>
            {
                settings.SceneGuids.Add(string.Empty);
                list.index = settings.SceneGuids.Count - 1;
                settings.SaveList();
            },
            onReorderCallback = _ => settings.SaveList(),
            onRemoveCallback = list =>
            {
                ReorderableList.defaultBehaviours.DoRemoveButton(list);
                settings.SaveList();
            }
        };

        EditorSceneManager.activeSceneChangedInEditMode += OnActiveSceneChanged;
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
    }

    private void OnDisable()
    {
        EditorSceneManager.activeSceneChangedInEditMode -= OnActiveSceneChanged;
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
    }

    private void OnProjectChange()
    {
        Repaint();
    }

    private void OnActiveSceneChanged(Scene previous, Scene current)
    {
        Repaint();
    }

    private void OnPlayModeChanged(PlayModeStateChange state)
    {
        Repaint();
    }

    private void OnGUI()
    {
        using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode ||
                                          BuildPipeline.isBuildingPlayer))
        {
            if (GUILayout.Button("빌드 씬 목록에 적용"))
                EditorApplication.delayCall += ApplyBuildSceneList;
        }

        DrawDropArea();

        if (EditorApplication.isPlayingOrWillChangePlaymode)
            EditorGUILayout.HelpBox("씬을 이동하려면 플레이 모드를 종료하세요.", MessageType.Info);

        using (var scroll = new EditorGUILayout.ScrollViewScope(scrollPosition))
        {
            scrollPosition = scroll.scrollPosition;
            sceneList.DoLayoutList();
        }
    }

    private static void ApplyBuildSceneList()
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode || BuildPipeline.isBuildingPlayer)
            return;

        const string title = "빌드 씬 목록에 적용";
        var scenes = new List<EditorBuildSettingsScene>();
        var seenGuids = new HashSet<string>();
        var sceneGuids = SceneSwitcherSettings.instance.SceneGuids;
        for (int i = 0; i < sceneGuids.Count; i++)
        {
            string guid = sceneGuids[i];
            if (string.IsNullOrEmpty(guid) || !seenGuids.Add(guid))
                continue;

            string path = AssetDatabase.GUIDToAssetPath(guid);
            if (string.IsNullOrEmpty(path) || AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            {
                EditorUtility.DisplayDialog(title, $"{i + 1}번째 씬을 찾을 수 없습니다. 해당 항목을 수정하거나 제거한 후 다시 적용하세요.", "확인");
                return;
            }

            scenes.Add(new EditorBuildSettingsScene(path, true));
        }

        if (scenes.Count == 0)
        {
            EditorUtility.DisplayDialog(title, "적용할 씬을 하나 이상 지정하세요.", "확인");
            return;
        }

        var profile = BuildProfile.GetActiveBuildProfile();
        bool usesProfileScenes = profile != null && profile.overrideGlobalScenes;
        string target = usesProfileScenes ? $"빌드 프로파일 '{profile.name}'의 씬 목록" : "전역 빌드 씬 목록";
        string message = $"{target}을 Scene Switcher에 지정한 씬 {scenes.Count}개로 교체합니다.\n\n"
                         + "목록 순서대로 등록하며 모두 빌드에 포함됩니다.";
        if (!EditorUtility.DisplayDialog(title, message, "적용", "취소"))
            return;

        EditorBuildSettings.scenes = scenes.ToArray();
        if (usesProfileScenes)
        {
            EditorUtility.SetDirty(profile);
            AssetDatabase.SaveAssetIfDirty(profile);
        }
    }

    private void DrawDropArea()
    {
        var rect = GUILayoutUtility.GetRect(0, 44, GUILayout.ExpandWidth(true));
        GUI.Box(rect, "씬 에셋을 한 번에 추가하려면 여기에 드롭");

        var currentEvent = Event.current;
        if (!rect.Contains(currentEvent.mousePosition) ||
            (currentEvent.type != EventType.DragUpdated && currentEvent.type != EventType.DragPerform))
            return;

        var settings = SceneSwitcherSettings.instance;
        bool added = false;
        bool hasScene = false;

        foreach (var asset in DragAndDrop.objectReferences)
        {
            if (!(asset is SceneAsset scene))
                continue;

            string guid = AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(scene));
            if (string.IsNullOrEmpty(guid) || settings.SceneGuids.Contains(guid))
                continue;

            hasScene = true;
            if (currentEvent.type == EventType.DragPerform)
            {
                settings.SceneGuids.Add(guid);
                added = true;
            }
        }

        DragAndDrop.visualMode = hasScene ? DragAndDropVisualMode.Copy : DragAndDropVisualMode.Rejected;
        if (added)
        {
            DragAndDrop.AcceptDrag();
            settings.SaveList();
        }
        currentEvent.Use();
    }

    private void DrawScene(Rect rect, int index, bool isActive, bool isFocused)
    {
        var settings = SceneSwitcherSettings.instance;
        string guid = settings.SceneGuids[index];
        string path = string.IsNullOrEmpty(guid) ? string.Empty : AssetDatabase.GUIDToAssetPath(guid);
        var scene = string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<SceneAsset>(path);

        float lineHeight = EditorGUIUtility.singleLineHeight;
        var button = new Rect(rect.xMax - 52, rect.y + 2, 48, lineHeight);
        var field = new Rect(rect.x, button.y, Mathf.Max(0, button.x - rect.x - 6), lineHeight);

        EditorGUI.BeginChangeCheck();
        scene = (SceneAsset)EditorGUI.ObjectField(field, scene, typeof(SceneAsset), false);
        if (EditorGUI.EndChangeCheck())
        {
            path = scene != null ? AssetDatabase.GetAssetPath(scene) : string.Empty;
            guid = scene != null ? AssetDatabase.AssetPathToGUID(path) : string.Empty;
            settings.SceneGuids[index] = guid;
            settings.SaveList();
        }

        var label = new Rect(field.x, field.yMax, rect.width, lineHeight);
        if (scene != null)
        {
            string text = path == SceneManager.GetActiveScene().path ? $"(현재) {path}" : path;
            EditorGUI.LabelField(label, new GUIContent(text, path), EditorStyles.miniLabel);
        }
        else if (!string.IsNullOrEmpty(guid))
        {
            EditorGUI.LabelField(label, "씬을 찾을 수 없음", EditorStyles.miniLabel);
        }

        using (new EditorGUI.DisabledScope(scene == null || EditorApplication.isPlayingOrWillChangePlaymode))
        {
            if (GUI.Button(button, "이동"))
                EditorApplication.delayCall += () => OpenScene(guid);
        }
    }

    private static void OpenScene(string guid)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            return;

        string path = AssetDatabase.GUIDToAssetPath(guid);
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
            return;

        if (EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
    }
}
