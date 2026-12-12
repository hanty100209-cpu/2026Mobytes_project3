using System.Collections.Generic;
using _JHY.Scripts;
using _KTH._02_Scripts.Shop;
using csiimnida.CSILib.SoundManager.RunTime;
using UnityEngine;

namespace _KTH._02_Scripts.ShopItems
{
    public class LightningItem : DragItem
    {
        private const int LightningDamage = 50;
        
        [SerializeField] private ParticleSystem lightningPrefab;

        private TileHighlights_HTY highlighter;
        private TileMap_HTY tileMap;
        private Vector2Int dropCell;
        private bool hasDropCell;

        private ShopItemListSO inventory;
        private ShopItemData data;
        private BattleItemUI slot;

        public void Init(TileHighlights_HTY sceneHighlighter, ShopItemListSO items, ShopItemData item, BattleItemUI itemSlot)
        {
            inventory = items;
            data = item;
            slot = itemSlot;
            highlighter = sceneHighlighter;
            tileMap = sceneHighlighter.GetComponent<TileMap_HTY>();
        }

        private void OnEnable()
        {
            Dragged += ShowPreview;
            Dropped += OnDrop;
        }

        private void OnDisable()
        {
            Dragged -= ShowPreview;
            Dropped -= OnDrop;
            highlighter?.ClearItemHighlight();
            hasDropCell = false;
        }

        private void ShowPreview(Vector2 worldPos)
        {
            if (tileMap != null && inventory.CanBuy(data))
                highlighter.ShowItemHighlight(tileMap.WorldToCell(worldPos));
        }

        private void OnDrop(Vector2 worldPos)
        {
            if (tileMap == null)
                return;
            
            highlighter.ClearItemHighlight();
            dropCell = tileMap.WorldToCell(worldPos);
            hasDropCell = true;
        }

        public override void Apply()
        {
            if (!hasDropCell) return;
            
            hasDropCell = false;
            if (!inventory.CanBuy(data) || DroppedOnUI || !tileMap.Has2X2Area(dropCell) || lightningPrefab == null)
                return;
            
            slot.Init(data, inventory.SubtractCount(data));
            Vector3 first = tileMap.CellToWord(dropCell);
            Vector3 last = tileMap.CellToWord(dropCell + Vector2Int.one);
            Vector3 center = (first + last) * 0.5f;
            Vector2 areaSize = new Vector2(
                Mathf.Abs(last.x - first.x) * 2f,
                Mathf.Abs(last.y - first.y) * 2f);
            
            var damagedEnemies = new HashSet<JHY_HealthModule>();
            foreach (var hit in Physics2D.OverlapBoxAll(center, areaSize, 0f))
            {
                var health = hit.GetComponentInParent<JHY_HealthModule>();
                if (health == null || health.IsDead || !damagedEnemies.Add(health))
                    continue;
                health.GetDamage(gameObject, LightningDamage);
            }
            
            var effect = Instantiate(lightningPrefab, (first + last) * 0.5f, Quaternion.identity);
            var settings = effect.main;
            settings.stopAction = ParticleSystemStopAction.Destroy;
            effect.Play();
            SoundManager.Instance?.PlaySound("LightningStrike");
        }
    }
}
