using _00_Members._KTH._02_Scripts.Units;
using UnityEngine;
using UnityEngine.EventSystems;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _KTH._02_Scripts.CoreLib.Pool;
using UnityEngine.UI;
using _00_Members._KTH._02_Scripts.UI;

namespace _KTH._02_Scripts.Byproduct
{
    public class ByProductPickUp : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPoolable
    {
        [SerializeField] private int amount = 1;
        [SerializeField] private PoolItemSO poolItem;
        [SerializeField] private Sprite bossSprite;

        public PoolItemSO Item => poolItem;
        public GameObject GameObject => gameObject;

        private Vector3 startPos;
        private bool dragging;
        private Unit outlinedUnit;
        private SpriteRenderer pickupRenderer;
        private Sprite normalSprite;

        private void Awake()
        {
            pickupRenderer = GetComponent<SpriteRenderer>();
            normalSprite = pickupRenderer.sprite;
        }

        public void Init(int count, bool isBoss = false)
        {
            amount = count;
            pickupRenderer.sprite = isBoss && bossSprite != null ? bossSprite : normalSprite;
        }

        public void ResetItem()
        {
            dragging = false;
            ClearOutline();
        }
        
        public void OnBeginDrag(PointerEventData eventData)
        {
            if (eventData.button != PointerEventData.InputButton.Left) return;
            startPos = transform.position;
            dragging = true;
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            Vector2 point = Utility_HTY.Instance._pointerPos;
            transform.position = new Vector3(point.x, point.y, startPos.z);

            Unit target = FindTarget(eventData);
            if (outlinedUnit == target) return;
            ClearOutline();
            outlinedUnit = target;
            outlinedUnit?.RendererCompo?.SetOutlineAlpha(1f);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (!dragging) return;

            dragging = false;
            ClearOutline();
            transform.position = startPos;

            var unit = FindTarget(eventData);
            if (unit == null) return;

            unit.AbsorbByproduct(amount);
            FindAnyObjectByType<UnitBuffInfoUI>()?.RefreshIfShowing(unit);
            Debug.Log($"{unit.Data.Name}가 {amount} 만큼 흡수");
            PoolManager.Instance.Push(this);
        }

        private Unit FindTarget(PointerEventData eventData)
        {
            if (eventData.pointerCurrentRaycast.module is GraphicRaycaster) return null;

            foreach (var hit in Physics2D.OverlapPointAll(Utility_HTY.Instance._pointerPos))
            {
                if (hit.transform.root.TryGetComponent(out Unit unit) && unit.Data != null)
                    return unit;
            }

            return null;
        }

        private void OnDisable() => ResetItem();

        private void ClearOutline()
        {
            if (outlinedUnit != null) outlinedUnit.RendererCompo?.SetOutlineAlpha(0f);
            outlinedUnit = null;
        }
    }
}
