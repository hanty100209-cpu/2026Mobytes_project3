using _00_Members._KTH._02_Scripts.Units;
using _KTH._02_Scripts.Shop;
using System.Collections.Generic;
using _KTH._02_Scripts.ShopItems;
using csiimnida.CSILib.SoundManager.RunTime;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.ShopItems.Items
{
    public class MineItem : DragItem
    {
        [SerializeField] private PlacedMine minePrefab;

        private Transform placedMines;
        private TileHighlights_HTY highlighter;
        private TileMap_HTY tileMap;
        private ShopItemListSO inventory;
        private ShopItemData data;
        private BattleItemUI slot;
        private Vector2 dropPosition;
        private bool hasDrop;
        private AgentRenderer highlightedCharacter;
        private static readonly Color HoverTint = new Color(0.66f, 1f, 0.42f);
        private readonly Dictionary<SpriteRenderer, Color> originalColors = new();

        public void Init(Transform parent, TileHighlights_HTY sceneHighlighter, ShopItemListSO items, ShopItemData item, BattleItemUI itemSlot)
        {
            placedMines = parent;
            highlighter = sceneHighlighter;
            tileMap = sceneHighlighter != null ? sceneHighlighter.GetComponent<TileMap_HTY>() : TileMap_HTY.Instance;
            inventory = items;
            data = item;
            slot = itemSlot;
        }

        private void OnEnable()
        {
            Dragged += ShowPreview;
            Dropped += SelectEnd;
        }

        private void OnDisable()
        {
            Dragged -= ShowPreview;
            Dropped -= SelectEnd;
            highlighter?.ClearItemHighlight();
            ClearCharacterHighlight();
            hasDrop = false;
        }

        private void SelectEnd(Vector2 position)
        {
            dropPosition = position;
            hasDrop = true;
            highlighter?.ClearItemHighlight();
            ClearCharacterHighlight();
        }

        private void ShowPreview(Vector2 position)
        {
            HighlightCharacter(position);
            if (highlighter == null || tileMap == null) return;

            var cell = tileMap.WorldToCell(position);
            var cellData = tileMap.GetCellData(cell);
            if (cellData == null)
            {
                highlighter.ClearItemHighlight();
                return;
            }

            highlighter.ShowMineHighlight(cell, CanPlace() && IsEmpty(cellData));
        }

        private bool CanPlace()
        {
            return minePrefab != null && placedMines != null &&
                   placedMines.childCount < 3 && inventory.CanBuy(data);
        }

        private static bool IsEmpty(TileMap_HTY.CellData cell)
        {
            return cell != null && cell.currentState == CellState.Empty && cell.mine == null;
        }

        private void HighlightCharacter(Vector2 position)
        {
            var target = FindUnitAt(position)?.Owner?.RendererCompo;

            if (target == highlightedCharacter) return;

            ClearCharacterHighlight();
            highlightedCharacter = target;
            if (highlightedCharacter == null) return;

            foreach (var sprite in highlightedCharacter.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!sprite.enabled || sprite.sprite == null) continue;

                originalColors.Add(sprite, sprite.color);
                sprite.color *= HoverTint;
            }
        }

        private void ClearCharacterHighlight()
        {
            foreach (var entry in originalColors)
            {
                if (entry.Key != null) entry.Key.color = entry.Value;
            }

            originalColors.Clear();
            highlightedCharacter = null;
        }

        public override void Apply()
        {
            if (!hasDrop) return;
            hasDrop = false;

            if (DroppedOnUI || tileMap == null || !CanPlace()) return;

            var cell = tileMap.WorldToCell(dropPosition);
            var cellData = tileMap.GetCellData(cell);
            if (!IsEmpty(cellData)) return;

            Vector3 center = tileMap.CellToWord(cell);
            Vector3 next = tileMap.CellToWord(cell + Vector2Int.one);
            var cellSize = new Vector2(Mathf.Abs(next.x - center.x), Mathf.Abs(next.y - center.y));

            var mine = Instantiate(minePrefab, center, Quaternion.identity, placedMines);
            mine.Init(cellData, cellSize);
            slot.Init(data, inventory.SubtractCount(data));
            SoundManager.Instance?.PlaySound("MineInstall");
        }
    }
}
