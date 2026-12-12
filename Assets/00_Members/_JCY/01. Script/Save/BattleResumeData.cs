using System;
using System.Collections.Generic;

namespace _00_Members._JCY.Save
{
    // 전투 이어하기 기록 (웨이브 시작 시점 기준)
    [Serializable]
    public class BattleResumeData
    {
        public int stageNum;
        public int? battleCoins;
        public int waveIndex;                                  // 0부터 시작, 이 웨이브의 선택 단계부터 다시 시작
        public int coreHealth;
        public double combatSeconds;
        public List<UnitStatSave> unitStats = new();
        public Dictionary<string, int> usedItems = new();      // 이번 전투에서 쓴 개수 (키: 아이템 에셋 이름)
    }

    [Serializable]
    public class UnitStatSave
    {
        public int unitId;
        public long damage;
        public int kills;
    }
}
