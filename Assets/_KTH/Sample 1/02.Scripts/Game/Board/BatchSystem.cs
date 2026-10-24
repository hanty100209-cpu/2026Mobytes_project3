using _KTH.Sample_1._02.Scripts.Game.Combat.Towers;
using UnityEngine;

namespace _KTH.Sample_1._02.Scripts.Game.Board
{
    public class BatchSystem : MonoBehaviour
    {
        public Tower tower;
        public LayerMask whatIsTile;
        public static BatchSystem Instance { get; private set; }

        public PlayerInputR InputCompo { get; private set; }
        public TileDetector Detector { get; private set; }
        public TowerSpawner TowerSpawner { get; private set; }

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else
                Destroy(gameObject);
            InputCompo = GetComponent<PlayerInputR>();
            Detector = GetComponentInChildren<TileDetector>();
            TowerSpawner = GetComponentInChildren<TowerSpawner>();

            Detector.Initialize(TowerSpawner, whatIsTile);
            TowerSpawner.SetTower(tower);
        }

        private void OnEnable()
        {
            InputCompo.OnClick += HandleClick;
        }

        private void OnDisable()
        {
            InputCompo.OnClick -= HandleClick;
        }

        private void HandleClick()
        {
            Detector.Detect();
        }
    }
}