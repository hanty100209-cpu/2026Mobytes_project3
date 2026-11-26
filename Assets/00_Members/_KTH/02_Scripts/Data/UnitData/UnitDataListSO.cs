using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "UnitList", menuName = "SO/UnitList", order = 0)]
    public class UnitDataListSO : ScriptableObject
    {
        public List<UnitDataSO> unitList;

        public Sprite[] frameImages;
        
        [SerializeField] private List<UnitDataSO> R;
        [SerializeField] private List<UnitDataSO> SR;
        [SerializeField] private List<UnitDataSO> SSR;

        public UnitDataSO RandomUnit()
        {
            UnitDataSO data;
            int num = Random.Range(0, 100);
            
            if (num >= 30)
            {
                data = R[Random.Range(0, R.Count)];
            }
            else if(num >= 8)
            {
                data = SR[Random.Range(0, SR.Count)];
            }
            else
            {
                data = SSR[Random.Range(0, SSR.Count)];
            }

            return data;
        }
        
        private void OnValidate()
        {
            foreach (var unit in unitList)
            {
                if (unit.Rank == UnitRank.R)
                {
                    R.Add(unit);
                }
                if (unit.Rank == UnitRank.SR)
                {
                    SR.Add(unit);
                }
                if (unit.Rank == UnitRank.SSR)
                {
                    SSR.Add(unit);
                }
            }
        }

        public Sprite UnitFrame(UnitDataSO data)
        {
            return frameImages[(int)data.Rank];
        }

        public string UnitPosition(UnitDataSO data)
        {
            string roleStr = data.Role switch
            {
                Role.MeleeDealer => "근접",
                Role.Tank => "탱커",
                Role.RangedDealer => "원거리",
                Role.Support => "보조",
                _ => throw new ArgumentOutOfRangeException()
            };

            return roleStr;
        }
    }
}