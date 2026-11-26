using UnityEngine;

public class CanUseSkill_HTY : MonoBehaviour
{
    private TileMap_HTY _tileMap;
    private TileHighlights_HTY _highlighter;

    private void Awake()
    {
        _tileMap = TileMap_HTY.Instance;
        _highlighter = GetComponent<TileHighlights_HTY>();
    }


    public bool CheckRange(MapSkillSO_HTY skill, bool canSpawn)
    {
        if (!canSpawn) return false;

        switch (skill._canState)
        {
            case SkillCanUse.Empty1:
                foreach (var cell in _highlighter._selectCellList)
                {
                    if (_tileMap.GetCellData(cell).currentState == CellState.Empty)
                        return true;
                }
                break;
            case SkillCanUse.CanUse:
                return true;
            case SkillCanUse.Unit:
                if (_tileMap.GetCellData(_highlighter._selectCellList[0]).currentState == CellState.Unit) return true;
                break;
        }
        return false;
    }//현재 범위에서 설치 가능여부 확인

    public void SelectEnd(MapSkillSO_HTY skill, bool canSpawn)
    {
        if (CheckRange(skill, canSpawn))
        {
            UseSkill(skill);
        }
        _highlighter.TilesReset();
    }//선택 끝내기(드롭 단계)

    public void UseSkill(MapSkillSO_HTY skill)
    {
        skill._mySkill.UseSkill(_highlighter._selectCellList);

        Utility_HTY.Instance.BakeNav();
    }//타워가 설치될 때 설치 상태변환

    public void CheckCellUpObj()
    {
        //Collider2D[] coll = Physics2D.OverlapBoxAll();

    }
}
