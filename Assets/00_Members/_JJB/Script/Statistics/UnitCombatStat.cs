using _00_Members._KTH._02_Scripts.Data;

namespace _00_Members._JJB.Script.Statistics
{
    public readonly struct UnitCombatStat
    {
        public readonly UnitDataSO Unit;
        public readonly long Damage;
        public readonly int Kills;
        public readonly double Dps;

        public UnitCombatStat(UnitDataSO unit, long damage, int kills, double dps)
        {
            Unit = unit;
            Damage = damage;
            Kills = kills;
            Dps = dps;
        }
    }
}