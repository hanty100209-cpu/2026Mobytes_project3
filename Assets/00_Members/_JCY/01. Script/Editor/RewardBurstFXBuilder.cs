using Coffee.UIExtensions;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

// 광고 보상 연출(집중선 + 반짝이) UI 파티클을 만들어 주는 메뉴
// Hierarchy 에서 보상 UI 오브젝트를 선택하고 GameObject > JCY > 보상 집중선 이펙트 추가
public static class RewardBurstFXBuilder
{
    private const string Folder = "Assets/00_Members/_JCY/RewardFX";
    private const string MaterialFolder = Folder + "/Materials";
    private const string TexFolder = "Assets/GUI PRO Kit - Casual Game/ResourcesData/Particle/Texture/";
    private const string RayTexPath = "Assets/00_Members/_JCY/white-fading-triangle-vertical.png";

    private static readonly Color Gold = new Color(1f, 0.82f, 0.32f);
    private static readonly Color PaleGold = new Color(1f, 0.95f, 0.7f);

    private const float Duration = 3f; // 보상 UI가 떠 있는 시간과 맞춤

    [MenuItem("GameObject/JCY/보상 집중선 이펙트 추가", false, 10)]
    private static void Build()
    {
        var target = Selection.activeTransform;
        if (target == null || target.GetComponentInParent<Canvas>(true) == null)
        {
            EditorUtility.DisplayDialog("보상 이펙트", "Canvas 안에 있는 보상 UI 오브젝트를 먼저 선택해 주세요.", "확인");
            return;
        }

        var shader = Shader.Find("UI/Additive");
        if (shader == null)
        {
            EditorUtility.DisplayDialog("보상 이펙트", "UI/Additive 셰이더를 찾지 못했어요. (UIParticle 패키지 확인)", "확인");
            return;
        }

        var rayMat = GetMaterial("M_RewardFX_Ray", RayTexPath, shader);
        var starMat = GetMaterial("M_RewardFX_Star", TexFolder + "fx_star_white.png", shader);
        var flareMat = GetMaterial("M_RewardFX_Flare", TexFolder + "fx_star_light.png", shader);
        var glowMat = GetMaterial("M_RewardFX_Glow", TexFolder + "fx_glow.png", shader);
        if (rayMat == null || starMat == null || flareMat == null || glowMat == null) return;

        // 선택한 오브젝트가 이미지 자체면, 이펙트가 이미지 위를 덮지 않도록 빈 부모로 묶을지 물어봄
        var parent = target;
        if (target.GetComponent<Graphic>() != null &&
            EditorUtility.DisplayDialog("보상 이펙트",
                $"'{target.name}' 에 이미지가 붙어 있어서, 자식으로 넣으면 이펙트가 이미지 위에 그려져요.\n\n" +
                "빈 부모 'RewardEffectUI' 를 만들어 묶고, 이펙트를 이미지 뒤에 둘까요?\n" +
                "(그 경우 AdvTester_JCY 의 Reward Effect UI 에는 RewardEffectUI 를 넣어 주세요)",
                "부모로 묶기", "그냥 자식으로"))
        {
            parent = WrapWithParent(target);
        }

        var root = CreateEffect(parent, rayMat, starMat, flareMat, glowMat);

        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/00_Members/_JCY", "RewardFX");
        var prefabPath = AssetDatabase.GenerateUniqueAssetPath(Folder + "/RewardBurstFX.prefab");
        PrefabUtility.SaveAsPrefabAssetAndConnect(root, prefabPath, InteractionMode.UserAction);

        Selection.activeGameObject = root;
        Debug.Log($"[보상 이펙트] 생성 완료: {prefabPath}");
    }

    [MenuItem("GameObject/JCY/보상 집중선 이펙트 추가", true)]
    private static bool Validate() => Selection.activeTransform != null;

    // ───────────────────────── 구성 ─────────────────────────

    private static GameObject CreateEffect(Transform parent, Material rayMat, Material starMat, Material flareMat, Material glowMat)
    {
        var root = new GameObject("RewardBurstFX", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(root, "보상 이펙트 추가");
        var rt = (RectTransform)root.transform;
        rt.SetParent(parent, false);
        rt.anchorMin = rt.anchorMax = rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = new Vector2(100f, 100f);
        rt.SetAsFirstSibling(); // 형제 중 맨 뒤에 그려지게

        var ui = root.AddComponent<UIParticle>();
        ui.scale = 1f;          // 1 = UI 1픽셀 기준으로 크기/속도를 맞춤
        ui.raycastTarget = false;

        // 1) 뒤에서 퍼지는 빛 덩어리
        var glow = NewParticle(root.transform, "Glow", glowMat, 0);
        SetupGlow(glow);

        // 2) 천천히 도는 집중선 (금색 + 흰색)
        var raysRoot = new GameObject("RaysRoot").transform;
        raysRoot.SetParent(root.transform, false);
        SetupRays(NewParticle(raysRoot, "Rays_Gold", rayMat, 1), 40, new Vector2(18f, 30f), new Vector2(1000f, 1300f), Gold, 0.55f);
        var whiteRays = NewParticle(raysRoot, "Rays_White", rayMat, 2);
        whiteRays.transform.localRotation = Quaternion.Euler(0f, 0f, 180f / 40f); // 금색 줄기 사이에 끼워 넣기
        SetupRays(whiteRays, 40, new Vector2(8f, 14f), new Vector2(950f, 1250f), Color.white, 0.6f);

        // 3) 제자리에서 촥촥 깜빡이는 얇은 집중선
        SetupFocusLines(NewParticle(root.transform, "FocusLines", rayMat, 3));

        // 4) 터지면서 흩어지는 별
        SetupSparkles(NewParticle(root.transform, "Sparkles", starMat, 4));

        // 5) 주변에서 반짝이는 십자 빛
        SetupTwinkles(NewParticle(root.transform, "Twinkles", flareMat, 5));

        var fx = root.AddComponent<RewardBurstFX>();
        var so = new SerializedObject(fx);
        so.FindProperty("rotateTarget").objectReferenceValue = raysRoot;
        so.ApplyModifiedPropertiesWithoutUndo();

        ui.RefreshParticles();
        return root;
    }

    private static Transform WrapWithParent(Transform target)
    {
        var wrapper = new GameObject("RewardEffectUI", typeof(RectTransform));
        Undo.RegisterCreatedObjectUndo(wrapper, "보상 이펙트 부모 만들기");
        var wrt = (RectTransform)wrapper.transform;
        var trt = (RectTransform)target;

        wrt.SetParent(target.parent, false);
        wrt.SetSiblingIndex(target.GetSiblingIndex());
        wrt.anchorMin = trt.anchorMin;
        wrt.anchorMax = trt.anchorMax;
        wrt.pivot = trt.pivot;
        wrt.anchoredPosition = trt.anchoredPosition;
        wrt.sizeDelta = trt.sizeDelta;
        wrapper.SetActive(target.gameObject.activeSelf);

        Undo.SetTransformParent(target, wrt, "보상 이펙트 부모 만들기");
        trt.anchorMin = trt.anchorMax = new Vector2(0.5f, 0.5f);
        trt.anchoredPosition = Vector2.zero;
        Undo.RecordObject(target.gameObject, "보상 이펙트 부모 만들기");
        target.gameObject.SetActive(true); // 켜고 끄는 건 부모가 담당
        return wrt;
    }

    // ───────────────────────── 파티클 설정 ─────────────────────────

    private static ParticleSystem NewParticle(Transform parent, string name, Material mat, int order)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent, false);
        var ps = go.AddComponent<ParticleSystem>();

        var main = ps.main;
        main.duration = Duration;
        main.loop = false;
        main.playOnAwake = true;
        main.useUnscaledTime = true;   // 일시정지 중에도 재생
        main.simulationSpace = ParticleSystemSimulationSpace.Local;
        main.gravityModifier = 0f;
        main.startRotation = 0f;
        main.maxParticles = 300;

        var emission = ps.emission;
        emission.rateOverTime = 0f;

        var shape = ps.shape;
        shape.enabled = false;

        var renderer = go.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode = ParticleSystemRenderMode.Billboard;
        renderer.sharedMaterial = mat;
        renderer.sortingOrder = order;
        return ps;
    }

    private static void SetupGlow(ParticleSystem ps)
    {
        var main = ps.main;
        main.startLifetime = Duration;
        main.startSpeed = 0f;
        main.startSize = 760f;
        main.startColor = Gold;

        ps.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 1) });

        SetAlpha(ps, Color.white, (0f, 0f), (0.05f, 0.9f), (0.7f, 0.55f), (1f, 0f));
        SetSize(ps, new Keyframe(0f, 0.4f), new Keyframe(0.08f, 1.12f), new Keyframe(0.2f, 1f), new Keyframe(1f, 1.05f));
    }

    private static void SetupRays(ParticleSystem ps, int count, Vector2 width, Vector2 length, Color color, float peakAlpha)
    {
        var main = ps.main;
        main.startLifetime = Duration;
        main.startSpeed = 0.01f; // 방향만 정하고 거의 안 움직임
        main.startSize3D = true;
        main.startSizeX = new ParticleSystem.MinMaxCurve(width.x, width.y);
        main.startSizeY = new ParticleSystem.MinMaxCurve(length.x, length.y);
        main.startSizeZ = 1f;
        main.startColor = color;

        ps.emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)count) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.01f;
        shape.radiusThickness = 0f;
        shape.arc = 360f;
        shape.arcMode = ParticleSystemShapeMultiModeValue.BurstSpread; // 한 번에 터진 개수만큼 고르게 나눔
        shape.alignToDirection = true; // 바깥 방향으로 눕힘

        SetAlpha(ps, Color.white, (0f, 0f), (0.05f, peakAlpha), (0.75f, peakAlpha * 0.8f), (1f, 0f));
        SetSize(ps, new Keyframe(0f, 0.3f), new Keyframe(0.07f, 1.08f), new Keyframe(0.15f, 1f), new Keyframe(1f, 1.05f));
        SetupRayRenderer(ps, true);  // 가는 쪽이 가운데 → 만화 집중선
    }

    private static void SetupFocusLines(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = Duration - 0.4f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.08f, 0.16f); // 짧게 깜빡임
        main.startSpeed = 0.01f; // 제자리에서 깜빡이는 집중선
        main.startSize3D = true;
        main.startSizeX = new ParticleSystem.MinMaxCurve(6f, 14f);
        main.startSizeY = new ParticleSystem.MinMaxCurve(900f, 1300f);
        main.startSizeZ = 1f;
        main.startColor = Color.white;

        var emission = ps.emission;
        emission.rateOverTime = 90f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0f, 50) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 0.01f;
        shape.radiusThickness = 0f;
        shape.arc = 360f;
        shape.arcMode = ParticleSystemShapeMultiModeValue.Random;
        shape.alignToDirection = true;

        SetAlpha(ps, PaleGold, (0f, 0f), (0.15f, 0.9f), (1f, 0f));
        SetupRayRenderer(ps, true);  // 가는 쪽이 가운데 → 바깥으로 쏘는 집중선
    }

    private static void SetupSparkles(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = Duration - 0.5f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.7f, 1.3f);
        main.startSpeed = new ParticleSystem.MinMaxCurve(350f, 900f);
        main.startSize = new ParticleSystem.MinMaxCurve(40f, 90f);
        main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 2f);
        main.startColor = new ParticleSystem.MinMaxGradient(Gold, Color.white);

        var emission = ps.emission;
        emission.rateOverTime = 8f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0.05f, 40) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 40f;
        shape.arc = 360f;

        var limit = ps.limitVelocityOverLifetime; // 확 퍼졌다가 감속
        limit.enabled = true;
        limit.limit = 60f;
        limit.dampen = 0.12f;

        var rot = ps.rotationOverLifetime;
        rot.enabled = true;
        rot.z = new ParticleSystem.MinMaxCurve(-3f, 3f);

        SetAlpha(ps, Color.white, (0f, 1f), (0.7f, 1f), (1f, 0f));
        SetSize(ps, new Keyframe(0f, 1f), new Keyframe(1f, 0f));
    }

    private static void SetupTwinkles(ParticleSystem ps)
    {
        var main = ps.main;
        main.duration = Duration - 0.6f;
        main.startLifetime = new ParticleSystem.MinMaxCurve(0.45f, 0.75f);
        main.startSpeed = 0f;
        main.startSize = new ParticleSystem.MinMaxCurve(100f, 200f);
        main.startColor = new ParticleSystem.MinMaxGradient(PaleGold, Color.white);

        var emission = ps.emission;
        emission.rateOverTime = 6f;
        emission.SetBursts(new[] { new ParticleSystem.Burst(0.1f, 4) });

        var shape = ps.shape;
        shape.enabled = true;
        shape.shapeType = ParticleSystemShapeType.Circle;
        shape.radius = 300f;
        shape.radiusThickness = 1f; // 원 안쪽 전체에서 랜덤
        shape.arc = 360f;

        SetAlpha(ps, Color.white, (0f, 1f), (1f, 1f));
        SetSize(ps, new Keyframe(0f, 0f), new Keyframe(0.35f, 1f), new Keyframe(1f, 0f));
    }

    // flipThinInward: 삼각형의 가는 쪽을 가운데로 둘지. 어느 쪽이든 끝이 중심에서 시작하도록 pivot 이동
    private static void SetupRayRenderer(ParticleSystem ps, bool flipThinInward)
    {
        var renderer = ps.GetComponent<ParticleSystemRenderer>();
        renderer.flip = new Vector3(0f, flipThinInward ? 1f : 0f, 0f);
        renderer.pivot = new Vector3(0f, 0.5f, 0f);
    }

    // ───────────────────────── 도우미 ─────────────────────────

    // 시작색에 곱해지는 색: 흰색에서 endTint 로 변하고, 투명도는 alphaKeys 대로
    private static void SetAlpha(ParticleSystem ps, Color endTint, params (float time, float alpha)[] alphaKeys)
    {
        var col = ps.colorOverLifetime;
        col.enabled = true;
        var alphas = new GradientAlphaKey[alphaKeys.Length];
        for (var i = 0; i < alphaKeys.Length; i++) alphas[i] = new GradientAlphaKey(alphaKeys[i].alpha, alphaKeys[i].time);

        var gradient = new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(endTint, 1f) }, alphas);
        col.color = gradient;
    }

    private static void SetSize(ParticleSystem ps, params Keyframe[] keys)
    {
        var size = ps.sizeOverLifetime;
        size.enabled = true;
        size.size = new ParticleSystem.MinMaxCurve(1f, new AnimationCurve(keys));
    }

    private static Material GetMaterial(string name, string texPath, Shader shader)
    {
        var tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
        if (tex == null)
        {
            EditorUtility.DisplayDialog("보상 이펙트", $"텍스처를 찾지 못했어요:\n{texPath}", "확인");
            return null;
        }

        if (!AssetDatabase.IsValidFolder(Folder)) AssetDatabase.CreateFolder("Assets/00_Members/_JCY", "RewardFX");
        if (!AssetDatabase.IsValidFolder(MaterialFolder)) AssetDatabase.CreateFolder(Folder, "Materials");

        var path = MaterialFolder + "/" + name + ".mat";
        var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
        if (mat == null)
        {
            mat = new Material(shader) { name = name };
            AssetDatabase.CreateAsset(mat, path);
        }

        mat.shader = shader;
        mat.mainTexture = tex;
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssets();
        return mat;
    }
}
