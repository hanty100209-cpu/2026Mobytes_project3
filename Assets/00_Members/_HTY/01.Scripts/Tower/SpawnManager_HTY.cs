using _00_Members._KTH._02_Scripts.Data;
using _KTH._02_Scripts.CoreLib;
using System.Collections.Generic;
using _KTH._02_Scripts.Loading;
using UnityEngine;

public class SpawnManager_HTY : MonoSingleton<SpawnManager_HTY>
{
    [Header("캐릭터 드래거 자동화")]
    public GameObject _unitPrefab;
    public Transform _dragerParent;

    [Header("타워 스포너")]
    [SerializeField] private List<UnitSpawn_HTY> _towerDrager;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileHighlights_HTY _highlight;
    [SerializeField] private CanvasGroup combatTabs;
    [SerializeField] private CanvasGroup placementStartButton;
    [SerializeField] private UnitSpawn_HTY wall;
    private readonly HashSet<MonoBehaviour> placementDrags = new();

    public UnitDataSO _currentUnit { get; private set; }
    public TileCheckSpawn_HTY _checkTile;
    private List<SpriteRenderer> _spawnImages = new();
    public bool _canSpawn;
    private bool _isDraging;
    private Vector2Int _currentPos;

    public void Init(StageData stage)
    {
        foreach (var unit in stage.unitDataList.unitList)
        {
            if (unit == null) continue;

            GameObject drager = Instantiate(_unitPrefab, _dragerParent);
            UnitSpawn_HTY dragCompo = drager.GetComponent<UnitSpawn_HTY>();
            dragCompo._currentUnit = unit;
            dragCompo.Init();
            _towerDrager.Add(dragCompo);
        }

        wall.Init(stage.wall);
        if (!_towerDrager.Contains(wall)) _towerDrager.Add(wall);
        _towerDrager.ForEach(ActionSetup);
    }

    public void ActionSetup(UnitSpawn_HTY unit)
    {
        unit.OnSelect += SelectEnter;
        unit.OnDragStarted += HideTabsForDrag;
        unit.OnDragCancelled += CancelPlacement;
        unit.OnChangePos += MoveGhost;
        unit.OffSelect += SelectExit;
    }

    public void SelectEnter(UnitDataSO unit)
    {
        if (_currentUnit != null) return;
        _canSpawn = false;
        _currentUnit = unit;
        if (unit.IsUnit)
        {
            _towerGhost.ChangeImage(unit.Visual.VisualSprite);
        }
        else
        {
            _towerGhost.TowerImage(unit.Visual.VisualSprite);
        }
        
    }

    public void MoveGhost(Vector2Int unitPos)
    {
        if (_currentUnit == null) return;
        _isDraging = true;
        _currentPos = unitPos;
        Utility_HTY.Instance.BakeNav();
        _canSpawn = _highlight.ShowTowerHighlight(unitPos, new Vector2Int(2, 2), _currentUnit.IsUnit);
    }

    public void SelectExit(UnitDataSO unit)
    {
        if (_currentUnit == null || _currentUnit != unit) return;

        SetPlacementDrag(this, false);
        _checkTile.SelectEnd(unit,_canSpawn);
        ClearPlacement();
        SetSpawnObj(true);
        MessgeManager_HTY.Instance?.HideBox();
    }

    private void CancelPlacement(UnitDataSO unit)
    {
        if (_currentUnit == null || _currentUnit != unit) return;

        SetPlacementDrag(this, false);
        if (_highlight != null) _highlight.TilesReset();
        SetSpawnObj(true);
        MessgeManager_HTY.Instance.HideBox();
        ClearPlacement();
    }

    private float timer;

    private void Update()
    {
        if (_isDraging)
        {
            timer += Time.deltaTime;

            if(timer > 0.03f)
            {
                timer = 0;
                MoveGhost(_currentPos);
            }
        }
    }

    private void ClearPlacement()
    {
        _isDraging = false;
        timer = 0f;
        if (_towerGhost != null) _towerGhost.HideGhost();
        _currentUnit = null;
        _canSpawn = false;
    }

    private void HideTabsForDrag(UnitDataSO unit)
    {
        if (_currentUnit == null || _currentUnit != unit) return;
        _towerGhost.ShowGhost();
        SetPlacementDrag(this, true);
        SetSpawnObj(false);
        if (unit.IsUnit)
            MessgeManager_HTY.Instance.ShowBoxKey("message_place_unit", "유닛을 드래그 & 드롭으로 배치하세요");
        else
            MessgeManager_HTY.Instance.ShowBoxKey("message_place_wall", "벽을 드래그 & 드롭으로 배치하세요");
    }

    public void SetPlacementDrag(MonoBehaviour source, bool dragging)
    {
        if (dragging)
            placementDrags.Add(source);
        else
            placementDrags.Remove(source);

        bool visible = placementDrags.Count == 0;
        SetHudVisible(combatTabs, visible);
        SetHudVisible(placementStartButton, visible);
    }

    private static void SetHudVisible(CanvasGroup group, bool visible)
    {
        if (group == null) return;

        group.alpha = visible ? 1f : 0f;
        group.interactable = visible;
        group.blocksRaycasts = visible;
    }


    public void AddSpawn(GameObject obj)
    {
        if(obj.TryGetComponent(out SpriteRenderer spriteCompo))
        {
            _spawnImages.Add(spriteCompo);
        }
        else
        {
            _spawnImages.Add(obj.GetComponentInChildren<SpriteRenderer>());
        }
    }

    public void SetSpawnObj(bool ative)
    {
        Color colorA = Color.white;
        colorA.a = ative ? 1f : 0.5f;
        _spawnImages.RemoveAll(image => image == null);
        foreach (var image in _spawnImages)
            image.color = colorA;
    }
}
