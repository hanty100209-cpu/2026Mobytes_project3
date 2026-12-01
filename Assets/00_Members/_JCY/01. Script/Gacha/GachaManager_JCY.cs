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

        private bool isGacha;

        private void Start()
        {
            resultPanel.gameObject.SetActive(false);
        }

        public void OneGachaStart() => Draw(1);
        public void TenGachaStart() => Draw(10);

        private void Draw(int count)
        {
            if (isGacha)
                return;

            isGacha = true;
            var results = new UnitDataSO[count];

            for (int i = 0; i < count; i++)
            {
                var unit = allUnitSO.RandomUnit();

                results[i] = unit;
                currentUnitSO.AddUnit(unit);

                if (_charactorCollector != null)
                    _charactorCollector.Collect(unit);
            }

            resultPanel.gameObject.SetActive(true);
            resultPanel.Show(results);
        }

        public void GachaEnd()
        {
            resultPanel.gameObject.SetActive(false);
            isGacha = false;
        }
    }
}