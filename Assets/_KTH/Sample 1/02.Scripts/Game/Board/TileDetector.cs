using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace _KTH.Sample_1._02.Scripts.Game.Board
{
    public class TileDetector : MonoBehaviour
    {
        public bool canDetect;

        public BatchGhost ghost;

        private readonly List<RaycastResult> _uiHits = new();
        private Camera _mainCam;
        private TowerSpawner _towerSpawner;
        private LayerMask _whatIsTile;

        private void Start()
        {
            _mainCam = Camera.main;
        }

        public void Initialize(TowerSpawner towerSpawner, LayerMask whatIsTile)
        {
            _whatIsTile = whatIsTile;
            _towerSpawner = towerSpawner;
            canDetect = false;
        }

        public void Detect()
        {
            if (!canDetect) return;
            var screenPos = Mouse.current.position.ReadValue();
            if (IsPointerOverUI(screenPos)) return;
            Vector2 mousePos = _mainCam.ScreenToWorldPoint(screenPos);
            var col = Physics2D.OverlapPoint(mousePos, _whatIsTile);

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