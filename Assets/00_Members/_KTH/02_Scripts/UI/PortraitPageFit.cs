using UnityEngine;

namespace _00_Members._KTH._02_Scripts.UI
{
    [ExecuteAlways]
    public sealed class PortraitPageFit : MonoBehaviour
    {
        [SerializeField] private RectTransform content;
        private const float ReferencePageAspect = 1080f / 2265.5322f;

        internal static float GetFittedWidth(Vector2 available) =>
            Mathf.Min(available.x, available.y * ReferencePageAspect);

        private void OnEnable() => Fit();

        private void OnRectTransformDimensionsChange() => Fit();

        private void Fit()
        {
            if (content == null || transform is not RectTransform page) return;

            var available = page.rect.size;
            var design = content.rect.size;
            if (available.x <= 0f || available.y <= 0f || design.x <= 0f || design.y <= 0f)
                return;

            float pageWidth = GetFittedWidth(available);
            float scale = Mathf.Min(pageWidth / design.x, available.y / design.y);
            content.localScale = new Vector3(scale, scale, 1f);
        }
    }
}
