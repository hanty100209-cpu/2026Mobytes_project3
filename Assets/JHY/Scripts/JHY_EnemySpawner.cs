using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class JHY_EnemySpawner : MonoBehaviour
{
    [SerializeField] private Tilemap tilemap;
    [SerializeField] private GameObject enemyPrefab;
    [SerializeField] private int enemyCount = 10;
    private Transform target;
    private Vector3 offset = new Vector3(0.5f, 0.5f, 0);
    private List<Vector3> possibleTiles = new List<Vector3>();

    private void Awake()
    {
        tilemap.CompressBounds();

        CalculatePossibleTiles();

        for(int i = 0;i<enemyCount;++i)
        {
            int index = Random.Range(0, possibleTiles.Count);
             GameObject clone=Instantiate(enemyPrefab, possibleTiles[index], Quaternion.identity, transform);
            clone.GetComponent<EnemyFSM>().Setup(target);
        }
    }

    private void CalculatePossibleTiles()
    {
        BoundsInt bounds = tilemap.cellBounds;

        TileBase[] allTiles = tilemap.GetTilesBlock(bounds);

        for(int y = 1;y<bounds.size.y-1; ++y)
        {
            for (int x = 1; x < bounds.size.x - 1; ++x)
            {
                TileBase tile = allTiles[y * bounds.size.x + x];

                if(tile != null)
                {
                    Vector3Int localPosition = bounds.position + new Vector3Int(x, y);
                    Vector3 position = tilemap.CellToWorld(localPosition) + offset;
                    position.z = 0;
                    possibleTiles.Add(position);
                }
            }
        }
    }
}
