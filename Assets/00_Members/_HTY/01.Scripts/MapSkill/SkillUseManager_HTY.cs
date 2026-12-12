using System.Collections.Generic;
using _KTH._02_Scripts.CoreLib;
using UnityEngine;
using UnityEngine.UI;

public class SkillUseManager_HTY : MonoSingleton<SkillUseManager_HTY>
{
    [Header("맵 스킬 자동화")]
    public List<MapSkillSO_HTY> _skillList;
    public GameObject _uiPrefab;
    public Transform _uiParent;
    public MapSkillSO_HTY _currentTower { get; private set; }
    [Header("필요 기능")]
    private SkillSelectMode_HTY _selectedMode;


    private void Start()
    {
        Init();//테스트용임 so를 받고 어떤 맵인지 판별하여 스킬 세팅하기
    }

    public void Init()
    {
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
