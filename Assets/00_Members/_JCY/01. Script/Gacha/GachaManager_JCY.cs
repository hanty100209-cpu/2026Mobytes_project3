using _00_Members._KTH._02_Scripts.Data;
using _00_Members._KTH._02_Scripts.Gacha;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;

namespace _00_Members._JCY._01._Script.Gacha
{
    public class GachaManager_JCY : MonoSingleton<GachaManager_JCY>
    {
        [SerializeField] private UnitDataListSO allUnitSO;
        [SerializeField] private CurrentUnitSO currentUnitSO;
        [SerializeField] private CharactorCollector _charactorCollector;
        [SerializeField] private GachaResultPanel resultPanel;
        [SerializeField] private GachaStackManager_JCY gachaHistory;

        private bool isGacha;

        public bool IsDrawing => isGacha;

        private void Start()
        {
            resultPanel.gameObject.SetActive(false);
        }

        public void OneGachaStart() => Draw(1);
        public void TenGachaStart() => Draw(10);

        public bool TryPaidDraw(int count, ResourceType currency, int price)
        {
            if (currency == null || price <= 0)
                return false;

            return Draw(count, currency, price);
        }

        private bool Draw(int count, ResourceType currency = null, int price = 0)
        {
            if (isGacha || (count != 1 && count != 10))
                return false;

            var results = new UnitDataSO[count];

            for (int i = 0; i < count; i++)
                results[i] = allUnitSO.RandomUnit();

            isGacha = true;
            if (currency != null && !ResourceManager.Instance.TrySpendResource(currency, price))
            {
                isGacha = false;
                return false;
            }

            foreach (var unit in results)
            {
                currentUnitSO.AddUnit(unit);

                if (_charactorCollector != null)
                    _charactorCollector.Collect(unit);
            }

            resultPanel.gameObject.SetActive(true);
            gachaHistory?.Record(results);
            resultPanel.Show(results);
            return true;
        }

        public void GachaEnd()
        {
            resultPanel.gameObject.SetActive(false);
            isGacha = false;
        }
    }
}
