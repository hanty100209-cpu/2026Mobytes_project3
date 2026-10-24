using _KTH.Sample_2._01_Scripts.Buildings;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts
{
    public class BuildingGhost : MonoBehaviour
    {
        private Camera _mainCam;
        private SpriteRenderer _renderer;

        private void Awake()
        {
            _renderer = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            transform.position = Utils.GetMouseWorldPos();
        }

        private void Hide()
        {
            _renderer.enabled = false;
        }

        private void Show(BuildingTypeSO buildingType)
        {
            _renderer.sprite = buildingType.sprite;
            _renderer.enabled = true;
        }

        public void PreviewBuilding(BuildingTypeSO _buildingType)
        {
            if (_buildingType == null) Hide();
            else Show(_buildingType);
        }
    }
}