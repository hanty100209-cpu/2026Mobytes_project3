using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using _KTH._02_Scripts.Loading;
using UnityEngine;
using UnityEngine.UI;

public class SkillUseManager_HTY : MonoSingleton<SkillUseManager_HTY>
{
    [Header("맵 스킬 자동화")]
    public List<MapSkillSO_HTY> _skillList = new();
    public GameObject _uiPrefab;
    public Transform _uiParent;
    public MapSkillSO_HTY _currentTower { get; private set; }
    [Header("필요 기능")]
    private SkillSelectMode_HTY _selectedMode;


    public void Init(StageData stage)
    {
        foreach(var item in stage.mapSkill)
        {
            _skillList.Add(item);
        }
        _selectedMode = GetComponent<SkillSelectMode_HTY>();
        foreach (var skill in _skillList)
        {
            GameObject drager = Instantiate(_uiPrefab, _uiParent);
            drager.GetComponent<MapSkillUI_HTY>()._myMapSkill = skill;
            drager.GetComponentInChildren<Button>().onClick.AddListener(()=>OnSelectMode(skill));
            _selectedMode._skillUI.Add(drager.GetComponent<MapSkillUI_HTY>());
        }
    }

    public void OnSelectMode(MapSkillSO_HTY skillSo)
    {
        Debug.Log(skillSo._useType);
        _selectedMode.OnSelectMode(skillSo);

    }
}
