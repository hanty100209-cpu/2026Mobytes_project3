using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public sealed class QuestListScreenFit : MonoBehaviour
{
    [SerializeField, Min(0.01f)] private float maximumScale = 1.3f;
    [SerializeField] private Vector2 preferredPosition;
    [SerializeField, Range(0f, 0.45f)] private float marginFraction = 0.04f;

    private void OnEnable() => Fit();

    private void OnRectTransformDimensionsChange()
    {
        if (isActiveAndEnabled)
            Fit();
    }

    private void Fit()
    {
        var row = (RectTransform)transform;
        if (row.parent is not RectTransform parent || parent.rect.width <= 0f || parent.rect.height <= 0f)
            return;

        // Bounds in row-local space also include children that extend past the row.
        Bounds bounds = RectTransformUtility.CalculateRelativeRectTransformBounds(row, row);
        float usableFraction = 1f - 2f * marginFraction;
        Vector2 available = parent.rect.size * usableFraction;
        float scale = Mathf.Min(maximumScale, Mathf.Min(
            available.x / Mathf.Max(1f, bounds.size.x),
            available.y / Mathf.Max(1f, bounds.size.y)));

        Vector2 half = available * 0.5f;
        // The row is anchored to the center of QuestUI.
        row.anchoredPosition = new Vector2(
            Mathf.Clamp(preferredPosition.x, -half.x - bounds.min.x * scale, half.x - bounds.max.x * scale),
            Mathf.Clamp(preferredPosition.y, -half.y - bounds.min.y * scale, half.y - bounds.max.y * scale));
        row.localScale = new Vector3(scale, scale, 1f);
    }
}
