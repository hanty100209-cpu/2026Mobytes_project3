using System;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

internal static class ApplyProfileArtwork
{
    private const string AssetFolder = "Assets/00_Members/_KTH/04_ProfileUI";
    private static readonly Color32 Cyan = new(0, 209, 224, 255);
    private static readonly Color32 Idle = new(30, 68, 115, 255);

    [MenuItem("Tools/Apply Approved Profile Artwork")]
    private static void Apply()
    {
        var scene = SceneManager.GetActiveScene();
        if (scene.name != "Main 1" || EditorApplication.isPlayingOrWillChangePlaymode)
            return;
        var profile = scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<Transform>(true))
            .Single(item => item.name == "Popup_Profile");
        var shell = (RectTransform)profile.Find("Popup");
        var settings = shell.Find("SettingsContent");
        var info = shell.Find("InfoContent");
        var tabs = shell.Find("Tabs");
        var header = shell.Find("Header");
        Directory.CreateDirectory(AssetFolder);

        var outer = SpriteAsset("ProfileFrame", 144, 176, 6, "#103057", "#60F4FF", "#13213A");
        var section = SpriteAsset("ProfileSection", 128, 128, 4, "#101F3D", "#4C799D", "#0C1A32");
        var plaque = SpriteAsset("ProfileHeader", 104, 28, 6, "#12264B", "#72A8DD", "#142947");
        var tab = SpriteAsset("ProfileTab", 64, 24, 4, "#FFFFFF", "#FFFFFF", "#AEBFD2");
        var rowSprite = SpriteAsset("ProfileRow", 104, 24, 4, "#122947", "#537E9D", "#132540");
        var actionSprite = SpriteAsset("ProfileAction", 72, 25, 4, "#234F80", "#83C4F5", "#122B49");
        var portraitSprite = SpriteAsset("ProfilePortrait", 56, 56, 6, "#142D50", "#71F4FF", "#0B1D34");
        var red = SpriteAsset("ProfileClose", 24, 24, 4, "#D94A4C", "#FF9695", "#6C1927");

        Undo.RegisterFullObjectHierarchyUndo(profile.gameObject, "Apply approved profile design");
        shell.anchorMin = new Vector2(.035f, .5f);
        shell.anchorMax = new Vector2(.965f, .5f);
        shell.sizeDelta = new Vector2(0, 1660);
        shell.anchoredPosition = Vector2.zero;
        Skin(shell, outer);
        Place(header, .17f, .86f, .83f, 1.025f);
        Skin(header, plaque);
        StretchText(header.Find("Text_Title").GetComponent<TMP_Text>(), 90, 56);
        Place(shell.Find("Button_Close"), .895f, .90f, .976f, .982f);
        Skin(shell.Find("Button_Close"), red);
        Place(tabs, .057f, .765f, .943f, .86f);
        Skin(tabs.Find("InfoTab"), tab, Cyan);
        Skin(tabs.Find("SettingsTab"), tab, Idle);

        Place(info, .029f, .026f, .971f, .77f);
        Place(settings, .029f, .026f, .971f, .77f);
        Skin(info, section);
        Skin(settings, section);

        var portrait = info.Find("Portrait");
        Place(portrait, .315f, .515f, .685f, .895f);
        Skin(portrait, portraitSprite);
        Place(portrait.Find("Avatar"), -.72f, -.72f, 1.72f, 1.72f);
        Place(info.Find("Nickname"), .10f, .38f, .90f, .50f);
        StretchText(info.Find("Nickname").GetComponent<TMP_Text>(), 76, 44);
        var id = info.Find("UserIdRow");
        Place(id, .038f, .16f, .962f, .325f);
        Skin(id, rowSprite);
        Skin(id.Find("CopyButton"), actionSprite);
        id.Find("CopyButton").GetComponent<Image>().color = Cyan;

        var audio = settings.Find("Group_Left");
        var layout = audio.GetComponent<LayoutGroup>();
        if (layout != null) layout.enabled = false;
        Place(audio, .037f, .392f, .963f, .957f);
        var rows = audio.Cast<Transform>().Where(item => item.name == "List").ToArray();
        for (int index = 0; index < rows.Length; index++)
        {
            var row = rows[index];
            float top = 1 - index * .25f;
            Place(row, 0, top - .222f, 1, top);
            Skin(row, rowSprite);
            Place(row.Find("Icon"), .036f, .15f, .138f, .85f);
            row.Find("Icon").GetComponent<Image>().preserveAspect = true;
            var text = row.GetComponentInChildren<TMP_Text>(true);
            Place(text.transform, .185f, 0, .425f, 1);
            text.alignment = TextAlignmentOptions.MidlineLeft;
            StretchText(text, 62, 40);
            var toggle = row.GetComponentInChildren<Toggle>(true);
            if (toggle != null)
                Place(toggle.transform, .82f, .23f, .96f, .77f);
            var slider = row.GetComponentInChildren<Slider>(true);
            if (slider != null)
                Place(slider.transform, .45f, .27f, .96f, .73f);
        }
        foreach (Transform child in audio)
            if (child.name != "List") child.gameObject.SetActive(false);

        var actions = settings.Find("Group_Right");
        var buttons = actions.GetComponentsInChildren<Button>(true);
        Place(actions, .037f, .047f, .963f, .352f);
        var names = new[] { "Button_Language", "Button_Support", "Button_About", "Button_Rate" };
        for (int index = 0; index < names.Length; index++)
        {
            var button = buttons.Single(item => item.name == names[index]);
            button.transform.SetParent(actions, false);
            float left = index % 2 == 0 ? 0 : .515f;
            float bottom = index < 2 ? .535f : 0;
            Place(button.transform, left, bottom, left + .485f, bottom + .465f);
            Skin(button.transform, actionSprite);
            var text = button.GetComponentInChildren<TMP_Text>(true);
            Place(text.transform, .08f, .05f, .92f, .95f);
            text.alignment = TextAlignmentOptions.Center;
            StretchText(text, 61, 38);
            if (button.transform.Find("Flag") is Transform flag)
                flag.gameObject.SetActive(false);
        }
        actions.GetComponent<LayoutGroup>().enabled = false;
        foreach (Transform child in actions)
            if (!names.Contains(child.name)) child.gameObject.SetActive(false);

        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene))
            throw new InvalidOperationException("Cannot save Main 1.");
        Debug.Log("Approved profile artwork applied.");
    }

    private static void StretchText(TMP_Text text, float max, float min)
    {
        text.enableAutoSizing = true;
        text.fontSizeMin = min;
        text.fontSizeMax = max;
    }

    private static void Place(Transform transform, float left, float bottom, float right, float top)
    {
        var rect = (RectTransform)transform;
        rect.anchorMin = new Vector2(left, bottom);
        rect.anchorMax = new Vector2(right, top);
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }

    private static void Skin(Transform transform, Sprite sprite, Color? tint = null)
    {
        var image = transform.GetComponent<Image>();
        if (image == null)
        {
            image = Undo.AddComponent<Image>(transform.gameObject);
            image.raycastTarget = false;
        }
        image.sprite = sprite;
        image.type = Image.Type.Sliced;
        image.color = tint ?? Color.white;
    }

    private static Sprite SpriteAsset(string name, int width, int height, int corner, string fill, string rim, string shadow)
    {
        string path = $"{AssetFolder}/{name}.png";
        ColorUtility.TryParseHtmlString(fill, out var face);
        ColorUtility.TryParseHtmlString(rim, out var edge);
        ColorUtility.TryParseHtmlString(shadow, out var dark);
        var texture = new Texture2D(width, height, TextureFormat.RGBA32, false);
        var pixels = new Color32[width * height];
        for (int y = 0; y < height; y++)
        for (int x = 0; x < width; x++)
        {
            int horizontal = Math.Min(x, width - x - 1);
            int vertical = Math.Min(y, height - y - 1);
            int distance = Math.Min(Math.Min(horizontal, vertical), horizontal + vertical - corner);
            if (distance < 0) continue;
            Color color = distance switch
            {
                0 => dark,
                1 => y >= 3 ? edge : Color.Lerp(edge, dark, .55f),
                2 => Color.Lerp(edge, face, .48f),
                _ => Color.Lerp(face, dark, y < 4 ? .4f : 0)
            };
            pixels[y * width + x] = color;
        }
        texture.SetPixels32(pixels);
        texture.Apply();
        File.WriteAllBytes(path, texture.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(texture);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceSynchronousImport);
        var importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spriteImportMode = SpriteImportMode.Single;
        importer.spriteBorder = Vector4.one * (corner + 4);
        importer.spritePixelsPerUnit = 12.5f;
        importer.filterMode = FilterMode.Point;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.mipmapEnabled = false;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }
}

