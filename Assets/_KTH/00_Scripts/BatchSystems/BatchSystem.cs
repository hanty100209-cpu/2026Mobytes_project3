using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace _00_Scripts
{
    public class BatchSystem : MonoBehaviour
    {
        public static BatchSystem Instance { get; private set; }
        
        public Tower tower;
        public LayerMask whatIsTile;
        
        public PlayerInputR InputCompo { get; private set; }
        public TileDetector Detector { get; private set; }
        public TowerSpawner TowerSpawner { get; private set; }

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
            {
                Destroy(gameObject);
            }
            InputCompo = GetComponent<PlayerInputR>();
            Detector = GetComponentInChildren<TileDetector>();
            TowerSpawner = GetComponentInChildren<TowerSpawner>();
            
            Detector.Initialize(TowerSpawner, whatIsTile);
            TowerSpawner.SetTower(tower);
        }

        private void OnEnable() => InputCompo.OnClick += HandleClick;
        private void OnDisable() => InputCompo.OnClick -= HandleClick;
        private void HandleClick() => Detector.Detect();
    }
}