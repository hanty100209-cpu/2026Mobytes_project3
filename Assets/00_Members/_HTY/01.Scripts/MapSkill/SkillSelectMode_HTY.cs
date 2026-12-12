using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using _00_Members._KTH._02_Scripts.Units.UnitComponent;
using _00_Members._Tutorial;
using System.Collections;

public class SkillSelectMode_HTY : MonoBehaviour//ai 사용 컴포 -> 친구의 코드 방식으로 스크립트 변환하기 위해 & 다른 사용방식 구현
{
    [Header("제거할 오브젝트")]
    public List<GameObject> _setActiveObj;

    [Header("필요 컴포넌트")]
    [SerializeField] private TileHighlights_HTY _highlighter;
    [SerializeField] private TowerGhost_HTY _towerGhost;
    [SerializeField] private TileMap_HTY _tileMap;

    [Header("즉발형 스킬")]
    [SerializeField] private Vol_Skill1_HTY fireFieldSkill;
    [SerializeField] private Vol_Skill2_HTY fireBallSkill;

    private MapSkillSO_HTY _currentSkill;
    public bool IsSelecting { get; private set; } = false;
    private bool _isDragging = false;
    private bool _waitForRelease = false;
    private UnitAttackBase _hoveredUnit;
    private readonly List<UnitAttackBase> _buffedUnits = new();
    public List<MapSkillUI_HTY> _skillUI { get; set; } = new();


    private void OnEnable()
    {
        if (Utility_HTY.Instance != null && Utility_HTY.Instance._jBaveManager != null)
            Utility_HTY.Instance._jBaveManager.OnWaveCleared += HandleWaveCleared;
    }

    private void OnDisable()
    {
        TouchCameraScroll_HTY.isExternallyLocked = false;
        if (Utility_HTY.Instance != null && Utility_HTY.Instance._jBaveManager != null)
            Utility_HTY.Instance._jBaveManager.OnWaveCleared -= HandleWaveCleared;
    }

    private void Update()
    {
        if (!IsSelecting || _currentSkill == null) return;

        var pointer = Pointer.current;
        if (pointer == null) return;

        if (_waitForRelease)
        {
            if (!pointer.press.isPressed)
            {
                _waitForRelease = false;
            }
            return;
        }
        #region 드래그 & 드롭
        if (pointer.press.wasPressedThisFrame)
        {
            _isDragging = true;

            if (_currentSkill._useType == SkillUseType.Spawn && _towerGhost != null)
            {
                _towerGhost.ShowGhost();
            }
        }

        if (_isDragging && pointer.press.isPressed)
        {
            Vector2 worldPos = GetWorldPosition();

            if (_currentSkill._useType == SkillUseType.Spawn)
            {
                UpdateSpawnDrag(worldPos);
            }
            else if (_currentSkill._useType == SkillUseType.Unit)
            {
                UpdateUnitDrag(worldPos);
            }
        }
        else if (pointer.press.wasReleasedThisFrame && _isDragging)
        {
            _isDragging = false;
            Vector2 worldPos = GetWorldPosition();

            if (_currentSkill._useType == SkillUseType.Spawn)
            {
                TrySpawn();
            }
            else if (_currentSkill._useType == SkillUseType.Unit)
            {
                TryApplyUnitBuff(worldPos);
            }

            OffSelectMode();
        }
        #endregion
    }
    public void OnSelectMode(MapSkillSO_HTY skillSo)
    {
        if (skillSo == null || ResourceManager.Instance.BattleCoins < skillSo._cost) return;
        _currentSkill = skillSo;


        if (skillSo._useType == SkillUseType.CheckUse)
        {
            if (skillSo._isFireBall ? fireBallSkill == null || fireBallSkill.IsActive : fireFieldSkill == null) return;
            if (!ResourceManager.Instance.SpendBattleCoins(skillSo._cost)) return;
            UseSkill(skillSo);
            TutorialEvents.RaiseMapSkillUsed(skillSo);
            return;
        }

        IsSelecting = true;
        _isDragging = false;
        _waitForRelease = true;
        TouchCameraScroll_HTY.isExternallyLocked = true; //스크롤링 잠금용임 건들지 않기
        if (skillSo._useType == SkillUseType.Spawn)
            MessgeManager_HTY.Instance?.ShowBoxKey("message_mapskill_place", "구조물을 드래그 & 드롭으로 배치하세요");
        else
            MessgeManager_HTY.Instance?.ShowBoxKey("message_mapskill_buff", "유닛에게 드래그 & 드롭으로 효과를 부여하세요");
        SpawnManager_HTY.Instance.SetSpawnObj(false);

        if (_setActiveObj != null)
        {
            foreach (var obj in _setActiveObj)
                if (obj != null) obj.SetActive(false);
        }

        if (skillSo._useType == SkillUseType.Spawn && _towerGhost != null)
        {
            if (skillSo._spawnPrefab != null && skillSo._spawnPrefab.TryGetComponent(out SpriteRenderer sr))
            {
                _towerGhost.ChangeImage(sr.sprite);
            }
            _towerGhost.HideGhost();
        }
    }

    public void OffSelectMode()
    {
        IsSelecting = false;
        _currentSkill = null;
        _isDragging = false;
        _waitForRelease = false;
        _hoveredUnit = null;
        TouchCameraScroll_HTY.isExternallyLocked = false;
        
        SpawnManager_HTY.Instance.SetSpawnObj(true);

        if (_setActiveObj != null)
        {
            foreach (var obj in _setActiveObj)
                if (obj != null) obj.SetActive(true);
        }
        _towerGhost?.HideGhost();
        _highlighter?.TilesReset();
    }

    private void UpdateSpawnDrag(Vector2 worldPos)
    {
        Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(worldPos.x), Mathf.RoundToInt(worldPos.y));

        if (_towerGhost != null)
            _towerGhost.transform.position = _tileMap.CellToWord(gridPos);

        _highlighter?.ShowTowerHighlight(gridPos, _currentSkill._spawnSize, false);
    }//타워


    private void TrySpawn()
    {
        if (_highlighter == null || _highlighter._selectCellList.Count == 0) return;

        foreach (var cellPos in _highlighter._selectCellList)
        {
            var cellData = _tileMap.GetCellData(cellPos);
            if (cellData == null || cellData.currentState != CellState.Empty)
            {
                Debug.Log("설치 불가 구역입니다.");
                return;
            }
        }

        if (_currentSkill._spawnPrefab == null || !ResourceManager.Instance.SpendBattleCoins(_currentSkill._cost)) return;

        foreach(var skill in _skillUI)
        {
            if(skill._myMapSkill == _currentSkill)
            {
                skill.LockBuy();
                MessgeManager_HTY.Instance.HideBox();
            }
        }

        Utility_HTY.Instance.BakeNav();
        InputSystem.ResetDevice(Pointer.current, true);

        Vector2Int targetCell = _highlighter._selectCellList[0];
        Vector3 spawnWorldPos = _tileMap.CellToWord(targetCell);

        if (_currentSkill._spawnPrefab != null)
        {
            var placed = Instantiate(_currentSkill._spawnPrefab, spawnWorldPos, Quaternion.identity);
            MapSkillVfx_KBG.Place(placed, _currentSkill._spawnSize);
            TutorialEvents.RaiseMapSkillUsed(_currentSkill);
            foreach (var cellPos in _highlighter._selectCellList)
            {
                var cellData = _tileMap.GetCellData(cellPos);
                if (cellData != null)
                    cellData.currentState = CellState.SkillTower;
            }
        }
    }//타워

    private void UpdateUnitDrag(Vector2 worldPos)
    {
        UnitAttackBase currentHover = FindUnitAt(worldPos);
        _hoveredUnit = currentHover;

        if (currentHover != null)
        {
            Vector3 unitPos = currentHover.Owner.transform.position;
            Vector2Int unitGridPos = new Vector2Int(Mathf.RoundToInt(unitPos.x),Mathf.RoundToInt(unitPos.y)
            );
            _highlighter?.ShowUnitBuff(unitGridPos, new Vector2Int(2, 2));
        }
        else
        {
            Vector2Int gridPos = new Vector2Int(Mathf.RoundToInt(worldPos.x),Mathf.RoundToInt(worldPos.y));
            _highlighter?.ShowUnitBuff(gridPos, new Vector2Int(2, 2));
        }
    }

    private void TryApplyUnitBuff(Vector2 worldPos)
    {
        UnitAttackBase targetAttack = _hoveredUnit != null ? _hoveredUnit : FindUnitAt(worldPos);

        if (targetAttack != null && ResourceManager.Instance.SpendBattleCoins(_currentSkill._cost))
        {
            TutorialEvents.RaiseMapSkillUsed(_currentSkill);
            float dmgMult = _currentSkill._attackDamage;
            float spdMult = _currentSkill._attackSpeed;

            Debug.Log($"공벞{dmgMult}, 속벞{spdMult}");

            targetAttack.ApplyMapSkillBuff(dmgMult, spdMult);
            MapSkillVfx_KBG.Buff(targetAttack.Owner.transform, dmgMult < 1f);

            if (!_buffedUnits.Contains(targetAttack))
                _buffedUnits.Add(targetAttack);
            Debug.Log($"{targetAttack.name}에게 드롭하여 버프 적용 완료!");
            foreach (var skill in _skillUI)
            {
                if (skill._myMapSkill == _currentSkill)
                {
                    skill.LockBuy();
                    MessgeManager_HTY.Instance.HideBox();
                }
            }
        }
        else
        {
            Debug.Log("드롭 위치에 유닛이 없어 취소되었습니다.");
        }
    }

    private void UseSkill(MapSkillSO_HTY skillSo)//즉발
    {
        if (skillSo._isFireBall)
        {
            fireBallSkill.UseSkill();
            MessgeManager_HTY.Instance.ShowBoxKey("message_mapskill_fireball", "타워가 불꽃의 힘을 흡수합니다");
            foreach (var skill in _skillUI)
            {
                if (skill._myMapSkill == _currentSkill)
                {
                    skill.LockBuy();
                }
            }
        }

        else
        {
            fireFieldSkill.UseSkill();
            MessgeManager_HTY.Instance.ShowBoxKey("message_mapskill_firefield", "필드가 뜨거운 열기로 울렁입니다");
            StartCoroutine(Col());
            foreach (var skill in _skillUI)
            {
                if (skill._myMapSkill == _currentSkill)
                {
                    skill.LockBuy();
                }
            }
        }

        StartCoroutine(Col());

    }

    private IEnumerator Col()
    {
        yield return new WaitForSeconds(1);
        MessgeManager_HTY.Instance.HideBox();
    }

    private UnitAttackBase FindUnitAt(Vector2 position)
    {
        foreach (var attack in UnitAttackBase.ActiveUnits)
        {
            var renderer = attack.Owner?.RendererCompo;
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

    private Vector2 GetWorldPosition()
    {
        if (Utility_HTY.Instance != null)
            return Utility_HTY.Instance._pointerPos;

        if (Camera.main != null && Pointer.current != null)
            return Camera.main.ScreenToWorldPoint(Pointer.current.position.ReadValue());

        return Vector2.zero;
    }//위치용

    private void HandleWaveCleared(int stageNum, int waveNum)
    {
        foreach (var unit in _buffedUnits)
        {
            if (unit != null) unit.ResetMapSkillBuff();
        }
        _buffedUnits.Clear();
        _skillUI.ForEach((a) => a.ResetLimit());

    }//웨이브 계산
}
