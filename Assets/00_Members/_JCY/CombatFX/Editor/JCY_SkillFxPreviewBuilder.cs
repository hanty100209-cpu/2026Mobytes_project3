using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace JCY.CombatFX.EditorTools
{
    /// <summary>
    /// 지금 열린 씬(Effect_JCY) 에 스킬 미리보기를 붙인다.
    /// 씬에 있는 Caster, Enemy_1~3 을 그대로 쓰고, 없으면 새로 만든다. 아군 자리 2개와 연출 재생기를 더한다.
    /// </summary>
    public static class JCY_SkillFxPreviewBuilder
    {
        private const string Root = "Assets/00_Members/_JCY/CombatFX/";
        private const string CharacterFolder = "Assets/05_Mobytes/Characters/";
        private const string EnemySpritePath = "Assets/05_Mobytes/Enemies/Sprites/Enemy_1001.png";

        private static readonly Dictionary<int, string> Names = new Dictionary<int, string>
        {
            { 2001, "로웬" }, { 2002, "스칼렛" }, { 2003, "파인" }, { 2004, "브라스" }, { 2005, "벨" }, { 2006, "제이드" },
            { 2007, "더스크" }, { 2008, "코발트" }, { 2009, "엠버" }, { 2010, "브라이어" }, { 2011, "솔라" }, { 2012, "글라시온" },
            { 2013, "이그니스" }, { 2014, "라이덴" }, { 2015, "루나" }, { 2016, "아스트라" }, { 2017, "코퍼" },
        };

        [MenuItem("JCY/전투 연출/현재 씬에 스킬 미리보기 추가")]
        public static void AddToOpenScene()
        {
            var hitMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "Resources/JCY_CombatFX/M_JCY_HitFlash.mat");
            var layerMaterial = AssetDatabase.LoadAssetAtPath<Material>(Root + "Resources/JCY_CombatFX/M_JCY_PixelLayer.mat");
            if (hitMaterial == null || layerMaterial == null)
            {
                EditorUtility.DisplayDialog("전투 연출", "M_JCY_HitFlash / M_JCY_PixelLayer 머티리얼을 찾지 못했어요.", "확인");
                return;
            }

            var existing = Object.FindFirstObjectByType<JCY_SkillFxPreview>(FindObjectsInactive.Include);
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("전투 연출", "이 씬에 이미 스킬 미리보기가 있어요. 지우고 다시 만들까요?", "다시 만들기", "취소")) return;
                Undo.DestroyObjectImmediate(existing.gameObject);
            }

            // 평타 미리보기 조작판은 화면 왼쪽 위가 겹치므로 꺼 둔다 (지우지는 않음).
            foreach (var old in Object.FindObjectsByType<JCY_CombatFxPreview>(FindObjectsSortMode.None))
            {
                Undo.RecordObject(old.gameObject, "평타 미리보기 끄기");
                old.gameObject.SetActive(false);
            }

            var kick = Object.FindFirstObjectByType<JCY_ScreenKick>();
            if (kick == null && Camera.main != null) kick = Undo.AddComponent<JCY_ScreenKick>(Camera.main.gameObject);

            // 캐릭터
            var casterGo = GameObject.Find("Caster");
            if (casterGo == null)
            {
                casterGo = new GameObject("Caster");
                casterGo.transform.position = new Vector3(-1.4f, 0f, 0f);
                Undo.RegisterCreatedObjectUndo(casterGo, "Caster");
            }
            var casterRenderer = casterGo.GetComponent<SpriteRenderer>();
            if (casterRenderer == null)
            {
                casterRenderer = Undo.AddComponent<SpriteRenderer>(casterGo);
                casterRenderer.sortingOrder = 10;
            }

            // 적 3명
            var enemySprite = LoadSprites(EnemySpritePath).FirstOrDefault(s => s.name == "1001_Idle_00");
            var enemies = new List<JCY_HitFlashFx>();
            for (int i = 0; i < 3; i++)
            {
                var go = GameObject.Find($"Enemy_{i + 1}");
                if (go == null)
                {
                    go = new GameObject($"Enemy_{i + 1}");
                    Undo.RegisterCreatedObjectUndo(go, go.name);
                    var sr = go.AddComponent<SpriteRenderer>();
                    sr.sprite = enemySprite;
                    sr.sortingOrder = 10 - i;
                }
                var hit = go.GetComponentInChildren<JCY_HitFlashFx>();
                if (hit == null) hit = Undo.AddComponent<JCY_HitFlashFx>(go.GetComponentInChildren<SpriteRenderer>().gameObject);
                var hitSo = new SerializedObject(hit);
                hitSo.FindProperty("hitMaterial").objectReferenceValue = hitMaterial;
                hitSo.ApplyModifiedProperties();
                enemies.Add(hit);
            }

            // 미리보기 뿌리
            var root = new GameObject("JCY_SkillFxPreview");
            Undo.RegisterCreatedObjectUndo(root, "스킬 미리보기");

            var player = root.AddComponent<JCY_CombatFxPlayer>();
            var playerSo = new SerializedObject(player);
            playerSo.FindProperty("layerMaterial").objectReferenceValue = layerMaterial;
            playerSo.FindProperty("hitMaterial").objectReferenceValue = hitMaterial;
            playerSo.FindProperty("screenKick").objectReferenceValue = kick;
            playerSo.FindProperty("backOrder").intValue = 4;
            playerSo.FindProperty("frontOrder").intValue = 30;
            playerSo.FindProperty("applyKnockback").boolValue = true;
            playerSo.ApplyModifiedPropertiesWithoutUndo();

            // 아군 자리 2개 (지원 스킬용)
            var allySprite = LoadSprites(CharacterFolder + "Unit_2002.png").FirstOrDefault(s => s.name == "2002_Idle_00");
            var allies = new List<Transform>();
            for (int i = 0; i < 2; i++)
            {
                var ally = new GameObject($"Ally_{i + 1}");
                ally.transform.SetParent(root.transform, false);
                var sr = ally.AddComponent<SpriteRenderer>();
                sr.sprite = allySprite;
                sr.sortingOrder = 9 - i;
                ally.SetActive(false);
                allies.Add(ally.transform);
            }

            var preview = root.AddComponent<JCY_SkillFxPreview>();
            var so = new SerializedObject(preview);
            so.FindProperty("player").objectReferenceValue = player;
            so.FindProperty("caster").objectReferenceValue = casterGo.transform;
            so.FindProperty("casterRenderer").objectReferenceValue = casterRenderer;
            var enemiesProp = so.FindProperty("enemies");
            enemiesProp.arraySize = enemies.Count;
            for (int i = 0; i < enemies.Count; i++) enemiesProp.GetArrayElementAtIndex(i).objectReferenceValue = enemies[i];
            var alliesProp = so.FindProperty("allies");
            alliesProp.arraySize = allies.Count;
            for (int i = 0; i < allies.Count; i++) alliesProp.GetArrayElementAtIndex(i).objectReferenceValue = allies[i];

            var ids = Names.Keys.OrderBy(x => x).ToList();
            var unitsProp = so.FindProperty("units");
            unitsProp.arraySize = ids.Count;
            for (int i = 0; i < ids.Count; i++)
            {
                int id = ids[i];
                var sprites = LoadSprites(CharacterFolder + $"Unit_{id}.png").OrderBy(s => s.name).ToArray();
                var element = unitsProp.GetArrayElementAtIndex(i);
                element.FindPropertyRelative("id").intValue = id;
                element.FindPropertyRelative("displayName").stringValue = Names[id];
                var spritesProp = element.FindPropertyRelative("sprites");
                spritesProp.arraySize = sprites.Length;
                for (int s = 0; s < sprites.Length; s++) spritesProp.GetArrayElementAtIndex(s).objectReferenceValue = sprites[s];
            }
            so.ApplyModifiedPropertiesWithoutUndo();

            EditorSceneManager.MarkSceneDirty(root.scene);
            Selection.activeGameObject = root;
            Debug.Log("[전투 연출] 현재 씬에 스킬 미리보기를 추가했어요. 씬을 저장한 뒤 Play 를 누르고 왼쪽 위 조작판을 쓰세요.");
        }

        private static Sprite[] LoadSprites(string path) => AssetDatabase.LoadAllAssetsAtPath(path).OfType<Sprite>().ToArray();
    }
}
