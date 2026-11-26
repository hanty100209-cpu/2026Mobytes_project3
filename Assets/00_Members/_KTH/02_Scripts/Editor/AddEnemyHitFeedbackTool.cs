using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib.Feedback;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEditor;
using UnityEngine;

namespace _KTH._02_Scripts.EditorTools
{
    /// <summary>
    /// _JHY/Prefabs 의 적 프리팹 자식 "Renderer" 오브젝트에 FeedbackPlayer, PlayEffectFeedback(HitEffect)을 붙인다.
    /// 이미 있는 컴포넌트는 건드리지 않고, 비어 있는 effect 칸만 채운다.
    /// </summary>
    public static class AddEnemyHitFeedbackTool
    {
        private const string PrefabFolder = "Assets/00_Members/_JHY/Prefabs";
        private const string HitEffectPath = "Assets/00_Members/_KTH/Data/Pool/HitEffect.asset";
        private const string RendererChildName = "Renderer";

        [MenuItem("Tools/KTH/Add Enemy Hit Feedback")]
        public static void Run()
        {
            var hitEffect = AssetDatabase.LoadAssetAtPath<PoolItemSO>(HitEffectPath);
            if (hitEffect == null)
            {
                Debug.LogError($"[AddEnemyHitFeedback] HitEffect를 찾을 수 없습니다: {HitEffectPath}");
                return;
            }

            var changed = new List<string>();
            var skipped = new List<string>();
            var failed = new List<string>();

            foreach (string guid in AssetDatabase.FindAssets("t:Prefab Enemy", new[] { PrefabFolder }))
            {
                string path = AssetDatabase.GUIDToAssetPath(guid);
                string fileName = System.IO.Path.GetFileNameWithoutExtension(path);
                if (!fileName.StartsWith("Enemy")) continue; // Player 등 제외

                GameObject root = PrefabUtility.LoadPrefabContents(path);
                try
                {
                    Transform child = root.transform.Find(RendererChildName);
                    if (child == null)
                    {
                        failed.Add($"{fileName} (자식 '{RendererChildName}' 없음)");
                        continue;
                    }

                    bool dirty = false;

                    if (child.GetComponent<FeedbackPlayer>() == null)
                    {
                        child.gameObject.AddComponent<FeedbackPlayer>();
                        dirty = true;
                    }

                    var pef = child.GetComponent<PlayEffectFeedback>();
                    if (pef == null)
                    {
                        pef = child.gameObject.AddComponent<PlayEffectFeedback>();
                        dirty = true;
                    }

                    var so = new SerializedObject(pef);
                    SerializedProperty effectProp = so.FindProperty("effect");
                    if (effectProp.objectReferenceValue == null)
                    {
                        effectProp.objectReferenceValue = hitEffect;
                        so.ApplyModifiedPropertiesWithoutUndo();
                        dirty = true;
                    }

                    if (dirty)
                    {
                        PrefabUtility.SaveAsPrefabAsset(root, path);
                        changed.Add(fileName);
                    }
                    else
                    {
                        skipped.Add(fileName);
                    }
                }
                finally
                {
                    PrefabUtility.UnloadPrefabContents(root);
                }
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[AddEnemyHitFeedback] 수정 {changed.Count}개: {string.Join(", ", changed)}\n" +
                      $"이미 있어서 건너뜀 {skipped.Count}개: {string.Join(", ", skipped)}\n" +
                      $"실패 {failed.Count}개: {string.Join(", ", failed)}");
        }
    }
}
