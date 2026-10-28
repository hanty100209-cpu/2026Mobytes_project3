using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Tilemaps;
using NavMeshPlus.Components;
public class BuildWall : MonoBehaviour
{
    [SerializeField] private GameObject wallPrefab;
    [SerializeField] private NavMeshSurface nav;

    private bool isSelected;
    public bool canBuild { get; set; }

    public void ClickChooseWall()
    {
        isSelected = !isSelected;
    }

    private void Update()
    {
        if (!isSelected || !canBuild) return;
        if (!Mouse.current.leftButton.wasPressedThisFrame) return;

        Vector2 world = Camera.main.ScreenToWorldPoint(Mouse.current.position.ReadValue());

        Vector2 pos = new Vector2(Mathf.Floor(world.x) + 0.5f, Mathf.Floor(world.y) + 0.5f);

        Instantiate(wallPrefab, pos, Quaternion.identity);
        nav.BuildNavMeshAsync();
    }
}
