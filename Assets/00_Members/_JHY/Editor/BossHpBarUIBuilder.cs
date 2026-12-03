#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _JHY.EditorTools
{
    /// <summary>
    /// 열려 있는 씬의 BossWarningRoot 아래에 상단 보스 체력바(BossHpBar)를 만들고 BossHpBarUI를 연결한다.
    /// BossWarningRoot 바깥은 수정하지 않는다. (Ctrl+Z로 되돌리기 가능)
    /// 메뉴: Tools/JHY/Build Boss HP Bar UI
    /// </summary>
    public static class BossHpBarUIBuilder
    {
        private const string RootName = "BossWarningRoot";
        private const string BarName = "BossHpBar";
        private const string AssetDir = "Assets/00_Members/_JHY/UI/BossHpBar";
        private const string FramePath = AssetDir + "/BossHp_Frame.png";
        private const string FillPath = AssetDir + "/BossHp_Fill.png";
        private const string MaterialPath = AssetDir + "/BossHp_Text.mat";

        // 웨이브 배너가 세로로 긴 화면(2400)에서 위에서 약 368까지 내려오므로 그 아래
        private const float TopOffset = 390f;
        private const float SideMargin = 40f;
        private const float FrameHeight = 120f;   // 글로우 20 포함
        private const float InnerInset = 26f;     // 글로우 20 + 테두리 6
        private const float FontSize = 44f;

        private static readonly Color FillColor = new Color32(0xFF, 0x20, 0x20, 0xFF);
        private static readonly Color DelayColor = new Color32(0xFF, 0xE1, 0xAA, 0xFF);

        [MenuItem("Tools/JHY/Build Boss HP Bar UI")]
        public static void Build()
        {
            GameObject root = FindInOpenScenes(RootName);
            if (root == null)
            {
                EditorUtility.DisplayDialog("Boss HP Bar", $"열려 있는 씬에서 '{RootName}'를 찾지 못했어요.", "확인");
                return;
            }

            Transform existing = root.transform.Find(BarName);
            if (existing != null && !EditorUtility.DisplayDialog("Boss HP Bar",
                    $"'{RootName}/{BarName}'가 이미 있어요. 지우고 다시 만들까요?\n(Ctrl+Z로 되돌릴 수 있어요)", "다시 만들기", "취소"))
            {
                return;
            }

            Sprite frame = PrepareSprite(FramePath, new Vector4(60, 59, 60, 59));
            Sprite fillSprite = PrepareSprite(FillPath, new Vector4(34, 0, 34, 0));
            if (frame == null || fillSprite == null)
            {
                EditorUtility.DisplayDialog("Boss HP Bar", $"스프라이트를 불러오지 못했어요.\n{AssetDir} 폴더를 확인해 주세요.", "확인");
                return;
            }

            TMP_FontAsset font = FindFont();
            if (font == null)
            {
                EditorUtility.DisplayDialog("Boss HP Bar", "숫자를 표시할 TMP 폰트 에셋을 찾지 못했어요.", "확인");
                return;
            }

            Undo.SetCurrentGroupName("Build Boss HP Bar UI");
            int undoGroup = Undo.GetCurrentGroup();

            if (existing != null)
            {
                Undo.DestroyObjectImmediate(existing.gameObject);
            }

            // BossHpBar: 화면 위쪽에 가로로 길게
            RectTransform bar = CreateRect(BarName, root.transform);
            bar.anchorMin = new Vector2(0f, 1f);
            bar.anchorMax = new Vector2(1f, 1f);
            bar.pivot = new Vector2(0.5f, 1f);
            bar.offsetMin = new Vector2(SideMargin, -TopOffset - FrameHeight);
            bar.offsetMax = new Vector2(-SideMargin, -TopOffset);
            CanvasGroup group = Undo.AddComponent<CanvasGroup>(bar.gameObject);
            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            // 프레임 (어두운 트랙 + 빨간 글로우)
            RectTransform frameRect = CreateRect("Frame", bar);
            Stretch(frameRect, 0f);
            Image frameImage = AddImage(frameRect, frame, Color.white);
            frameImage.type = Image.Type.Sliced;

            // 채움 영역
            RectTransform fillArea = CreateRect("FillArea", bar);
            Stretch(fillArea, InnerInset);

            RectTransform fillDelay = CreateRect("FillDelay", fillArea);
            Stretch(fillDelay, 0f);
            AddImage(fillDelay, fillSprite, DelayColor).type = Image.Type.Sliced;

            RectTransform fill = CreateRect("Fill", fillArea);
            Stretch(fill, 0f);
            AddImage(fill, fillSprite, FillColor).type = Image.Type.Sliced;

            // 체력 텍스트
            RectTransform textRect = CreateRect("HpText", bar);
            Stretch(textRect, InnerInset);
            TextMeshProUGUI hpText = Undo.AddComponent<TextMeshProUGUI>(textRect.gameObject);
            hpText.font = font;
            hpText.fontSharedMaterial = GetOrCreateTextMaterial(font);
            hpText.text = "100000 / 100000";
            hpText.fontSize = FontSize;
            hpText.enableAutoSizing = false;
            hpText.alignment = TextAlignmentOptions.Center;
            hpText.textWrappingMode = TextWrappingModes.NoWrap;
            hpText.color = Color.white;
            hpText.raycastTarget = false;

            bar.gameObject.SetActive(false);

            WireScript(root, group, fill, fillDelay, hpText);

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(root.scene);
            Selection.activeGameObject = bar.gameObject;
            Debug.Log($"[BossHpBarUIBuilder] '{RootName}/{BarName}' 생성 완료 (폰트: {font.name}). 씬을 저장해 주세요.");
        }

        private static void WireScript(GameObject root, CanvasGroup group, RectTransform fill, RectTransform fillDelay, TMP_Text hpText)
        {
            BossHpBarUI ui = root.GetComponent<BossHpBarUI>();
            if (ui == null)
            {
                ui = Undo.AddComponent<BossHpBarUI>(root);
            }

            SerializedObject so = new SerializedObject(ui);
            so.FindProperty("barGroup").objectReferenceValue = group;
            so.FindProperty("fill").objectReferenceValue = fill;
            so.FindProperty("fillDelay").objectReferenceValue = fillDelay;
            so.FindProperty("hpText").objectReferenceValue = hpText;
            so.ApplyModifiedProperties();
        }

        private static Material GetOrCreateTextMaterial(TMP_FontAsset font)
        {
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            bool isNew = mat == null;
            if (isNew)
            {
                mat = new Material(font.material) { name = "BossHp_Text" };
            }
            else
            {
                mat.shader = font.material.shader;
                mat.CopyPropertiesFromMaterial(font.material);
                mat.shaderKeywords = font.material.shaderKeywords;
            }

            mat.SetColor(ShaderUtilities.ID_OutlineColor, new Color32(0x2A, 0x00, 0x00, 0xFF));
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.2f);
            mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            mat.SetColor(ShaderUtilities.ID_UnderlayColor, new Color(0f, 0f, 0f, 0.6f));
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.4f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.2f);
            mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0.3f);

            if (isNew)
            {
                AssetDatabase.CreateAsset(mat, MaterialPath);
            }
            else
            {
                EditorUtility.SetDirty(mat);
            }

            AssetDatabase.SaveAssetIfDirty(mat);
            return mat;
        }

        // ───────── 유틸 ─────────

        private static TMP_FontAsset FindFont()
        {
            // 보스 경고 텍스트와 같은 폰트를 우선 사용
            TMP_Text warning = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .FirstOrDefault(t => t.name == "WarningText" && t.font != null);
            if (warning != null) return warning.font;

            return Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Select(t => t.font)
                .FirstOrDefault(f => f != null && f.HasCharacters("0123456789/", out _, false, true));
        }

        private static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rect, float inset)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = new Vector2(inset, inset);
            rect.offsetMax = new Vector2(-inset, -inset);
        }

        private static Image AddImage(RectTransform rect, Sprite sprite, Color color)
        {
            Image image = Undo.AddComponent<Image>(rect.gameObject);
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Sprite PrepareSprite(string path, Vector4 border)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);

            bool changed = importer.textureType != TextureImporterType.Sprite
                           || importer.spriteImportMode != SpriteImportMode.Single
                           || importer.spriteBorder != border
                           || importer.mipmapEnabled
                           || !importer.alphaIsTransparency
                           || settings.spriteMeshType != SpriteMeshType.FullRect;

            if (changed)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.spriteBorder = border;
                importer.wrapMode = TextureWrapMode.Clamp;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.filterMode = FilterMode.Bilinear;
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = SpriteMeshType.FullRect;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static GameObject FindInOpenScenes(string name)
        {
            for (int i = 0; i < SceneManager.sceneCount; i++)
            {
                Scene scene = SceneManager.GetSceneAt(i);
                if (!scene.isLoaded) continue;
                foreach (GameObject go in scene.GetRootGameObjects())
                {
                    Transform found = FindDeep(go.transform, name);
                    if (found != null) return found.gameObject;
                }
            }

            return null;
        }

        private static Transform FindDeep(Transform t, string name)
        {
            if (t.name == name) return t;
            foreach (Transform child in t)
            {
                Transform found = FindDeep(child, name);
                if (found != null) return found;
            }

            return null;
        }
    }
}
#endif
