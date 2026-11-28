using System.Collections.Generic;
using UnityEngine;

public class SkillSelectMode_HTY : MonoBehaviour
{
    public List<GameObject> _setActiveObj;
    public GameObject _filter;

    public void OnSelectMode(SkillUseType type)
    {
        _setActiveObj.ForEach(obj => obj.SetActive(false));
        _filter.SetActive(true);
        switch (type) 
        {
            case SkillUseType.Unit:
                break;
            case SkillUseType.Spawn:
                break;
            case SkillUseType.CheckUse:
                break;
        }
    }

    public void OffSelectMode()
    {
        _setActiveObj.ForEach(obj => obj.SetActive(true));
        _filter.SetActive(false);
    }
}
