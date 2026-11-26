using System;
using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib.Effect;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEditor;
using UnityEngine;
using Object = UnityEngine.Object;

namespace _KTH._02_Scripts.EditorTools
{
    /// <summary>
    /// 메뉴 Tools > KTH > Generate Combat Effects 를 누르면
    /// 머티리얼 / 이펙트 프리팹(SlashEffect, HitEffect) / PoolItemSO 를 만들고 PoolingList에 등록한다.
    /// 다시 눌러도 머티리얼(튜닝값)은 덮어쓰지 않고, 프리팹만 새로 만든다.
    /// </summary>
    public static class CombatEffectGenerator
    {
        private const string MatFolder = "Assets/00_Members/_KTH/ShaderAndMaterial/Effects";
        private const string PrefabFolder = "Assets/00_Members/_KTH/03_Prefabs/Effects";
        private const string PoolFolder = "Assets/00_Members/_KTH/Data/Pool";
        private const int UnitSortingLayerId = -1060336127; // Unit 프리팹 Visual과 같은 Sorting Layer
        private const int EffectSortingOrder = 20;

        [MenuItem("Tools/KTH/Generate Combat Effects")]
        public static void Generate()
        {
            EnsureFolder(MatFolder);
            EnsureFolder(PrefabFolder);
            EnsureFolder(PoolFolder);

            Material slashMat = GetOrCreateMaterial("KTH/Effects/Slash", "M_Slash");
            Material hitMat = GetOrCreateMaterial("KTH/Effects/HitBurst", "M_HitBurst");
            Material sparkMat = GetOrCreateMaterial("KTH/Effects/HitSpark", "M_HitSpark");
            if (slashMat == null || hitMat == null || sparkMat == null) return;

            PoolItemSO slashItem = BuildEffect("SlashEffect", 5, go => SetupSlash(go, slashMat));
            PoolItemSO hitItem = BuildEffect("HitEffect", 10, go => SetupHit(go, hitMat, sparkMat));

            RegisterToPoolingList(slashItem, hitItem);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[CombatEffectGenerator] 완료: {PrefabFolder}/SlashEffect.prefab, HitEffect.prefab");
        }

        /// <summary>방패 밀치기 이펙트만 생성한다(기존 Slash/Hit 프리팹은 건드리지 않음).</summary>
        [MenuItem("Tools/KTH/Generate Shield Bash Effect")]
        public static void GenerateShieldBash()
        {
            EnsureFolder(MatFolder);
            EnsureFolder(PrefabFolder);
            EnsureFolder(PoolFolder);

            Material bashMat = GetOrCreateMaterial("KTH/Effects/ShieldBash", "M_ShieldBash");
            Material dustMat = GetOrCreateMaterial("KTH/Effects/HitSpark", "M_HitSpark");
            if (bashMat == null || dustMat == null) return;

            PoolItemSO item = BuildEffect("ShieldBashEffect", 5, go => SetupShieldBash(go, bashMat, dustMat));
            RegisterToPoolingList(item);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log($"[CombatEffectGenerator] 완료: {PrefabFolder}/ShieldBashEffect.prefab");
        }

        // ---------- Shield Bash ----------
        private static void SetupShieldBash(GameObject go, Material bashMat, Material dustMat)
        {
            const float size = 3f;
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.38f;
            main.startLifetime = 0.35f;
            main.startSpeed = 0f;
            main.startSize = size;
            main.startColor = Color.white;
            main.maxParticles = 1;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)1) });

            // 셰이더의 원점(Origin X = -0.75)이 트랜스폼 위치에 오도록 파티클을 앞(+X)으로 0.375 * size 만큼 옮겨서 생성한다.
            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = true;
            shape.shapeType = ParticleSystemShapeType.Sphere;
            shape.radius = 0.0001f;
            shape.position = new Vector3(0.375f * size, 0f, 0f);

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.alignment = ParticleSystemRenderSpace.Local;
            r.sharedMaterial = bashMat;
            SetAgeStreams(r);
            SetSorting(r, EffectSortingOrder);

            // 자식: 앞으로 튀어나가는 먼지/파편
            GameObject dustGo = new GameObject("PushDust");
            dustGo.transform.SetParent(go.transform, false);
            ParticleSystem dust = dustGo.AddComponent<ParticleSystem>();
            dust.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule dMain = dust.main;
            dMain.playOnAwake = false;
            dMain.loop = false;
            dMain.duration = 0.38f;
            dMain.startLifetime = new ParticleSystem.MinMaxCurve(0.18f, 0.32f);
            dMain.startSpeed = new ParticleSystem.MinMaxCurve(6f, 11f);
            dMain.startSize = new ParticleSystem.MinMaxCurve(0.15f, 0.28f);
            dMain.startColor = new Color(1f, 0.9f, 0.65f, 1f);
            dMain.maxParticles = 16;
            dMain.simulationSpace = ParticleSystemSimulationSpace.Local;
            dMain.scalingMode = ParticleSystemScalingMode.Hierarchy;

            ParticleSystem.EmissionModule dEmission = dust.emission;
            dEmission.rateOverTime = 0f;
            dEmission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)6, (short)9) });

            // +X 쪽 부채꼴(±30도)로만 방출
            ParticleSystem.ShapeModule dShape = dust.shape;
            dShape.enabled = true;
            dShape.shapeType = ParticleSystemShapeType.Circle;
            dShape.radius = 0.1f;
            dShape.arc = 60f;
            dShape.rotation = new Vector3(0f, 0f, -30f);

            ParticleSystem.SizeOverLifetimeModule dSize = dust.sizeOverLifetime;
            dSize.enabled = true;
            dSize.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            ParticleSystem.ColorOverLifetimeModule dColor = dust.colorOverLifetime;
            dColor.enabled = true;
            Gradient fade = new Gradient();
            fade.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            dColor.color = new ParticleSystem.MinMaxGradient(fade);

            ParticleSystem.LimitVelocityOverLifetimeModule dLimit = dust.limitVelocityOverLifetime;
            dLimit.enabled = true;
            dLimit.limit = 1.5f;
            dLimit.dampen = 0.25f; // 밀려나가다 멈추는 느낌

            ParticleSystemRenderer dr = dustGo.GetComponent<ParticleSystemRenderer>();
            dr.renderMode = ParticleSystemRenderMode.Stretch;
            dr.velocityScale = 0.05f;
            dr.lengthScale = 1.2f;
            dr.sharedMaterial = dustMat;
            SetSorting(dr, EffectSortingOrder + 1);
        }

        // ---------- Slash ----------
        private static void SetupSlash(GameObject go, Material mat)
        {
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.28f;
            main.startLifetime = 0.28f;
            main.startSpeed = 0f;
            main.startSize = 2.6f;
            main.startColor = Color.white;
            main.maxParticles = 1;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)1) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = false;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.alignment = ParticleSystemRenderSpace.Local; // 트랜스폼 회전/반전을 따라가도록
            r.sharedMaterial = mat;
            SetAgeStreams(r);
            SetSorting(r, EffectSortingOrder);
        }

        // ---------- Hit ----------
        private static void SetupHit(GameObject go, Material burstMat, Material sparkMat)
        {
            // 루트: 섬광 + 링 + 십자
            ParticleSystem ps = go.AddComponent<ParticleSystem>();
            ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule main = ps.main;
            main.playOnAwake = false;
            main.loop = false;
            main.duration = 0.35f;
            main.startLifetime = 0.3f;
            main.startSpeed = 0f;
            main.startSize = 1.8f;
            main.startRotation = new ParticleSystem.MinMaxCurve(0f, Mathf.PI * 0.5f);
            main.startColor = Color.white;
            main.maxParticles = 1;
            main.simulationSpace = ParticleSystemSimulationSpace.Local;
            main.scalingMode = ParticleSystemScalingMode.Hierarchy;

            ParticleSystem.EmissionModule emission = ps.emission;
            emission.rateOverTime = 0f;
            emission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)1) });

            ParticleSystem.ShapeModule shape = ps.shape;
            shape.enabled = false;

            ParticleSystemRenderer r = go.GetComponent<ParticleSystemRenderer>();
            r.renderMode = ParticleSystemRenderMode.Billboard;
            r.sharedMaterial = burstMat;
            SetAgeStreams(r);
            SetSorting(r, EffectSortingOrder + 1);

            // 자식: 불똥
            GameObject sparksGo = new GameObject("Sparks");
            sparksGo.transform.SetParent(go.transform, false);
            ParticleSystem sparks = sparksGo.AddComponent<ParticleSystem>();
            sparks.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

            ParticleSystem.MainModule sMain = sparks.main;
            sMain.playOnAwake = false;
            sMain.loop = false;
            sMain.duration = 0.35f;
            sMain.startLifetime = new ParticleSystem.MinMaxCurve(0.15f, 0.3f);
            sMain.startSpeed = new ParticleSystem.MinMaxCurve(5f, 9f);
            sMain.startSize = new ParticleSystem.MinMaxCurve(0.12f, 0.22f);
            sMain.startColor = Color.white;
            sMain.maxParticles = 16;
            sMain.simulationSpace = ParticleSystemSimulationSpace.Local;
            sMain.scalingMode = ParticleSystemScalingMode.Hierarchy;

            ParticleSystem.EmissionModule sEmission = sparks.emission;
            sEmission.rateOverTime = 0f;
            sEmission.SetBursts(new[] { new ParticleSystem.Burst(0f, (short)6, (short)10) });

            ParticleSystem.ShapeModule sShape = sparks.shape;
            sShape.enabled = true;
            sShape.shapeType = ParticleSystemShapeType.Circle;
            sShape.radius = 0.05f;

            ParticleSystem.SizeOverLifetimeModule sizeOverLife = sparks.sizeOverLifetime;
            sizeOverLife.enabled = true;
            sizeOverLife.size = new ParticleSystem.MinMaxCurve(1f, AnimationCurve.Linear(0f, 1f, 1f, 0f));

            ParticleSystem.ColorOverLifetimeModule colorOverLife = sparks.colorOverLifetime;
            colorOverLife.enabled = true;
            Gradient fadeOut = new Gradient();
            fadeOut.SetKeys(
                new[] { new GradientColorKey(Color.white, 0f), new GradientColorKey(Color.white, 1f) },
                new[] { new GradientAlphaKey(1f, 0f), new GradientAlphaKey(0f, 1f) });
            colorOverLife.color = new ParticleSystem.MinMaxGradient(fadeOut);

            ParticleSystemRenderer sr = sparksGo.GetComponent<ParticleSystemRenderer>();
            sr.renderMode = ParticleSystemRenderMode.Stretch;
            sr.velocityScale = 0.06f;
            sr.lengthScale = 1.5f;
            sr.sharedMaterial = sparkMat;
            SetSorting(sr, EffectSortingOrder + 2);
        }

        // ---------- 공통 ----------
        private static PoolItemSO BuildEffect(string effectName, int poolCount, Action<GameObject> setup)
        {
            string itemPath = $"{PoolFolder}/{effectName}.asset";
            PoolItemSO item = AssetDatabase.LoadAssetAtPath<PoolItemSO>(itemPath);
            if (item == null)
            {
                item = ScriptableObject.CreateInstance<PoolItemSO>();
                AssetDatabase.CreateAsset(item, itemPath);
            }
            item.ItemName = effectName;
            item.Count = poolCount;

            GameObject go = new GameObject(effectName);
            try
            {
                setup(go);

                EffectPlayer player = go.AddComponent<EffectPlayer>();
                SerializedObject so = new SerializedObject(player);
                so.FindProperty("<Item>k__BackingField").objectReferenceValue = item;
                so.ApplyModifiedPropertiesWithoutUndo();

                GameObject prefab = PrefabUtility.SaveAsPrefabAsset(go, $"{PrefabFolder}/{effectName}.prefab");
                item.Prefab = prefab;
                EditorUtility.SetDirty(item);
            }
            finally
            {
                Object.DestroyImmediate(go);
            }
            return item;
        }

        private static void SetAgeStreams(ParticleSystemRenderer r)
        {
            // 셰이더가 TEXCOORD0.z(AgePercent)로 진행도를 읽는다.
            r.SetActiveVertexStreams(new List<ParticleSystemVertexStream>
            {
                ParticleSystemVertexStream.Position,
                ParticleSystemVertexStream.Color,
                ParticleSystemVertexStream.UV,
                ParticleSystemVertexStream.AgePercent
            });
        }

        private static void SetSorting(Renderer r, int order)
        {
            if (SortingLayer.IsValid(UnitSortingLayerId))
                r.sortingLayerID = UnitSortingLayerId;
            r.sortingOrder = order;
        }

        private static Material GetOrCreateMaterial(string shaderName, string matName)
        {
            string path = $"{MatFolder}/{matName}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (mat != null) return mat;

            Shader shader = Shader.Find(shaderName);
            if (shader == null)
            {
                Debug.LogError($"[CombatEffectGenerator] 셰이더 '{shaderName}'를 찾을 수 없습니다. 컴파일 에러를 확인하세요.");
                return null;
            }
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, path);
            return mat;
        }

        private static void RegisterToPoolingList(params PoolItemSO[] items)
        {
            string[] guids = AssetDatabase.FindAssets("t:PoolingListSO");
            if (guids.Length != 1)
            {
                Debug.LogWarning($"[CombatEffectGenerator] PoolingListSO가 {guids.Length}개라 자동 등록하지 않았습니다. 사용하는 PoolingList에 SlashEffect/HitEffect를 직접 추가하세요.");
                return;
            }

            PoolingListSO list = AssetDatabase.LoadAssetAtPath<PoolingListSO>(AssetDatabase.GUIDToAssetPath(guids[0]));
            list.list ??= new List<PoolItemSO>();
            foreach (PoolItemSO item in items)
                if (!list.list.Contains(item))
                    list.list.Add(item);
            EditorUtility.SetDirty(list);
        }

        private static void EnsureFolder(string path)
        {
            if (AssetDatabase.IsValidFolder(path)) return;
            int slash = path.LastIndexOf('/');
            string parent = path.Substring(0, slash);
            EnsureFolder(parent);
            AssetDatabase.CreateFolder(parent, path.Substring(slash + 1));
        }
    }
}
