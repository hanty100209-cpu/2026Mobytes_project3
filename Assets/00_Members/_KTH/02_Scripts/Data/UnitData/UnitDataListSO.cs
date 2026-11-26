using System;
using System.Collections.Generic;
using UnityEngine;

namespace _00_Members._KTH._02_Scripts.Data
{
    [CreateAssetMenu(fileName = "UnitList", menuName = "SO/UnitList", order = 0)]
    public class UnitDataListSO : ScriptableObject
    {
        public List<UnitDataSO> unitList;

        public Sprite[] frameImages;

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