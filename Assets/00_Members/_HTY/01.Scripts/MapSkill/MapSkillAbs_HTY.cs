using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public abstract class MapSkillAbs_HTY:ScriptableObject
{
    public abstract void UseSkill(List<Vector2Int> skillRange);
    public Tilemap groundTilemap;

    protected void PlaySound()//나중에 디테일
    {

    }

    protected void UsePaticle()//나중에 디테일
    {

    }

    
    public List<GameObject> GetObjectsOnTiles(List<Vector2Int> cellRange)//좌표들 위에 오브젝트 탐색
    {
        List<GameObject> detectedObjects = new List<GameObject>();
        Vector2 rangeSize = new Vector2(groundTilemap.cellSize.x * 0.98f, groundTilemap.cellSize.y * 0.98f);

        foreach (Vector3Int cellPos in cellRange)
        {
            Vector3 worldCenterPos = groundTilemap.GetCellCenterWorld(cellPos);
            Collider2D[] hits = Physics2D.OverlapBoxAll(worldCenterPos, rangeSize,0);

            foreach (Collider2D hit in hits)
            {
                if (!detectedObjects.Contains(hit.gameObject))
                {
                    detectedObjects.Add(hit.gameObject);
                }
            }
        }

        return detectedObjects;
    }
}
