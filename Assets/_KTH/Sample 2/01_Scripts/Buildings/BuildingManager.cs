using System;
using _KTH.Sample_2._01_Scripts.Resources;
using _KTH.Sample_2._01_Scripts.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace _KTH.Sample_2._01_Scripts.Buildings
{
    public class BuildingManager : MonoBehaviour
    {
        [field: SerializeField] public Transform HQ { get; private set; }

        [SerializeField] private Tooltip _tooltip;

        public BuildingTypeListSO buildingListType;

        [SerializeField] private BuildingGhost buildingGhost;
        private BuildingTypeSO _buildingType;

        //1, 2, 3번 --> wood, stone, gold에 맞춰서 생성
        private Camera _mainCam;
        private int amount;

        private int num;
        public static BuildingManager Instance { get; private set; }

        private void Awake()
        {
            if (Instance == null)
                Instance = this;
            else Destroy(this);

            _mainCam = Camera.main;
            _buildingType = null;
        }

        private void Update()
        {
            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (CanCreateBuilding(out var msg))
                    CreateBuilding();
                else
                    _tooltip.Show(msg);
            }
        }

        private void OnDestroy()
        {
            if (SoundManager.Instance != null)
                SoundManager.Instance.PlaySound(SoundType.BuildingDestroyed);
        }

        public event Action OnBuildingChanged;

        public BuildingTypeSO GetT(int i)
        {
            return buildingListType.list[i];
        }

        public void SetActiveBuildingType(BuildingTypeSO buildingType)
        {
            _buildingType = buildingType;
            buildingGhost.PreviewBuilding(_buildingType);
            OnBuildingChanged?.Invoke();
        }


        private bool AreaIsClear(BuildingTypeSO buildingType, Vector3 position)
        {
            var boxCollider2D = buildingType.prefab.GetComponent<BoxCollider2D>();

            var collider2DArray =
                Physics2D.OverlapBoxAll(position + (Vector3)boxCollider2D.offset, boxCollider2D.size, 0);

            return collider2DArray.Length == 0;
        }

        private bool HasNearbyResource(BuildingTypeSO buildingType, Vector3 position)
        {
            var colliders =
                Physics2D.OverlapCircleAll(position, buildingType.detectRadius);

            foreach (var col in colliders)
                if (col.TryGetComponent(out ResourceNode node) &&
                    node._resourceType == buildingType.resourceType)
                    return true;

            return false;
        }

        private bool CanCreateBuilding(out string errorMsg)
        {
            if (EventSystem.current.IsPointerOverGameObject())
            {
                errorMsg = null;
                return false;
            }

            if (_buildingType == null)
            {
                errorMsg = "no select building";
                return false;
            }

            if (!AreaIsClear(_buildingType, Utils.GetMouseWorldPos()))
            {
                errorMsg = "area is not clear";
                return false;
            }

            if (!AreaIsSame(_buildingType, Utils.GetMouseWorldPos()))
            {
                errorMsg = "area is not same";
                return false;
            }

            if (!ResourceManager.Instance.CanAford(_buildingType.buildingCost))
            {
                errorMsg = "can not afford";
                return false;
            }

            if (_buildingType.canGenerate)
            {
                if (ResourceIsZero(Utils.GetMouseWorldPos()))
                {
                    errorMsg = "Resource is Zero";
                    return false;
                }

                if (!HasNearbyResource(_buildingType, Utils.GetMouseWorldPos()))
                {
                    errorMsg = "Resource is not Near";
                    return false;
                }

                errorMsg = null;
                return true;
            }

            errorMsg = null;
            return true;
        }

        private void CreateBuilding()
        {
            SoundManager.Instance.PlaySound(SoundType.BuildingPlaced);
            var obj = Instantiate(_buildingType.prefab, Utils.GetMouseWorldPos(), Quaternion.identity);
            obj.gameObject.GetComponent<BuildingConstruction>().ShowBuilding();
            ResourceManager.Instance.SpendBuilding(_buildingType.buildingCost);
        }

        private bool AreaIsSame(BuildingTypeSO buildingType, Vector3 position)
        {
            var colliders = Physics2D.OverlapBoxAll(
                position,
                buildingType.sameTypeDetectRange,
                0f
            );

            foreach (var col in colliders)
                if (col.TryGetComponent(out BuildingTypeHolder holder) &&
                    holder.buildingType == buildingType)
                    return false;

            return true;
        }

        private bool ResourceIsZero(Vector3 position)
        {
            // 주변에 있는 자원의 개수를 구한다
            amount = 0;

            var cols = Physics2D.OverlapCircleAll(position, _buildingType.detectRadius);
            foreach (var col in cols)
                if (col.TryGetComponent(out ResourceNode resourceNode))
                    if (resourceNode._resourceType == _buildingType.resourceType)
                        amount++;

            return amount == 0;
        }
    }
}
