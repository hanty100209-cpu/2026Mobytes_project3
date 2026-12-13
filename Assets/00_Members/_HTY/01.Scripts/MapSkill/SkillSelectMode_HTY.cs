using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _00_Members._Tutorial;
using System.Collections;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using _00_Members._JJB.Script;

public class SkillSelectMode_HTY : MonoBehaviour//ai 사용 컴포 -> 친구의 코드 방식으로 스크립트 변환하기 위해 & 다른 사용방식 구현
{
    [Header("제거할 오브젝트")]
    public List<GameObject> _setActiveObj = new();

    [Header("필요 컴포넌트")]
    [SerializeField] private TileHighlights_HTY _highlighter;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileMap_HTY _tileMap;

    [Header("즉발형 스킬")]
    [SerializeField] private Vol_Skill1_HTY fireFieldSkill;
    [SerializeField] private Vol_Skill2_HTY fireBallSkill;

    private MapSkillSO_HTY _currentSkill;
    public bool IsSelecting => _currentSkill != null;
    public List<MapSkillUI_HTY> _skillUI { get; } = new();
    private readonly List<UnitAttackBase> _buffedUnits = new();
    private readonly List<GameObject> hidden = new();
    private readonly List<RaycastResult> hits = new();
    private JJBWaveManager waves;
    private SpawnManager_HTY placement;
    private MessgeManager_HTY message;
    private Coroutine notice;
    private bool dragging;
    private int selectedFrame;
    private static SkillSelectMode_HTY selecting;
    private static int releasedFrame = -1;

    // 스킬을 놓은 터치로 유닛 이동이나 정보창까지 열리지 않게 한다.
    public static bool BlocksUnitInput => selecting != null || releasedFrame == Time.frameCount;

    private void OnEnable()
    {
        waves = FindAnyObjectByType<JJBWaveManager>();
        if (waves != null) waves.WaveCompleted += HandleWaveCompleted;
        placement = FindAnyObjectByType<SpawnManager_HTY>();
        message = FindAnyObjectByType<MessgeManager_HTY>();
    }

    private void OnDisable()
    {
        if (waves != null) waves.WaveCompleted -= HandleWaveCompleted;
        OffSelectMode();
        ClearNotice();
    }

    private void OnApplicationFocus(bool focused)
    {
        if (!focused) OffSelectMode();
    }

    private void OnApplicationPause(bool paused)
    {
        if (paused) OffSelectMode();
    }

    private void Update()
    {
        if (!IsSelecting || selectedFrame == Time.frameCount) return;
        var pointer = Pointer.current;
        if (pointer == null)
        {
            OffSelectMode();
            return;
        }

        bool released = pointer.press.wasReleasedThisFrame;
        if ((pointer.press.wasPressedThisFrame || released) && OverHud(pointer))
        {
            OffSelectMode();
            return;
        }
        if (pointer.press.wasPressedThisFrame) dragging = true;
        if (!dragging) return;

        // 드롭 프레임에도 현재 좌표로 대상과 전체 설치 영역을 다시 확인한다.
        Vector2 world = Utility_HTY.Instance._pointerPos;
        if (_currentSkill._useType == SkillUseType.Spawn)
        {
            if (UpdateSpawnDrag(world) && released) TrySpawn();
        }
        else
        {
            var unit = FindUnitAt(world);
            if (released) TryApplyUnitBuff(unit);
            else
            {
                Vector2 center = unit != null ? (Vector2)unit.Owner.transform.position : world;
                _highlighter.ShowUnitBuff(Vector2Int.RoundToInt(center), new Vector2Int(2, 2));
            }
        }
        if (released || !pointer.press.isPressed) OffSelectMode();
    }

    private bool OverHud(Pointer pointer)
    {
        var events = EventSystem.current;
        if (events == null) return false;
        var data = new PointerEventData(events) { position = pointer.position.ReadValue() };
        events.RaycastAll(data, hits);
        foreach (var hit in hits)
            if (hit.module is GraphicRaycaster) return true;
        return false;
    }

    public void OnSelectMode(MapSkillSO_HTY skill)
    {
        if (IsSelecting || skill == null || ResourceManager.Instance.BattleCoins < skill._cost) return;
        var view = _skillUI.Find(item => item != null && item._myMapSkill == skill);
        if (view == null || view.Locked) return;

        if (skill._useType == SkillUseType.CheckUse)
        {
            if (skill._isFireBall ? fireBallSkill == null || !fireBallSkill.CanActivate
                : fireFieldSkill == null || !fireFieldSkill.isActiveAndEnabled || fireFieldSkill.IsActive) return;
            if (FindAnyObjectByType<JJBCombatStateMachine>() == null ||
                !ResourceManager.Instance.SpendBattleCoins(skill._cost)) return;
            ClearNotice();
            if (skill._isFireBall)
            {
                fireBallSkill.UseSkill();
                message?.ShowBoxKey("message_mapskill_fireball", "타워가 불꽃의 힘을 흡수합니다");
            }
            else
            {
                fireFieldSkill.UseSkill();
                message?.ShowBoxKey("message_mapskill_firefield", "필드가 뜨거운 열기로 울렁입니다");
            }
            notice = StartCoroutine(HideNotice());
            CompleteSkill(skill);
            return;
        }

        if (!BattleDragLock.TryAcquire(this)) return;
        ClearNotice();
        _currentSkill = skill;
        selecting = this;
        selectedFrame = Time.frameCount;
        if (skill._useType == SkillUseType.Spawn)
            message?.ShowBoxKey("message_mapskill_place", "구조물을 드래그 & 드롭으로 배치하세요");
        else
            message?.ShowBoxKey("message_mapskill_buff", "유닛에게 드래그 & 드롭으로 효과를 부여하세요");

        if (placement != null) placement.SetSpawnObj(false);
        foreach (var obj in _setActiveObj)
        {
            if (obj == null || !obj.activeSelf) continue;
            hidden.Add(obj);
            obj.SetActive(false);
        }
    }

    public void OffSelectMode()
    {
        if (!IsSelecting) return;
        _currentSkill = null;
        dragging = false;
        selecting = null;
        releasedFrame = Time.frameCount;
        BattleDragLock.Release(this);
        if (placement != null) placement.SetSpawnObj(true);
        foreach (var obj in hidden)
            if (obj != null) obj.SetActive(true);
        hidden.Clear();
        if (_towerGhost != null) _towerGhost.HideGhost();
        if (_highlighter != null) _highlighter.TilesReset();
        if (message != null) message.HideBox();
    }

    private bool UpdateSpawnDrag(Vector2 world)
    {
        var size = _currentSkill._spawnSize;
        var anchor = _tileMap.WorldToCell(world);
        Vector2 center = _tileMap.CellToWord(anchor);
        // 짝수 폭은 셀 경계, 홀수 폭은 가운데 셀의 중심에 맞춘다.
        if (size.x % 2 == 0 && world.x >= center.x) anchor.x++;
        if (size.y % 2 == 0 && world.y >= center.y) anchor.y++;

        var cells = _highlighter._selectCellList;
        if (!_highlighter.ShowTowerHighlight(anchor, size, false) ||
            cells.Count == 0 || cells.Count != size.x * size.y)
        {
            if (_towerGhost != null) _towerGhost.HideGhost();
            return false;
        }
        if (_towerGhost != null)
        {
            Vector3 midpoint = (_tileMap.CellToWord(cells[0]) + _tileMap.CellToWord(cells[^1])) * 0.5f;
            _towerGhost.ShowSkill(_currentSkill._icon, midpoint, size);
        }
        return true;
    }

    private void TrySpawn()
    {
        var cells = _highlighter._selectCellList;
        foreach (var pos in cells)
            if (_tileMap.GetCellData(pos)?.currentState != CellState.Empty) return;

        if (_currentSkill._spawnPrefab == null || !ResourceManager.Instance.SpendBattleCoins(_currentSkill._cost)) return;
        var placed = Instantiate(_currentSkill._spawnPrefab, _tileMap.CellToWord(cells[0]), Quaternion.identity);
        foreach (var pos in cells)
            _tileMap.GetCellData(pos).currentState = CellState.SkillTower;
        MapSkillVfx_KBG.Place(placed, _currentSkill._spawnSize);
        Utility_HTY.Instance.BakeNav();
        CompleteSkill(_currentSkill);
    }

    private void TryApplyUnitBuff(UnitAttackBase target)
    {
        if (target == null || !ResourceManager.Instance.SpendBattleCoins(_currentSkill._cost)) return;
        target.ApplyMapSkillBuff(_currentSkill._attackDamage, _currentSkill._attackSpeed);
        MapSkillVfx_KBG.Buff(target.Owner.transform, _currentSkill._attackDamage < 1f);
        _buffedUnits.Add(target);
        CompleteSkill(_currentSkill);
    }

    private void CompleteSkill(MapSkillSO_HTY skill)
    {
        foreach (var view in _skillUI)
            if (view != null && view._myMapSkill == skill) view.LockBuy();
        TutorialEvents.RaiseMapSkillUsed(skill);
    }

    private IEnumerator HideNotice()
    {
        yield return new WaitForSeconds(1f);
        notice = null;
        if (message != null) message.HideBox();
    }

    private void ClearNotice()
    {
        if (notice == null) return;
        StopCoroutine(notice);
        notice = null;
        if (message != null) message.HideBox();
    }

    private UnitAttackBase FindUnitAt(Vector2 position)
    {
        foreach (var attack in UnitAttackBase.ActiveUnits)
        {
            if (attack == null || attack.Owner == null) continue;
            var renderer = attack.Owner.RendererCompo;
            if (renderer == null) continue;

            foreach (var sprite in renderer.GetComponentsInChildren<SpriteRenderer>())
            {
                if (!sprite.enabled || sprite.sprite == null) continue;
                var bounds = sprite.bounds;
                if (bounds.Contains(new Vector3(position.x, position.y, bounds.center.z)))
                    return attack;
            }
        }
        return null;
    }//유닛

    private void HandleWaveCompleted(bool victory)
    {
        OffSelectMode();
        foreach (var unit in _buffedUnits)
            if (unit != null) unit.ResetMapSkillBuff();
        _buffedUnits.Clear();
        foreach (var view in _skillUI)
            if (view != null) view.ResetLimit();
    }
}
