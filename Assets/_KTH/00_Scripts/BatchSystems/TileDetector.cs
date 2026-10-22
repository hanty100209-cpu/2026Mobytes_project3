using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _00_Scripts
{
    public class TileDetector : MonoBehaviour
    {
        public bool canDetect;

        public BatchGhost ghost;
        private TowerSpawner _towerSpawner;
        private LayerMask _whatIsTile;
        private Camera _mainCam;
        
        private readonly List<RaycastResult> _uiHits = new();

        public void Initialize(TowerSpawner towerSpawner, LayerMask whatIsTile)
        {
            _whatIsTile = whatIsTile;
            _towerSpawner = towerSpawner;
            canDetect = false;
        }

        private void Start()
        {
            _mainCam = Camera.main;
        }

        public void Detect()
        {
            if (!canDetect) return;
            Vector2 screenPos = Mouse.current.position.ReadValue();
            if (IsPointerOverUI(screenPos)) return;
            Vector2 mousePos = _mainCam.ScreenToWorldPoint(screenPos);
            Collider2D col = Physics2D.OverlapPoint(mousePos, _whatIsTile);
            
            if (col != null)
            {
                if (!col.transform.TryGetComponent(out Tile tile)) return;
                if (!tile.HasTower) _towerSpawner.TrySpawnTower(tile);
            }

            else
            {
                canDetect = false;
                ghost.gameObject.SetActive(false);
            }
        }
        
        
        private bool IsPointerOverUI(Vector2 position)
        {
            if (EventSystem.current == null) return false;

            var pointer = new PointerEventData(EventSystem.current)
            {
                position = position
            };

            _uiHits.Clear();
            EventSystem.current.RaycastAll(pointer, _uiHits);

            return _uiHits.Exists(hit => hit.module is GraphicRaycaster);
        }
    }
}