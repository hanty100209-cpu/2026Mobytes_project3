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
        _selectedMode = GetComponent<SkillSelectMode_HTY>();
        foreach (var oldView in _selectedMode._skillUI)
        {
            if (oldView == null) continue;
            oldView.gameObject.SetActive(false);
            Destroy(oldView.gameObject);
        }
        _selectedMode._skillUI.Clear();
        _skillList.Clear();
        if (stage.mapSkill == null) return;
        foreach (var skill in stage.mapSkill)
        {
            if (skill == null || _skillList.Contains(skill)) continue;
            _skillList.Add(skill);
            GameObject drager = Instantiate(_uiPrefab, _uiParent);
            var view = drager.GetComponent<MapSkillUI_HTY>();
            view._myMapSkill = skill;
            view.Init();
            drager.GetComponentInChildren<Button>(true).onClick.AddListener(() => OnSelectMode(skill));
            _selectedMode._skillUI.Add(view);
        }
    }

    public void OnSelectMode(MapSkillSO_HTY skillSo)
    {
        _selectedMode.OnSelectMode(skillSo);

    }
}
