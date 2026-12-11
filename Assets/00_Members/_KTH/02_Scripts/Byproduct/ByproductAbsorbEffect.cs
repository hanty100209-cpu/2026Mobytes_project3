using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace _KTH._02_Scripts.Byproduct
{
    public sealed class ByproductAbsorbEffect : MonoBehaviour
    {
        private const float ContactTime = 0.3f;
        private const float EffectScale = 0.55f;
        private const float EffectHeightOffset = -0.06f;
        private const float SpiralTrailLength = 0.35f;
        private const float LabelStartTime = 0.76f;
        private const float LabelEndTime = 1.55f;
        private const float LabelRiseDistance = 0.04f;
        private static readonly int AbsorbOutline = Shader.PropertyToID("_AbsorbOutline");
        private static readonly Color AbsorbColor = new Color32(105, 245, 214, 255);
        private static readonly Color LevelColor = new Color32(255, 208, 120, 255);
        private static Material material;

        [SerializeField] private TextMeshPro stageLabel;

        private MaterialPropertyBlock properties;
        private Layer back;
        private Layer front;
        private SpriteRenderer sprite;
        private Vector2 incomingOffset;
        private Vector2 labelStartPosition;
        private Quaternion labelStartRotation;
        private bool labelAnimating;
        private float startedAt;
        private int stage;

        public void Play(SpriteRenderer target, MaterialPropertyBlock outlineProperties,
            Vector2 dropPoint, int newStage)
        {
            gameObject.SetActive(true);
            if (material == null)
                material = Resources.Load<Material>("ByproductAbsorb");
            if (material == null) return;

            back ??= new Layer(transform, "Absorption (back)");
            front ??= new Layer(transform, "Absorption (front)");
            sprite = target;
            properties = outlineProperties;
            stage = newStage;
            startedAt = Time.time;
            PositionLayers();
            incomingOffset = front.Renderer.transform.InverseTransformPoint(dropPoint);
            if (stageLabel != null && stage > 0)
            {
                stageLabel.sortingLayerID = sprite.sortingLayerID;
                stageLabel.sortingOrder = sprite.sortingOrder + 2;
                stageLabel.SetText(L10n.Get("absorb_stage", "흡수 {0}단계", stage));
            }

            HideStageLabel();
            enabled = true;
        }

        private void LateUpdate()
        {
            float elapsed = Time.time - startedAt;
            if (sprite == null || elapsed >= (stage > 0 ? 1.81f : 1.51f))
            {
                enabled = false;
                return;
            }

            PositionLayers();
            Draw(elapsed);
        }

        private void PositionLayers()
        {
            Bounds bounds = sprite.bounds;
            float size = Mathf.Max(0.1f, Mathf.Max(bounds.size.x, bounds.size.y));
            Vector3 center = bounds.center + Vector3.up * (size * EffectHeightOffset);
            back.Place(sprite, center, size * EffectScale, -1);
            front.Place(sprite, center, size * EffectScale, 1);
        }

        private void Draw(float time)
        {
            Color color = stage > 0 ? LevelColor : AbsorbColor;
            back.Clear();
            front.Clear();
            if (time < ContactTime)
                DrawIncoming(time, color);
            DrawSpiral(time, color);
            back.Upload();
            front.Upload();

            float age = time - ContactTime;
            color.a = age < 0f ? 0f : Mathf.Clamp01(1f - age / (stage > 0 ? 0.55f : 0.3f));
            SetFlash(color);

            if (stageLabel == null) return;
            if (stage == 0 || time < LabelStartTime || time >= LabelEndTime)
            {
                HideStageLabel();
                return;
            }

            if (!labelAnimating)
            {
                labelStartPosition = stageLabel.rectTransform.anchoredPosition;
                labelStartRotation = stageLabel.rectTransform.localRotation;
                labelAnimating = true;
                stageLabel.enabled = true;
            }

            float remaining = 1f - Mathf.InverseLerp(LabelStartTime, LabelEndTime, time);
            float rise = 1f - remaining * remaining;
            stageLabel.rectTransform.anchoredPosition = labelStartPosition + Vector2.up * (LabelRiseDistance * rise);
            stageLabel.rectTransform.rotation = labelStartRotation;
            color.a = Mathf.Min(Mathf.Clamp01((time - LabelStartTime) / 0.18f),
                Mathf.Clamp01((LabelEndTime - time) / 0.25f));
            stageLabel.color = color;
        }

        private void HideStageLabel()
        {
            if (stageLabel == null) return;

            if (labelAnimating)
            {
                stageLabel.rectTransform.anchoredPosition = labelStartPosition;
                stageLabel.rectTransform.localRotation = labelStartRotation;
            }
            labelAnimating = false;
            stageLabel.enabled = false;
        }

        private void DrawIncoming(float time, Color color)
        {
            for (int i = 0; i < 4; i++)
            {
                float progress = Mathf.InverseLerp(i * 0.023f, ContactTime, time);
                float bend = Mathf.Sin(progress * Mathf.PI);
                Vector2 offset = new Vector2((i - 1.5f) * 0.21f, -0.16f);
                Vector2 point = (incomingOffset + offset) * (1f - progress * progress);
                point += new Vector2(offset.x, 0.28f + i * 0.04f) * bend;
                color.a = 0.72f * Mathf.SmoothStep(0f, 1f, progress * 6f);
                front.Spark(point, Mathf.Lerp(0.05f, 0.018f, progress), color);
            }
        }

        private void DrawSpiral(float time, Color color)
        {
            float phase = (time - 0.19f) / (stage > 0 ? 1.4f : 1.14f);
            if (phase <= 0f || phase >= 1f) return;

            float head = phase * (1f + SpiralTrailLength);
            float first = Mathf.Max(0f, head - SpiralTrailLength);
            float last = Mathf.Min(1f, head);
            float fade = Mathf.Clamp01(Mathf.Min(phase * 18f, (1f - phase) * 10f));
            for (int strand = 0; strand < 2; strand++)
            {
                Vector2 previous = SpiralPoint(first, strand, out _);
                for (int i = 1; i <= 72; i++)
                {
                    float t = Mathf.Lerp(first, last, i / 72f);
                    Vector2 point = SpiralPoint(t, strand, out float depth);
                    color.a = fade * Mathf.SmoothStep(0f, 1f, (t - first) * 8f);
                    if (depth < 0f) color.a *= 0.52f;
                    Layer layer = depth >= 0f ? front : back;
                    layer.Ribbon(previous, point, strand == 0 ? 0.039f : 0.03f, color);
                    previous = point;
                }

                for (int i = 0; i < 23; i++)
                {
                    float birth = (i + 0.4f) / 24f;
                    float age = (head - birth) / 0.23f;
                    if (age < 0f || age >= 1f) continue;

                    Vector2 point = SpiralPoint(Mathf.Min(1f, birth + 0.075f * age), strand, out float depth);
                    point += new Vector2(Mathf.Cos(i * 2.399f + strand) * 0.09f, 0.09f + i % 6 * 0.012f) * age;
                    color.a = fade * (1f - age) * (depth >= 0f ? 0.9f : 0.44f);
                    Layer layer = depth >= 0f ? front : back;
                    layer.Spark(point, Mathf.Lerp(0.026f, 0.009f, age), color);
                }
            }
        }

        private Vector2 SpiralPoint(float height, int strand, out float depth)
        {
            float angle = height * 2f * Mathf.PI * (stage > 0 ? 3.1f : 2.5f) + 0.35f + strand * Mathf.PI;
            depth = Mathf.Sin(angle);
            float radius = 0.32f + 0.04f * Mathf.Sin(height * Mathf.PI);
            return new Vector2(Mathf.Cos(angle) * radius, -0.34f + 0.82f * height - 0.075f * depth);
        }

        private void SetFlash(Color color)
        {
            if (sprite == null || properties == null) return;

            sprite.GetPropertyBlock(properties);
            properties.SetColor(AbsorbOutline, color);
            sprite.SetPropertyBlock(properties);
        }

        private void OnDisable()
        {
            SetFlash(Color.clear);
            back?.Mesh.Clear();
            front?.Mesh.Clear();
            HideStageLabel();
            enabled = false;
        }

        private void OnDestroy()
        {
            if (back != null) Destroy(back.Mesh);
            if (front != null) Destroy(front.Mesh);
        }

        private static void SetWorldScale(Transform target, float size)
        {
            target.localScale = Vector3.one;
            Vector3 scale = target.lossyScale;
            target.localScale = new Vector3(size / scale.x, size / scale.y, 1f / scale.z);
        }

        private sealed class Layer
        {
            private readonly List<Vector3> vertices = new(384);
            private readonly List<Vector2> uv = new(384);
            private readonly List<Color> colors = new(384);
            private readonly List<int> indices = new(576);
            public readonly Mesh Mesh = new();
            public readonly MeshRenderer Renderer;

            public Layer(Transform parent, string name)
            {
                var layer = new GameObject(name, typeof(MeshFilter), typeof(MeshRenderer));
                layer.layer = parent.gameObject.layer;
                layer.transform.SetParent(parent, false);
                Mesh.name = name;
                Mesh.MarkDynamic();
                layer.GetComponent<MeshFilter>().sharedMesh = Mesh;
                Renderer = layer.GetComponent<MeshRenderer>();
                Renderer.sharedMaterial = material;
            }

            public void Place(SpriteRenderer sprite, Vector3 center, float size, int order)
            {
                Transform layer = Renderer.transform;
                layer.SetPositionAndRotation(center, Quaternion.identity);
                SetWorldScale(layer, size);
                Renderer.sortingLayerID = sprite.sortingLayerID;
                Renderer.sortingOrder = sprite.sortingOrder + order;
            }

            public void Ribbon(Vector2 a, Vector2 b, float width, Color color)
            {
                Vector2 normal = Vector2.Perpendicular(b - a).normalized * width;
                Quad(a - normal, a + normal, b + normal, b - normal, color, -1f);
            }

            public void Spark(Vector2 point, float radius, Color color)
            {
                Vector2 x = Vector2.right * radius;
                Vector2 y = Vector2.up * radius;
                Quad(point - x - y, point + x - y, point + x + y, point - x + y, color, 0f);
            }

            private void Quad(Vector2 a, Vector2 b, Vector2 c, Vector2 d, Color color, float uvBottom)
            {
                int index = vertices.Count;
                vertices.Add(a);
                vertices.Add(b);
                vertices.Add(c);
                vertices.Add(d);
                uv.Add(new Vector2(0f, uvBottom));
                uv.Add(new Vector2(1f, uvBottom));
                uv.Add(new Vector2(1f, uvBottom < 0f ? -1f : 1f));
                uv.Add(new Vector2(0f, uvBottom < 0f ? -1f : 1f));
                for (int i = 0; i < 4; i++) colors.Add(color);
                indices.Add(index);
                indices.Add(index + 1);
                indices.Add(index + 2);
                indices.Add(index);
                indices.Add(index + 2);
                indices.Add(index + 3);
            }

            public void Clear()
            {
                vertices.Clear();
                uv.Clear();
                colors.Clear();
                indices.Clear();
            }

            public void Upload()
            {
                Mesh.Clear();
                if (vertices.Count == 0) return;
                Mesh.SetVertices(vertices);
                Mesh.SetUVs(0, uv);
                Mesh.SetColors(colors);
                Mesh.SetTriangles(indices, 0);
            }
        }
    }
}
