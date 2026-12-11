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
        
        public UnitDataSO RandomUnit()
        {
            int roll = Random.Range(0, 100);
            UnitRank rank = roll < 7 ? UnitRank.SSR : roll < 30 ? UnitRank.SR : UnitRank.R;
            var candidates = unitList.FindAll(unit => unit != null && unit.CanAppearInGacha && unit.Rank == rank);

            if (candidates.Count == 0)
                throw new InvalidOperationException($"No gacha units configured for rank {rank}.");

            return candidates[Random.Range(0, candidates.Count)];
        }

        public Sprite UnitFrame(UnitDataSO data)
        {
            return frameImages[(int)data.Rank];
        }

        public string UnitPosition(UnitDataSO data)
        {
            string roleStr = data.Role switch
            {
                Role.MeleeDealer => L10n.Get("role_melee", "근접"),
                Role.Tank => L10n.Get("role_tank", "탱커"),
                Role.RangedDealer => L10n.Get("role_ranged", "원거리"),
                Role.Support => L10n.Get("role_support", "보조"),
                _ => throw new ArgumentOutOfRangeException()
            };

            return roleStr;
        }
    }
}