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
        public int earnedGold;                                 // 지난 웨이브까지 누적된 미정산 처치 보상
        public int waveIndex;                                  // 0부터 시작, 이 웨이브의 선택 단계부터 다시 시작
        public int coreHealth;
        public double combatSeconds;
        public List<UnitStatSave> unitStats = new();
        public Dictionary<string, int> usedItems = new();      // 이번 전투에서 쓴 개수 (키: 아이템 에셋 이름)
        public List<PlacementSave> placements = new();         // 캐릭터·벽 배치
    }

    [Serializable]
    public class UnitStatSave
    {
        public int unitId;
        public long damage;
        public int kills;
    }

    [Serializable]
    public class PlacementSave
    {
        public int absorbed;
        public int[] buffs;
        public string unitName;   // UnitDataSO 에셋 이름 (벽과 캐릭터 ID가 겹칠 수 있어서 이름으로 저장)
        public bool isUnit;       // false = 벽(빈 칸에 놓음), true = 캐릭터(벽 위에 놓음)
        public int x;             // 배치 기준 타일 좌표 (2x2 영역의 오른쪽 위 칸)
        public int y;
    }
}
