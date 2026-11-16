using UnityEngine;
using UnityEngine.UI;

namespace _00_Members._KTH._02_Scripts.UI
{
    public sealed class CharacterGridLayout : GridLayoutGroup
    {
        [SerializeField, Min(0.1f)] private float cellAspectRatio = 1f;
        [SerializeField, Min(0)] private int rowsToFit;

        public override void CalculateLayoutInputHorizontal()
        {
            base.CalculateLayoutInputHorizontal();

            // The parent supplies the width. A previous cell size must not prevent it from shrinking.
            float minimumWidth = padding.horizontal + spacing.x * (constraintCount - 1);
            SetLayoutInputForAxis(minimumWidth, minimumWidth, 1f, 0);
        }

        public override void SetLayoutHorizontal()
        {
            Rect availableArea = rectTransform.rect;
            float aspectRatio = Mathf.Max(0.1f, cellAspectRatio);
            float width = (availableArea.width - padding.horizontal - spacing.x * (constraintCount - 1))
                / constraintCount;

            if (rowsToFit > 0)
            {
                float height = (availableArea.height - padding.vertical - spacing.y * (rowsToFit - 1)) / rowsToFit;
                width = Mathf.Min(width, height * aspectRatio);
            }

            width = Mathf.Max(1f, width);
            cellSize = new Vector2(width, width / aspectRatio);
            base.SetLayoutHorizontal();
        }
    }
}
