using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.CoreLib.Pool;
using _00_Members._KTH._02_Scripts.UI;
using _00_Members._KTH._02_Scripts.Units;
using _KTH._02_Scripts.CoreLib.Pool;
using csiimnida.CSILib.SoundManager.RunTime;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace _KTH._02_Scripts.Byproduct
{
    public class ByProductPickUp : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IPoolable
    {
        [SerializeField] private int amount = 1;
        [SerializeField] private PoolItemSO poolItem;
        [SerializeField] private Sprite bossSprite;
        [SerializeField, Min(0f)] private float collectRadius = 0.4f;

        public static event System.Action<Unit> Absorbed;
        public PoolItemSO Item => poolItem;
        public GameObject GameObject => gameObject;

        private readonly List<ByProductPickUp> collected = new();
        private readonly List<RaycastHit2D> hits = new();
        private ContactFilter2D filter;
        private Vector3 startPos;
        private Vector2 previousPoint;
        private bool claimed;
        private int? dragPointer;
        private int totalAmount;
        private Unit outlinedUnit;
        private SpriteRenderer pickupRenderer;
        private Sprite normalSprite;
        private TextMeshPro countText;

        private void Awake()
        {
            pickupRenderer = GetComponent<SpriteRenderer>();
            normalSprite = pickupRenderer.sprite;
            filter.SetLayerMask(1 << gameObject.layer);
            filter.useTriggers = true;
        }

        public void Init(int count, bool isBoss = false)
        {
            amount = count;
            pickupRenderer.sprite = isBoss && bossSprite != null ? bossSprite : normalSprite;
        }

        public void OnBeginDrag(PointerEventData eventData)
        {
            if (SkillSelectMode_HTY.BlocksUnitInput) return;
            if (claimed || eventData.button != PointerEventData.InputButton.Left) return;
            if (!BattleDragLock.TryAcquire(this)) return;

            startPos = transform.position;
            previousPoint = startPos;
            dragPointer = eventData.pointerId;
            Collect(this);
        }

        public void OnDrag(PointerEventData eventData)
        {
            if (dragPointer != eventData.pointerId) return;

            Vector2 point = WorldPoint(eventData);
            SweepTo(point);
            transform.position = new Vector3(point.x, point.y, startPos.z);

            Unit target = FindTarget(eventData, point);
            if (outlinedUnit == target) return;
            ClearOutline();
            outlinedUnit = target;
            outlinedUnit?.RendererCompo?.SetOutlineAlpha(1f);
        }

        private Vector2 WorldPoint(PointerEventData eventData)
        {
            if (eventData.pressEventCamera != null)
                return eventData.pressEventCamera.ScreenToWorldPoint(eventData.position);
            return Utility_HTY.Instance._pointerPos;
        }

        private void SweepTo(Vector2 point)
        {
            Vector2 delta = point - previousPoint;
            float distance = delta.magnitude;
            if (distance == 0f) return;

            Physics2D.CircleCast(previousPoint, collectRadius, delta / distance, filter, hits, distance);
            foreach (var hit in hits)
            {
                if (hit.collider.TryGetComponent(out ByProductPickUp pickup) && !pickup.claimed)
                    Collect(pickup);
            }
            previousPoint = point;
        }

        private void Collect(ByProductPickUp pickup)
        {
            pickup.claimed = true;
            collected.Add(pickup);
            totalAmount += pickup.amount;
            if (pickup != this)
                pickup.pickupRenderer.enabled = false;

            if (countText == null)
            {
                var label = new GameObject("DragCount", typeof(RectTransform));
                label.transform.SetParent(transform, false);
                label.transform.localPosition = new Vector3(0f, 1.3f, 0f);
                countText = label.AddComponent<TextMeshPro>();
                countText.rectTransform.sizeDelta = new Vector2(7f, 2f);
                countText.fontSize = 12f;
                countText.alignment = TextAlignmentOptions.Center;
                countText.sortingLayerID = pickupRenderer.sortingLayerID;
                countText.sortingOrder = pickupRenderer.sortingOrder + 1;
            }
            countText.enabled = true;
            countText.SetText("x{0}", totalAmount);
        }

        public void OnEndDrag(PointerEventData eventData)
        {
            if (dragPointer != eventData.pointerId) return;

            Vector2 point = WorldPoint(eventData);
            Unit target = FindTarget(eventData, point);
            if (target == null)
            {
                ResetItem();
                return;
            }

            SweepTo(point);
            int previousStage = target.BuffInfo.Stage;
            int absorbed = target.AbsorbByproduct(totalAmount);
            if (absorbed == 0)
            {
                ResetItem();
                return;
            }
            int newStage = target.BuffInfo.Stage;

            int fullPickups = 0;
            while (fullPickups < collected.Count && absorbed > 0)
            {
                ByProductPickUp pickup = collected[fullPickups];
                if (absorbed < pickup.amount)
                {
                    pickup.amount -= absorbed;
                    break;
                }

                absorbed -= pickup.amount;
                fullPickups++;
            }

            var pool = PoolManager.Instance;
            for (int i = 1; i < fullPickups; i++)
                pool.Push(collected[i]);
            collected.RemoveRange(0, fullPickups);
            ResetItem();
            if (fullPickups > 0)
                pool.Push(this);

            Absorbed?.Invoke(target);
            int reachedStage = newStage > previousStage ? newStage : 0;
            SoundManager.Instance?.PlaySound(reachedStage > 0 ? "ByproductStageUp" : "ByproductAbsorb");
            target.RendererCompo?.PlayByproductAbsorb(point, reachedStage);
            FindAnyObjectByType<UnitBuffInfoUI>()?.RefreshIfShowing(target);
        }

        private Unit FindTarget(PointerEventData eventData, Vector2 point)
        {
            if (eventData.pointerCurrentRaycast.module is GraphicRaycaster) return null;
            foreach (var hit in Physics2D.OverlapPointAll(point))
            {
                if (hit.transform.root.TryGetComponent(out Unit unit) && unit.Data != null)
                    return unit.CanAbsorbByproduct ? unit : null;
            }
            return null;
        }

        public void ResetItem()
        {
            if (dragPointer.HasValue)
            {
                BattleDragLock.Release(this);
                transform.position = startPos;
            }

            foreach (var pickup in collected)
            {
                if (pickup == null) continue;
                pickup.claimed = false;
                pickup.pickupRenderer.enabled = true;
            }
            collected.Clear();
            totalAmount = 0;
            dragPointer = null;
            claimed = false;
            pickupRenderer.enabled = true;
            if (countText != null) countText.enabled = false;
            ClearOutline();
        }

        private void OnDisable() => ResetItem();

        private void OnApplicationFocus(bool hasFocus)
        {
            if (!hasFocus && dragPointer.HasValue) ResetItem();
        }

        private void OnApplicationPause(bool paused)
        {
            if (paused && dragPointer.HasValue) ResetItem();
        }

        private void ClearOutline()
        {
            if (outlinedUnit != null)
                outlinedUnit.RendererCompo?.SetOutlineAlpha(0f);
            outlinedUnit = null;
        }
    }
}
