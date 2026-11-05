using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;
using static TileMap_HTY;

public class TileHighlights_HTY : MonoBehaviour
{
    [SerializeField] private TileBase _canSpawnTile;
    [SerializeField] private TileBase _notSpawnTile;
    private TileMap_HTY _tileMap;
    
    public List<Vector2Int> _selectCellList { get; private set; } = new();

    private void Awake()
    {
        _tileMap = GetComponent<TileMap_HTY>();
    }


    public bool ShowHighlight(Vector2Int _towerPos, Vector2Int _towerSize, bool _isTower)
    {
        TilesReset();
        for (int x = 0; _towerSize.x > x; x++)
        {
            for (int y = 0; _towerSize.y > y; y++)
            {
                int tileX = (int)Utility_HTY.Instance._pointerPos.x + x - 1;
                int tileY = (int)Utility_HTY.Instance._pointerPos.y + y - 1;
                Vector2Int tilePos = new Vector2Int(tileX, tileY);

                CellData cellData = _tileMap.GetCellData(tilePos);

                if (cellData == null)//정보를 못갖고 오면 전체 표시 X
                {
                    TilesReset();
                    return false;
                }

                /*if (!cellData.CanSpawn)//스폰이 안되면 표시 X
                    return false;*/
                

                if (_isTower)
                {
                    _tileMap.ChangeTile(tilePos, cellData.currentState == CellState.Empty ? _canSpawnTile : _notSpawnTile);//타워일때 해당 타일이 비어있으면 설치가능 표시
                }
                else//유닛이면
                {
                    _tileMap.ChangeTile(tilePos, cellData.currentState == CellState.Tower ? _canSpawnTile : _notSpawnTile);//유닛일때 해당 타일이 타워라면 설치가능 표시
                }

                _selectCellList.Add(tilePos);//표시가 된다면 이곳에 추가
            }
        }

        return _selectCellList.Count == _towerSize.x * _towerSize.y;
    }//가능 불가능을 타일로 보여주기
    public void TilesReset()
    {
        if (_selectCellList.Count == 0) return;

        foreach (var tile in _selectCellList)
        {
            _tileMap.ResetTile(tile);
        }
        _selectCellList.Clear();
    }//여러 타일 초기화
}
