using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_Scripts
{
    public class BatchGhost : MonoBehaviour
    {
        private Camera _mainCam;
        private SpriteRenderer _spriteRenderer;
        public LayerMask whatIsTile;

        private void Awake()
        {
            _mainCam = Camera.main;
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        public void SetGhost(Sprite sprite)
        {
            _spriteRenderer.sprite = sprite;
        }

        private void Update()
        {
            var mousePos = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;
            
            Collider2D col = Physics2D.OverlapPoint(mousePos, whatIsTile);

            if (col != null && col.TryGetComponent(out Tile tile))
            {
                if (tile.HasTower) _spriteRenderer.color = new Color(1, 0, 0, 0.5f);
                else _spriteRenderer.color = new Color(1, 1, 1, 0.5f);
                transform.position = tile.transform.position;
            }
        }
    }
}