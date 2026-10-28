using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using NavMeshPlus.Components;
public class BuildWall : MonoBehaviour
{
    [SerializeField] private Tilemap wallTileMap;
    [SerializeField] private Tilemap backgroundTileMap;
    [SerializeField] private Tilemap baseTileMap;
    [SerializeField] private TileBase[] wallTile;
    [SerializeField] private NavMeshSurface nav;
    private bool isSelected;
    public bool canBuild { get;set; }
    public void ClickChooseWall()
    {
        isSelected = !isSelected;
    }
    private void Update()
    {
        if (!isSelected||!canBuild) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;
        Vector2 screenPos = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());
        Vector3Int cellPos = wallTileMap.WorldToCell(screenPos);

        if(Mouse.current.leftButton.wasPressedThisFrame&&!baseTileMap.HasTile(cellPos)&&backgroundTileMap.HasTile(cellPos)&&!wallTileMap.HasTile(cellPos))
        {
            wallTileMap.SetTile(cellPos, wallTile[0]);
            nav.BuildNavMeshAsync();
        }
    }
}
