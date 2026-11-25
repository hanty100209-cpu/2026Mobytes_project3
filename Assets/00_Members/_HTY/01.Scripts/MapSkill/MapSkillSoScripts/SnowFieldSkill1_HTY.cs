using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "SO_HTY/MapSkillSO_HTY/SnowFieldSkill1_HTY")]
public class SnowFieldSkill1_HTY : MapSkillAbs_HTY
{
    public override void UseSkill(List<Vector2Int> skillRange)
    {
        Vector2 pointerPos = Utility_HTY.Instance._pointerPos;
        var towerObj = Instantiate(SkillUtilityManager_HTY.Instance._iceTower, new Vector3Int((int)pointerPos.x, (int)pointerPos.y), Quaternion.identity);
        foreach (var cell in skillRange)
        SkillUtilityManager_HTY.Instance._tileMap.GetCellData(cell).currentState = CellState.NotSpawn;
        //얼음 벽은 특수하게 일정시간 지나면 돌아가게만들어야함
    }
}
