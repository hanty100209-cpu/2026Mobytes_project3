using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Health = _KTH.Sample_2._01_Scripts.HealthSystem;
using HPBar = _KTH.Sample_2._01_Scripts.UI.HPBar;

[InitializeOnLoad]
internal static class Sample2Check
{
    const string Root = "Assets/_KTH/Sample 2";
    const string Command = "Temp/Sample2Command.txt";
    const string Output = "Temp/Sample2Audit.txt";
    static readonly List<string> Results = new List<string>();
    static double start;
    static int stage;
    static bool running;
    static Health health;
    static int initialHealth;
    static Transform fill;
    public static void BatchRun()
    {
        SessionState.SetBool("Sample2Check.CheckExit", false);
        SessionState.SetBool("Sample2Check.Batch", true);
        EditorSceneManager.OpenScene(Root + "/Scenes/SampleScene.unity");
        Repair();
        Time.timeScale = 1;
        File.WriteAllText("Temp/Sample2RuntimeErrors.txt", "");
        SessionState.SetBool("Sample2Check.Active", true);
        SessionState.SetBool("Sample2Check.Pending", true);
        EditorApplication.isPlaying = true;
    }
    static Sample2Check()
    {
        EditorApplication.update += Update;
        Application.logMessageReceived += OnLog;
    }
    static void OnLog(string message, string trace, LogType type)
    {
        if (SessionState.GetBool("Sample2Check.Active", false) &&
            (type == LogType.Error || type == LogType.Exception || type == LogType.Assert))
            File.AppendAllText("Temp/Sample2RuntimeErrors.txt", message + "\n" + trace + "\n");
    }
    static void Update()
    {
        if (EditorApplication.isCompiling || EditorApplication.isUpdating) return;
        if (File.Exists(Command))
        {
            var command = File.ReadAllText(Command).Trim();
            File.Delete(Command);
            try
            {
                if (command == "audit") Audit();
                if (command == "reload")
                {
                    if (EditorApplication.isPlaying) throw new Exception("Stop play mode before reloading");
                    var scene = SceneManager.GetActiveScene();
                    if (scene.isDirty)
                        EditorSceneManager.SaveScene(scene, "Temp/Sample2BeforeLayerReload.unity", true);
                    EditorSceneManager.OpenScene(Root + "/Scenes/SampleScene.unity");
                    Repair();
                }
                if (command == "repair") Repair();
                if (command == "play")
                {
                    Time.timeScale = 1f;
                    File.WriteAllText("Temp/Sample2RuntimeErrors.txt", "");
                    SessionState.SetBool("Sample2Check.Active", true);
                    SessionState.SetBool("Sample2Check.Pending", true);
                    EditorApplication.isPlaying = true;
                }
            }
            catch (Exception ex) { File.WriteAllText(Output, ex.ToString()); }
        }
        if (SessionState.GetBool("Sample2Check.CheckExit", false) && !EditorApplication.isPlayingOrWillChangePlaymode)
        {
            SessionState.SetBool("Sample2Check.CheckExit", false);
            SessionState.SetBool("Sample2Check.Active", false);
            File.AppendAllText("Temp/Sample2PlayResults.txt", "Exited play mode; errors=" + File.ReadAllText("Temp/Sample2RuntimeErrors.txt").Length + " bytes\n");
            if (SessionState.GetBool("Sample2Check.Batch", false))
            {
                SessionState.SetBool("Sample2Check.Batch", false);
                EditorApplication.Exit(File.ReadAllText("Temp/Sample2RuntimeErrors.txt").Length == 0 ? 0 : 1);
            }
        }
        if (SessionState.GetBool("Sample2Check.Pending", false) && EditorApplication.isPlaying && !running)
        {
            SessionState.SetBool("Sample2Check.Pending", false);
            running = true;
            start = EditorApplication.timeSinceStartup;
            stage = 0;
            File.WriteAllText("Temp/Sample2PlayResults.txt", "Started: " + SceneManager.GetActiveScene().path + "\n");
        }
        if (!running || !EditorApplication.isPlaying) return;
        var elapsed = EditorApplication.timeSinceStartup - start;
        if (stage == 0 && elapsed > 2)
        {
            health = UnityEngine.Object.FindObjectsByType<Health>(FindObjectsSortMode.None).FirstOrDefault(x => x.healthType == _KTH.Sample_2._01_Scripts.HealthType.Player);
            if (health != null)
            {
                initialHealth = health.HP;
                var bar = health.GetComponentInChildren<HPBar>(true);
                fill = bar == null ? null : new SerializedObject(bar).FindProperty("_bar").objectReferenceValue as Transform;
                health.Damaged(1);
                File.AppendAllText("Temp/Sample2PlayResults.txt", $"Damage: HP={health.HP}/{health.MaxHP}; bar={fill?.localScale.x}; expected={(float)health.HP / health.MaxHP}\n");
                if (!Application.isBatchMode) ScreenCapture.CaptureScreenshot("Temp/Sample2Damage.png");
            }
            else File.AppendAllText("Temp/Sample2PlayResults.txt", "FAIL: player health not found\n");
            stage = 1;
        }
        if (stage == 1 && elapsed > 3)
        {
            if (health != null)
            {
                health.Heal();
                File.AppendAllText("Temp/Sample2PlayResults.txt", $"Heal: HP={health.HP}/{health.MaxHP}; bar={fill?.localScale.x}\n");
            }
            var towerPrefab = AssetDatabase.LoadAssetAtPath<GameObject>(Root + "/03_Prefabs/Building/Tower.prefab");
            var tower = UnityEngine.Object.Instantiate(towerPrefab, new Vector3(7, 0, 0), Quaternion.identity);
            var construction = tower.GetComponent<_KTH.Sample_2._01_Scripts.Buildings.BuildingConstruction>();
            construction.OnComplete += () => File.AppendAllText("Temp/Sample2PlayResults.txt", "Construction shader completed; collider=" + tower.GetComponent<Collider2D>().enabled + "\n");
            construction.ShowBuilding();
            stage = 2;
        }
        if (stage == 2 && elapsed > 15)
        {
            var enemies = UnityEngine.Object.FindObjectsByType<_KTH.Sample_2._01_Scripts.Enemy>(FindObjectsSortMode.None);
            File.AppendAllText("Temp/Sample2PlayResults.txt", $"Wave={_KTH.Sample_2._01_Scripts.EnemyManager.Instance?.Wave}; enemies={enemies.Length}\n");
            if (!Application.isBatchMode) ScreenCapture.CaptureScreenshot("Temp/Sample2Play.png");
            stage = 3;
        }
        if (stage == 3 && elapsed > 17)
        {
            File.AppendAllText("Temp/Sample2PlayResults.txt", "Stopping play mode\n");
            running = false;
            SessionState.SetBool("Sample2Check.CheckExit", true);
            EditorApplication.isPlaying = false;
        }
    }
    static void Audit()
    {
        Results.Clear();
        Results.Add("Scene: " + SceneManager.GetActiveScene().path);
        Results.Add("Playing: " + EditorApplication.isPlaying);
        foreach (var bar in Resources.FindObjectsOfTypeAll<HPBar>().Where(x => x.gameObject.scene.IsValid()))
        {
            Results.Add("HPBAR " + PathOf(bar.transform));
            foreach (var sr in bar.GetComponentsInChildren<SpriteRenderer>(true))
                Results.Add($"  Sprite={sr.name}; sprite={AssetDatabase.GetAssetPath(sr.sprite)}; active={sr.gameObject.activeInHierarchy}; bounds={sr.bounds}; order={sr.sortingOrder}; shader={sr.sharedMaterial?.shader?.name}; supported={sr.sharedMaterial?.shader?.isSupported}");
        }
        foreach (var path in AssetDatabase.FindAssets("t:Material", new[] { Root }).Select(AssetDatabase.GUIDToAssetPath))
        {
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Results.Add($"MATERIAL {path}: shader={mat.shader?.name}; supported={mat.shader?.isSupported}; progress={mat.HasProperty("_Progress")}");
            if (mat.shader != null)
                foreach (var error in ShaderUtil.GetShaderMessages(mat.shader)) Results.Add($"  SHADER {error.severity}: {error.message}");
        }
        foreach (var sr in Resources.FindObjectsOfTypeAll<SpriteRenderer>().Where(x => x.gameObject.scene.IsValid() && x.sprite == null))
            Results.Add("MISSING SPRITE " + PathOf(sr.transform));
        File.WriteAllLines(Output, Results);
    }
    static void Repair()
    {
        var materialPath = Root + "/_/Materials/HealthBar.mat";
        var material = AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (material == null)
        {
            material = new Material(Shader.Find("Universal Render Pipeline/2D/Sprite-Unlit-Default"));
            AssetDatabase.CreateAsset(material, materialPath);
        }
        var sprite = AssetDatabase.LoadAssetAtPath<Sprite>(Root + "/_/Textures/HealthBar.png");
        if (sprite == null) throw new Exception("Health bar sprite did not import");
        foreach (var path in AssetDatabase.FindAssets("t:Prefab", new[] { Root + "/03_Prefabs" }).Select(AssetDatabase.GUIDToAssetPath))
        {
            var prefab = PrefabUtility.LoadPrefabContents(path);
            try
            {
                var bars = prefab.GetComponentsInChildren<HPBar>(true);
                if (bars.Length == 0) continue;
                foreach (var bar in bars) FixBar(bar, sprite, material);
                PrefabUtility.SaveAsPrefabAsset(prefab, path);
            }
            finally { PrefabUtility.UnloadPrefabContents(prefab); }
        }
        foreach (var bar in Resources.FindObjectsOfTypeAll<HPBar>().Where(x => x.gameObject.scene.IsValid()))
        {
            FixBar(bar, sprite, material);
            PrefabUtility.RecordPrefabInstancePropertyModifications(bar.gameObject);
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        AssetDatabase.SaveAssets();
        Audit();
    }
    static void FixBar(HPBar bar, Sprite sprite, Material material)
    {
        foreach (var sr in bar.GetComponentsInChildren<SpriteRenderer>(true))
        {
            sr.sprite = sprite;
            sr.sharedMaterial = material;
            sr.sortingLayerID = SortingLayer.NameToID("WorldUI");
            sr.sortingOrder = sr.name == "Background" ? 0 : 1;
            EditorUtility.SetDirty(sr);
            if (PrefabUtility.IsPartOfPrefabInstance(sr)) PrefabUtility.RecordPrefabInstancePropertyModifications(sr);
        }
    }
    static string PathOf(Transform transform) => transform.parent == null ? transform.name : PathOf(transform.parent) + "/" + transform.name;
}
