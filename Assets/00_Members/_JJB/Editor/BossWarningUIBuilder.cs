#if UNITY_EDITOR
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace _00_Members._JJB.EditorTools
{
    /// <summary>
    /// 열려 있는 씬의 BossWarningRoot 아래에 "보스 출현" 경고 UI를 생성한다.
    /// BossWarningRoot 이외의 오브젝트는 수정하지 않는다. (Ctrl+Z로 되돌리기 가능)
    /// 메뉴: Tools/JJB/Build Boss Warning UI
    /// </summary>
    public static class BossWarningUIBuilder
    {
        private const string RootName = "BossWarningRoot";
        private const string PanelName = "BossWarningPanel";
        private const string AssetDir = "Assets/00_Members/_JJB/UI/BossWarning";
        private const string BorderPath = AssetDir + "/BossWarning_Border.png";
        private const string StripePath = AssetDir + "/BossWarning_Stripe.png";
        private const string IconPath = AssetDir + "/BossWarning_Icon.png";
        private const string MaterialPath = AssetDir + "/BossWarning_Text.mat";
        private const string Message = "보스 출현";

        // 미리보기(338x601 CSS px)를 1080x1920 기준으로 환산: x 1080/338 ≈ 3.195
        private const float BandHeight = 396f;     // 124px
        private const float StripeHeight = 51f;    // 16px
        private const float LineHeight = 6f;       // 2px
        private const float LineInset = 57.5f;     // top/bottom: 18px
        private const float FontSize = 172f;       // 54px
        private const float IconGap = 45f;         // gap 14px
        private static readonly Vector2 IconSize = new Vector2(128f, 115f); // 40x36px

        private static readonly Color BandColor = new Color32(40, 0, 0, 209);          // rgba(40,0,0,.82)
        private static readonly Color LineColor = new Color32(0xFF, 0x4D, 0x4D, 0xFF); // #ff4d4d
        private static readonly Color TextColor = new Color32(0xFF, 0xE3, 0xE3, 0xFF); // #ffe3e3

        [MenuItem("Tools/JJB/Build Boss Warning UI")]
        public static void Build()
        {
            GameObject root = FindInOpenScenes(RootName);
            if (root == null)
            {
                EditorUtility.DisplayDialog("Boss Warning UI", $"열려 있는 씬에서 '{RootName}'를 찾지 못했어요.", "확인");
                return;
            }

            Transform existingPanel = root.transform.Find(PanelName);
            bool rebuild = existingPanel != null && existingPanel.childCount > 0;
            if (rebuild && !EditorUtility.DisplayDialog("Boss Warning UI",
                    $"'{RootName}/{PanelName}' 안의 기존 UI를 지우고 미리보기 기준으로 다시 만들까요?\n(Ctrl+Z로 되돌릴 수 있어요)", "다시 만들기", "취소"))
            {
                return;
            }

            Sprite border = PrepareSprite(BorderPath, new Vector4(530, 530, 530, 530), TextureWrapMode.Clamp, SpriteMeshType.FullRect);
            Sprite stripe = PrepareSprite(StripePath, Vector4.zero, TextureWrapMode.Repeat, SpriteMeshType.FullRect);
            Sprite icon = PrepareSprite(IconPath, Vector4.zero, TextureWrapMode.Clamp, SpriteMeshType.Tight);
            if (border == null || stripe == null || icon == null)
            {
                EditorUtility.DisplayDialog("Boss Warning UI", $"스프라이트를 불러오지 못했어요.\n{AssetDir} 폴더를 확인해 주세요.", "확인");
                return;
            }

            TMP_FontAsset font = FindKoreanFont();
            if (font == null)
            {
                EditorUtility.DisplayDialog("Boss Warning UI", "'보스 출현'을 표시할 수 있는 TMP 한글 폰트 에셋을 찾지 못했어요.", "확인");
                return;
            }

            Undo.SetCurrentGroupName("Build Boss Warning UI");
            int undoGroup = Undo.GetCurrentGroup();

            if (rebuild)
            {
                for (int i = existingPanel.childCount - 1; i >= 0; i--)
                {
                    Undo.DestroyObjectImmediate(existingPanel.GetChild(i).gameObject);
                }
            }

            // Panel (CanvasGroup) : root 전체를 채움
            RectTransform panel;
            if (existingPanel != null)
            {
                // 직접 만들어 둔 빈 패널이 있으면 그대로 재사용
                if (!(existingPanel is RectTransform existingRect))
                {
                    EditorUtility.DisplayDialog("Boss Warning UI", $"'{PanelName}'에 RectTransform이 없어요.", "확인");
                    return;
                }

                panel = existingRect;
                Undo.RecordObject(panel, "Stretch " + PanelName);
                Undo.RecordObject(panel.gameObject, "Toggle " + PanelName);
            }
            else
            {
                panel = CreateRect(PanelName, root.transform);
            }

            Stretch(panel);
            CanvasGroup group = panel.GetComponent<CanvasGroup>();
            if (group == null)
            {
                group = Undo.AddComponent<CanvasGroup>(panel.gameObject);
            }
            else
            {
                Undo.RecordObject(group, "Setup CanvasGroup");
            }

            group.alpha = 0f;
            group.interactable = false;
            group.blocksRaycasts = false;

            // 화면 빨간 테두리
            RectTransform borderRect = CreateRect("ScreenBorder", panel);
            Stretch(borderRect);
            Image borderImage = AddImage(borderRect, border, Color.white);
            borderImage.type = Image.Type.Sliced;
            borderImage.fillCenter = false;
            borderImage.pixelsPerUnitMultiplier = 1f; // 미리보기 box-shadow를 1080 기준으로 구운 스프라이트

            // 가운데 띠
            RectTransform band = CreateRect("Band", panel);
            band.anchorMin = new Vector2(0f, 0.5f);
            band.anchorMax = new Vector2(1f, 0.5f);
            band.pivot = new Vector2(0.5f, 0.5f);
            band.sizeDelta = new Vector2(0f, BandHeight);
            band.anchoredPosition = Vector2.zero;
            AddImage(band, null, BandColor);

            CreateStripe("StripeTop", band, stripe, top: true);
            CreateStripe("StripeBottom", band, stripe, top: false);
            CreateLine("LineTop", band, top: true);
            CreateLine("LineBottom", band, top: false);

            float textWidth = CreateText(band, font);
            float iconX = textWidth * 0.5f + IconGap + IconSize.x * 0.5f;
            CreateIcon("WarningIconL", band, icon, -iconX);
            CreateIcon("WarningIconR", band, icon, iconX);

            if (panel.GetComponent<Graphic>() != null)
            {
                Debug.LogWarning($"[BossWarningUIBuilder] '{PanelName}'에 Image/Text가 붙어 있어요. 화면을 가린다면 그 컴포넌트를 지워 주세요.");
            }

            panel.gameObject.SetActive(false);

            WireWarningScript(root, group);

            Undo.CollapseUndoOperations(undoGroup);
            EditorSceneManager.MarkSceneDirty(root.scene);
            Selection.activeGameObject = panel.gameObject;

            Debug.Log($"[BossWarningUIBuilder] '{RootName}/{PanelName}' 생성 완료 (폰트: {font.name}). 씬을 저장해 주세요.");
        }

        // ───────── 요소 생성 ─────────

        private static void CreateStripe(string name, RectTransform band, Sprite sprite, bool top)
        {
            RectTransform rect = CreateRect(name, band);
            rect.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rect.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rect.pivot = new Vector2(0.5f, top ? 1f : 0f);
            rect.sizeDelta = new Vector2(0f, StripeHeight);
            rect.anchoredPosition = Vector2.zero;
            Image image = AddImage(rect, sprite, Color.white);
            image.type = Image.Type.Tiled;
        }

        private static void CreateLine(string name, RectTransform band, bool top)
        {
            RectTransform rect = CreateRect(name, band);
            rect.anchorMin = new Vector2(0f, top ? 1f : 0f);
            rect.anchorMax = new Vector2(1f, top ? 1f : 0f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(0f, LineHeight);
            float y = LineInset + LineHeight * 0.5f;
            rect.anchoredPosition = new Vector2(0f, top ? -y : y);
            AddImage(rect, null, LineColor);
        }

        private static void CreateIcon(string name, RectTransform band, Sprite sprite, float x)
        {
            RectTransform rect = CreateRect(name, band);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = IconSize;
            rect.anchoredPosition = new Vector2(x, 0f);
            Image image = AddImage(rect, sprite, Color.white);
            image.preserveAspect = true;
        }

        private static float CreateText(RectTransform band, TMP_FontAsset font)
        {
            RectTransform rect = CreateRect("WarningText", band);
            rect.anchorMin = rect.anchorMax = new Vector2(0.5f, 0.5f);
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.sizeDelta = new Vector2(900f, 240f);
            rect.anchoredPosition = Vector2.zero;

            TextMeshProUGUI text = Undo.AddComponent<TextMeshProUGUI>(rect.gameObject);
            text.font = font;
            text.fontSharedMaterial = GetOrCreateTextMaterial(font);
            text.text = Message;
            text.alignment = TextAlignmentOptions.Center;
            text.textWrappingMode = TextWrappingModes.NoWrap;
            text.enableAutoSizing = false;
            text.fontSize = FontSize;
            text.fontStyle = FontStyles.Bold;
            text.characterSpacing = 3.7f; // letter-spacing 2px / 54px
            text.enableVertexGradient = false;
            text.color = TextColor;
            text.raycastTarget = false;

            float width = text.GetPreferredValues(Message).x;
            rect.sizeDelta = new Vector2(Mathf.Ceil(width) + 20f, 240f);
            return width;
        }

        private static Material GetOrCreateTextMaterial(TMP_FontAsset font)
        {
            // 폰트 기본 머티리얼은 그대로 두고, 이 전용 머티리얼에만 외곽선/글로우/그림자 적용
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
            bool isNew = mat == null;
            if (isNew)
            {
                mat = new Material(font.material) { name = "BossWarning_Text" };
            }
            else
            {
                mat.shader = font.material.shader;
                mat.CopyPropertiesFromMaterial(font.material);
                mat.shaderKeywords = font.material.shaderKeywords;
            }

            // -webkit-text-stroke 2px #c40000
            mat.SetFloat(ShaderUtilities.ID_FaceDilate, 0.2f);
            mat.SetColor(ShaderUtilities.ID_OutlineColor, new Color32(0xC4, 0x00, 0x00, 0xFF));
            mat.SetFloat(ShaderUtilities.ID_OutlineWidth, 0.25f);
            mat.SetFloat(ShaderUtilities.ID_OutlineSoftness, 0f);

            // text-shadow 0 0 10px #ff1a1a, 0 0 22px #ff0000
            mat.EnableKeyword(ShaderUtilities.Keyword_Glow);
            mat.SetColor(ShaderUtilities.ID_GlowColor, new Color(1f, 0.06f, 0.06f, 1f));
            mat.SetFloat(ShaderUtilities.ID_GlowOffset, 0f);
            mat.SetFloat(ShaderUtilities.ID_GlowInner, 0f);
            mat.SetFloat(ShaderUtilities.ID_GlowOuter, 0.75f);
            mat.SetFloat(ShaderUtilities.ID_GlowPower, 0.6f);

            // text-shadow 0 3px 0 #5a0000
            mat.EnableKeyword(ShaderUtilities.Keyword_Underlay);
            mat.SetColor(ShaderUtilities.ID_UnderlayColor, new Color32(0x5A, 0x00, 0x00, 0xFF));
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetX, 0f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayOffsetY, -0.6f);
            mat.SetFloat(ShaderUtilities.ID_UnderlayDilate, 0.45f);
            mat.SetFloat(ShaderUtilities.ID_UnderlaySoftness, 0f);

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

        private static void WireWarningScript(GameObject root, CanvasGroup group)
        {
            MonoBehaviour warning = root.GetComponents<MonoBehaviour>()
                .FirstOrDefault(m => m != null && m.GetType().Name == "BossWarningUI");
            if (warning == null)
            {
                Debug.LogWarning($"[BossWarningUIBuilder] '{RootName}'에 BossWarningUI가 없어요. 직접 붙이고 Warning Group에 {PanelName}을 연결해 주세요.");
                return;
            }

            SerializedObject so = new SerializedObject(warning);
            SerializedProperty prop = so.FindProperty("warningGroup");
            if (prop == null) return;
            prop.objectReferenceValue = group;
            so.ApplyModifiedProperties();
        }

        // ───────── 유틸 ─────────

        private static RectTransform CreateRect(string name, Transform parent)
        {
            GameObject go = new GameObject(name, typeof(RectTransform));
            go.layer = parent.gameObject.layer;
            Undo.RegisterCreatedObjectUndo(go, "Create " + name);
            go.transform.SetParent(parent, false);
            return (RectTransform)go.transform;
        }

        private static void Stretch(RectTransform rect)
        {
            rect.anchorMin = Vector2.zero;
            rect.anchorMax = Vector2.one;
            rect.pivot = new Vector2(0.5f, 0.5f);
            rect.offsetMin = Vector2.zero;
            rect.offsetMax = Vector2.zero;
        }

        private static Image AddImage(RectTransform rect, Sprite sprite, Color color)
        {
            Image image = Undo.AddComponent<Image>(rect.gameObject);
            image.sprite = sprite;
            image.color = color;
            image.raycastTarget = false;
            return image;
        }

        private static Sprite PrepareSprite(string path, Vector4 border, TextureWrapMode wrap, SpriteMeshType meshType)
        {
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer == null) return null;

            bool changed = importer.textureType != TextureImporterType.Sprite
                           || importer.spriteImportMode != SpriteImportMode.Single
                           || importer.spriteBorder != border
                           || importer.wrapMode != wrap
                           || importer.mipmapEnabled
                           || !importer.alphaIsTransparency;

            TextureImporterSettings settings = new TextureImporterSettings();
            importer.ReadTextureSettings(settings);
            if (settings.spriteMeshType != meshType) changed = true;

            if (changed)
            {
                importer.textureType = TextureImporterType.Sprite;
                importer.spriteImportMode = SpriteImportMode.Single;
                importer.spritePixelsPerUnit = 100f;
                importer.spriteBorder = border;
                importer.wrapMode = wrap;
                importer.mipmapEnabled = false;
                importer.alphaIsTransparency = true;
                importer.filterMode = FilterMode.Bilinear;
                importer.ReadTextureSettings(settings);
                settings.spriteMeshType = meshType;
                importer.SetTextureSettings(settings);
                importer.SaveAndReimport();
            }

            return AssetDatabase.LoadAssetAtPath<Sprite>(path);
        }

        private static TMP_FontAsset FindKoreanFont()
        {
            // 씬에서 이미 쓰고 있는 폰트를 먼저 확인
            TMP_FontAsset[] used = Object.FindObjectsByType<TMP_Text>(FindObjectsInactive.Include, FindObjectsSortMode.None)
                .Select(t => t.font).Where(f => f != null).Distinct().ToArray();
            foreach (TMP_FontAsset f in used)
            {
                if (SupportsMessage(f)) return f;
            }

            foreach (string guid in AssetDatabase.FindAssets("t:TMP_FontAsset"))
            {
                TMP_FontAsset f = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(AssetDatabase.GUIDToAssetPath(guid));
                if (f != null && SupportsMessage(f)) return f;
            }

            return null;
        }

        private static bool SupportsMessage(TMP_FontAsset font)
        {
            return font.HasCharacters(Message.Replace(" ", ""), out _, false, true);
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
