using System.Collections.Generic;
using System.Text;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

/// <summary>
/// Build Settings에 등록된 모든 씬을 돌면서 루트 Canvas의 CanvasScaler를
/// Scale With Screen Size + 지정 해상도(기본 1080x1920)로 맞추는 에디터 툴.
/// 메뉴: Tools/Canvas 해상도 일괄 설정
/// </summary>
public class CanvasResolutionSetter : EditorWindow
{
    Vector2Int resolution = new Vector2Int(1080, 1920);
    bool changeMatch = false;
    float match = 0.5f;
    bool addScalerIfMissing = true;
    bool includeDisabledScenes = false;

    Vector2 scroll;
    string log = "";

    [MenuItem("Tools/Canvas 해상도 일괄 설정")]
    static void Open()
    {
        var window = GetWindow<CanvasResolutionSetter>("Canvas 해상도");
        window.minSize = new Vector2(380, 320);
    }

    void OnGUI()
    {
        EditorGUILayout.LabelField("빌드 씬의 모든 Canvas 해상도 맞추기", EditorStyles.boldLabel);
        EditorGUILayout.Space();

        resolution = EditorGUILayout.Vector2IntField("Reference Resolution", resolution);

        changeMatch = EditorGUILayout.Toggle("Match 값도 변경", changeMatch);
        using (new EditorGUI.DisabledScope(!changeMatch))
            match = EditorGUILayout.Slider("  Match (0=가로, 1=세로)", match, 0f, 1f);

        addScalerIfMissing = EditorGUILayout.Toggle("CanvasScaler 없으면 추가", addScalerIfMissing);
        includeDisabledScenes = EditorGUILayout.Toggle("비활성 빌드 씬도 포함", includeDisabledScenes);

        EditorGUILayout.Space();
        using (new EditorGUILayout.HorizontalScope())
        {
            if (GUILayout.Button("미리보기 (변경 없음)", GUILayout.Height(28)))
                Run(false);
            if (GUILayout.Button("적용 후 저장", GUILayout.Height(28)))
            {
                if (EditorUtility.DisplayDialog("Canvas 해상도 일괄 설정",
                        $"빌드 씬의 모든 Canvas를 {resolution.x} x {resolution.y}로 바꾸고 씬을 저장합니다.\n계속할까요?",
                        "적용", "취소"))
                    Run(true);
            }
        }

        EditorGUILayout.Space();
        scroll = EditorGUILayout.BeginScrollView(scroll);
        EditorGUILayout.TextArea(log, GUILayout.ExpandHeight(true));
        EditorGUILayout.EndScrollView();
    }

    void Run(bool apply)
    {
        // 열려 있는 씬에 저장 안 된 변경이 있으면 먼저 물어본다
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo())
            return;

        // 작업 끝나고 원래 열려 있던 씬 구성으로 되돌리기 위해 기억
        SceneSetup[] originalSetup = EditorSceneManager.GetSceneManagerSetup();

        var sb = new StringBuilder();
        int totalChanged = 0;
        int sceneCount = 0;

        var scenes = new List<EditorBuildSettingsScene>();
        foreach (var s in EditorBuildSettings.scenes)
            if ((s.enabled || includeDisabledScenes) && !string.IsNullOrEmpty(s.path))
                scenes.Add(s);

        try
        {
            for (int i = 0; i < scenes.Count; i++)
            {
                string path = scenes[i].path;
                if (EditorUtility.DisplayCancelableProgressBar("Canvas 해상도 설정",
                        path, (float)i / scenes.Count))
                {
                    sb.AppendLine("사용자가 취소함");
                    break;
                }

                if (AssetDatabase.LoadAssetAtPath<SceneAsset>(path) == null)
                {
                    sb.AppendLine($"[없음] {path}");
                    continue;
                }

                Scene scene = EditorSceneManager.OpenScene(path, OpenSceneMode.Single);
                sceneCount++;
                sb.AppendLine($"■ {path}");

                int changed = ProcessScene(scene, apply, sb);
                totalChanged += changed;

                if (apply && changed > 0)
                {
                    EditorSceneManager.MarkSceneDirty(scene);
                    EditorSceneManager.SaveScene(scene);
                }
            }
        }
        finally
        {
            EditorUtility.ClearProgressBar();
            if (originalSetup != null && originalSetup.Length > 0)
                EditorSceneManager.RestoreSceneManagerSetup(originalSetup);
        }

        sb.Insert(0, $"{(apply ? "적용 완료" : "미리보기")} — 씬 {sceneCount}개, Canvas {totalChanged}개 {(apply ? "변경" : "변경 예정")}\n\n");
        log = sb.ToString();
        Debug.Log("[CanvasResolutionSetter]\n" + log);
    }

    int ProcessScene(Scene scene, bool apply, StringBuilder sb)
    {
        int changed = 0;

        foreach (GameObject root in scene.GetRootGameObjects())
        {
            // 비활성 오브젝트까지 포함
            foreach (Canvas canvas in root.GetComponentsInChildren<Canvas>(true))
            {
                // 중첩 Canvas는 CanvasScaler가 무시되므로 루트 Canvas만 처리
                if (!IsRootCanvas(canvas)) continue;
                // World Space는 해상도 개념이 없으므로 제외
                if (canvas.renderMode == RenderMode.WorldSpace) continue;

                string name = GetPath(canvas.transform);
                CanvasScaler scaler = canvas.GetComponent<CanvasScaler>();

                if (scaler == null)
                {
                    if (!addScalerIfMissing)
                    {
                        sb.AppendLine($"   - {name} : CanvasScaler 없음 (건너뜀)");
                        continue;
                    }
                    sb.AppendLine($"   + {name} : CanvasScaler 추가");
                    if (apply) scaler = canvas.gameObject.AddComponent<CanvasScaler>();
                    changed++;
                    if (!apply) continue;
                }
                else if (IsAlreadySet(scaler))
                {
                    continue;
                }
                else
                {
                    sb.AppendLine($"   * {name} : {scaler.uiScaleMode} {scaler.referenceResolution.x}x{scaler.referenceResolution.y} → {resolution.x}x{resolution.y}");
                    changed++;
                }

                if (apply) Apply(scaler);
            }
        }

        if (changed == 0) sb.AppendLine("   (변경할 Canvas 없음)");
        return changed;
    }

    bool IsAlreadySet(CanvasScaler scaler)
    {
        return scaler.uiScaleMode == CanvasScaler.ScaleMode.ScaleWithScreenSize
               && scaler.referenceResolution == (Vector2)resolution
               && (!changeMatch || (scaler.screenMatchMode == CanvasScaler.ScreenMatchMode.MatchWidthOrHeight
                                    && Mathf.Approximately(scaler.matchWidthOrHeight, match)));
    }

    void Apply(CanvasScaler scaler)
    {
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = resolution;
        if (changeMatch)
        {
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = match;
        }

        // 프리팹 인스턴스인 경우 오버라이드로 기록되도록
        PrefabUtility.RecordPrefabInstancePropertyModifications(scaler);
        EditorUtility.SetDirty(scaler);
    }

    static bool IsRootCanvas(Canvas canvas)
    {
        Transform parent = canvas.transform.parent;
        return parent == null || parent.GetComponentInParent<Canvas>(true) == null;
    }

    static string GetPath(Transform t)
    {
        string path = t.name;
        while (t.parent != null)
        {
            t = t.parent;
            path = t.name + "/" + path;
        }
        return path;
    }
}
