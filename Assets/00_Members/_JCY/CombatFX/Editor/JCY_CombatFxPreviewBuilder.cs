using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JCY.CombatFX.EditorTools
{
    /// <summary>평타 연출 미리보기용 새 씬을 만들어 준다. 기존 씬은 건드리지 않는다.</summary>
    public static class JCY_CombatFxPreviewBuilder
    {
        private const string Root = "Assets/00_Members/_JCY/CombatFX/";
        private const string CharacterFolder = "Assets/05_Mobytes/Characters/";
        private const string EnemySpritePath = "Assets/05_Mobytes/Enemies/Sprites/Enemy_1001.png";

        private static readonly Dictionary<int, string> Names = new Dictionary<int, string>
        {
            { 2003, "파인" }, { 2004, "브라스" }, { 2005, "벨" }, { 2008, "코발트" },
            { 2009, "엠버" }, { 2010, "브라이어" }, { 2015, "루나" }, { 2016, "아스트라" },
        };

        [MenuItem("JCY/전투 연출/평타 미리보기 씬 만들기")]
        public static void Build()
        {
            if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

            var hitMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "Resources/JCY_CombatFX/M_JCY_HitFlash.mat");
            var projectileMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "Resources/JCY_CombatFX/M_JCY_Projectile.mat");
            var muzzleMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "Resources/JCY_CombatFX/M_JCY_MuzzleFlash.mat");
            if (hitMaterial == null || projectileMaterial == null || muzzleMaterial == null)
            {
                EditorUtility.DisplayDialog("전투 연출", "Assets/00_Members/_JCY/CombatFX/Materials 의 머티리얼을 찾지 못했어요.", "확인");
                return;
            }

            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // 카메라 (사이트와 비슷한 배경색)
            var cameraGo = new GameObject("Main Camera") { tag = "MainCamera" };
            var camera = cameraGo.AddComponent<Camera>();
            camera.orthographic = true;
            camera.orthographicSize = 2.4f;
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color32(0x19, 0x2a, 0x2c, 0xff);
            cameraGo.transform.position = new Vector3(0f, 0.6f, -10f);
            var kick = cameraGo.AddComponent<JCY_ScreenKick>();

            // 연출 재생기
            var fxGo = new GameObject("JCY_BasicAttackFx");
            var fx = fxGo.AddComponent<JCY_BasicAttackFx>();
            var fxSo = new SerializedObject(fx);
            fxSo.FindProperty("projectileMaterial").objectReferenceValue = projectileMaterial;
            fxSo.FindProperty("muzzleFlashMaterial").objectReferenceValue = muzzleMaterial;
            fxSo.FindProperty("screenKick").objectReferenceValue = kick;
            fxSo.ApplyModifiedPropertiesWithoutUndo();

            // 캐릭터
            var casterGo = new GameObject("Caster");
            casterGo.transform.position = new Vector3(-1.4f, 0f, 0f);
            var casterRenderer = casterGo.AddComponent<SpriteRenderer>();
            casterRenderer.sortingOrder = 10;

            var units = new List<JCY_CombatFxPreview.UnitEntry>();
            foreach (int id in JCY_CombatFxPalette.RangedUnitIds.OrderBy(x => x))
            {
                units.Add(new JCY_CombatFxPreview.UnitEntry
                {
                    id = id,
                    displayName = Names.TryGetValue(id, out var n) ? n : id.ToString(),
                    sprite = LoadSprite(CharacterFolder + $"Unit_{id}.png", $"{id}_Idle_00"),
                });
            }

            // 적 3명 (사이트의 주 대상 / 위 / 아래 위치)
            var enemySprite = LoadSprite(EnemySpritePath, "1001_Idle_00");
            var enemyPositions = new[] { new Vector3(0.8f, 0f, 0f), new Vector3(1.5f, 0.62f, 0f), new Vector3(1.9f, -0.11f, 0f) };
            var targets = new List<JCY_HitFlashFx>();
            for (int i = 0; i < enemyPositions.Length; i++)
            {
                var enemyGo = new GameObject($"Enemy_{i + 1}");
                enemyGo.transform.position = enemyPositions[i];
                var sr = enemyGo.AddComponent<SpriteRenderer>();
                sr.sprite = enemySprite;
                sr.sortingOrder = 10 - i;
                var hit = enemyGo.AddComponent<JCY_HitFlashFx>();
                var hitSo = new SerializedObject(hit);
                hitSo.FindProperty("hitMaterial").objectReferenceValue = hitMaterial;
                hitSo.ApplyModifiedPropertiesWithoutUndo();
                targets.Add(hit);
            }

            // 미리보기 조작판
            var previewGo = new GameObject("JCY_CombatFxPreview");
            var preview = previewGo.AddComponent<JCY_CombatFxPreview>();
            var so = new SerializedObject(preview);
            so.FindProperty("fx").objectReferenceValue = fx;
            so.FindProperty("caster").objectReferenceValue = casterGo.transform;
            so.FindProperty("casterRenderer").objectReferenceValue = casterRenderer;
            var targetsProp = so.FindProperty("targets");
            targetsProp.arraySize = targets.Count;
            for (int i = 0; i < targets.Count; i++) targetsProp.GetArrayElementAtIndex(i).objectReferenceValue = targets[i];
            var unitsProp = so.FindProperty("units");
            unitsProp.arraySize = units.Count;
            for (int i = 0; i < units.Count; i++)
            {
                var element = unitsProp.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("id").intValue = units[i].id;
                element.FindPropertyRelative("displayName").stringValue = units[i].displayName;
                element.FindPropertyRelative("sprite").objectReferenceValue = units[i].sprite;
            }
            so.ApplyModifiedPropertiesWithoutUndo();
            casterRenderer.sprite = units.Count > 0 ? units[0].sprite : null;

            Selection.activeGameObject = previewGo;
            Debug.Log("[전투 연출] 평타 미리보기 씬을 만들었어요. Play 를 누르고 왼쪽 위 버튼으로 재생하세요. (씬은 저장되지 않은 상태예요)");
        }

        private static Sprite LoadSprite(string path, string spriteName)
        {
            var sprites = AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
            return sprites.FirstOrDefault(s => s.name == spriteName) ?? sprites.FirstOrDefault();
        }
    }
}
