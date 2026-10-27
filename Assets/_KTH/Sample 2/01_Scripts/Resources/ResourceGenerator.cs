using _KTH.Sample_2._01_Scripts.Buildings;
using UnityEngine;

namespace _KTH.Sample_2._01_Scripts.Resources
{
    public class ResourceGenerator : MonoBehaviour
    {
        public BuildingTypeSO _buildingType;
        public BuildingConstruction _construct;
        private float _timer;

        private int amount;
        public float MaxTimer { get; private set; }

        private void Awake()
        {
            _buildingType = GetComponent<BuildingTypeHolder>().buildingType;
            MaxTimer = _buildingType.coolTime;
            if (TryGetComponent(out _construct))
                _construct.OnComplete += CountAmount;
        }

        private void Start()
        {
            if (_construct == null)
                CountAmount();
        }

        private void Update()
        {
            Generate();
        }

        private void OnDrawGizmos()
        {
            if (_buildingType == null) return;
            Gizmos.color = Color.red;
            Gizmos.DrawWireSphere(transform.position, _buildingType.detectRadius);
        }

        private void CountAmount()
        {
            // 주변에 있는 자원의 개수를 구한다
            var cols = Physics2D.OverlapCircleAll(transform.position, _buildingType.detectRadius);
            foreach (var col in cols)
                if (col.TryGetComponent(out ResourceNode resourceNode))
                    if (resourceNode._resourceType == _buildingType.resourceType)
                        amount++;

            amount = Mathf.Clamp(amount, 0, _buildingType.maxAmount);

            if (amount == 0)
                enabled = false;
            else
                SetTimer();
        }

        // 하비스터는 자원을 생성합니다.
        public void Generate()
        {
            _timer += Time.deltaTime;

            if (_timer > MaxTimer)
            {
                _timer = 0;
                ResourceManager.Instance.AddResource(_buildingType.resourceType, amount);
            }
        }

        private void SetTimer()
        {
            MaxTimer += (1 - (float)amount / _buildingType.maxAmount) * MaxTimer;
        }

        public float GetTimeNormalize()
        {
            return _timer / MaxTimer;
        }
    }
}