using System;
using System.Collections.Generic;
using _00_Members._KTH._02_Scripts.Data;
using UnityEngine;

namespace _00_Members._Tutorial
{
    public static class TutorialEvents
    {
        public static event Action WallPlaced;
        public static event Action UnitPlaced;
        public static event Action MapSkillUsed;

        public static bool FreeGacha;

        public static bool UseFixedCell;
        public static Vector2Int FixedCell;

        public static bool CanPlace(List<Vector2Int> cells)
        {
            if (!UseFixedCell || cells.Count == 0) return true;
            return GetLeftBottom(cells) == FixedCell;
        }

        public static void RaisePlaced(UnitDataSO unit)
        {
            if (unit.IsUnit)
                UnitPlaced?.Invoke();
            else
                WallPlaced?.Invoke();
        }

        public static void RaiseMapSkillUsed(MapSkillSO_HTY skill)
        {
            MapSkillUsed?.Invoke();
        }

        private static Vector2Int GetLeftBottom(List<Vector2Int> cells)
        {
            Vector2Int result = cells[0];
            foreach (Vector2Int cell in cells)
                result = Vector2Int.Min(result, cell);
            return result;
        }
    }
}
