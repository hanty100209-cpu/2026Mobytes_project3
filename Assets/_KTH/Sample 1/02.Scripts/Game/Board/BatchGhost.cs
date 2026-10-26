using UnityEngine;
using UnityEngine.InputSystem;

namespace _KTH.Sample_1._02.Scripts.Game.Board
{
    public class BatchGhost : MonoBehaviour
    {
        public LayerMask whatIsTile;
        private Camera _mainCam;
        private SpriteRenderer _spriteRenderer;

        private void Awake()
        {
            _mainCam = Camera.main;
            _spriteRenderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            var mousePos = _mainCam.ScreenToWorldPoint(Mouse.current.position.ReadValue());
            mousePos.z = 0;

            var col = Physics2D.OverlapPoint(mousePos, whatIsTile);

            if (col != null && col.TryGetComponent(out Tile tile))
            {
                if (tile.HasTower) _spriteRenderer.color = new Color(1, 0, 0, 0.5f);
                else _spriteRenderer.color = new Color(1, 1, 1, 0.5f);
                transform.position = tile.transform.position;
            }
        }

        public void SetGhost(Sprite sprite)
        {
            _spriteRenderer.sprite = sprite;
        }
    }
}